using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace EmojiSelector.Data;

/// <summary>
/// The <b>synonyms</b> of the search box: groups of equivalent words (<c>car, auto, voiture, bagnole</c>), read at launch
/// from <see cref="FileName"/> next to the exe — a file the user may edit. A typed word starting a word of a group —
/// <see cref="MinPrefixLength"/> letters at least, <c>bag</c> starts <c>bagnole</c> — also looks for the words of that
/// group, as whole keyword words (see <see cref="EmojiSearch.Find"/>); the details panel lists an emoji's synonyms
/// (<see cref="SynonymsOf"/>). A group may also hold <b>symbols</b> — one character each, neither a letter nor a digit
/// (<c>'</c>, <c>`</c>) —: they are one character for the search, every symbol of a group read as its first on both
/// sides (see <see cref="Canonical"/>), so they find each other's emojis as direct matches. A copy of the default list is
/// embedded in the exe: it writes the file when it is missing, never over an existing one, so the user's edits win over a
/// newer exe.
/// </summary>
/// <remarks>
/// An invalid file — not JSON, or without a <c>groups</c> list — is kept as it is, for the user to fix: the embedded
/// list is used meanwhile, and <see cref="LoadResult.Error"/> says why. Inside a valid file, a group that is not a list
/// is left out, an entry neither one word once normalized nor one symbol (<c>pomme de terre</c>, <c>:)</c>) is left out,
/// and a group keeps its words when it has two at least, its symbols likewise. A folder that cannot be written (an exe under Program Files) is not
/// an error: the embedded list is used in memory.
/// </remarks>
internal sealed class SearchSynonyms
{
    public const string FileName = "synonyms.json";

    /// <summary>The file being written, before it replaces <see cref="FileName"/>.</summary>
    public const string TemporaryFileName = FileName + ".tmp";

    /// <summary>The fewest letters a typed word needs to expand: one letter would start half the dictionary.</summary>
    public const int MinPrefixLength = 2;

    private const string ResourceName = "EmojiSelector.Data.Synonyms.json";

    // Lenient on what a hand edit leaves behind: comments and trailing commas are read.
    private static readonly JsonDocumentOptions JsonOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    // The groups kept, in the file's order, their words normalized; each word to the groups holding it, in order.
    private readonly string[][] groups;
    private readonly Dictionary<string, int[]> groupsOfWord;

    // The words of every group, sorted (ordinal): the ones a typed start begins sit together.
    private readonly string[] sortedWords;

    // The symbols equivalent to each other, folded: the groups sharing a symbol joined, each class in the file's order;
    // each symbol but a class's first to that first one.
    private readonly char[][] symbolClasses;
    private readonly Dictionary<char, char> canonicalSymbols;

    // The synonyms of each emoji asked for, by reference: the details panel asks for the whole catalog's.
    private readonly ConditionalWeakTable<Emoji, IReadOnlyList<string>> synonymsOfEmoji = [];

    // The search keys of each emoji searched, their symbols read as their class's first: every search asks for them.
    private readonly ConditionalWeakTable<Emoji, SymbolKeys> keysOfEmoji = [];

    private SearchSynonyms(string[][] groups, char[][] symbolGroups)
    {
        this.groups = groups;
        this.groupsOfWord = groups
            .SelectMany((words, group) => words.Select(word => (Word: word, Group: group)))
            .GroupBy(pair => pair.Word)
            .ToDictionary(byWord => byWord.Key, byWord => byWord.Select(pair => pair.Group).ToArray());
        this.sortedWords = [.. this.groupsOfWord.Keys.Order(StringComparer.Ordinal)];
        this.symbolClasses = SymbolClasses(symbolGroups);
        this.canonicalSymbols = this.symbolClasses
            .SelectMany(symbols => symbols.Skip(1).Select(symbol => (Symbol: symbol, Canonical: symbols[0])))
            .ToDictionary(pair => pair.Symbol, pair => pair.Canonical);
    }

    /// <summary>No synonym at all: every word looks for itself only.</summary>
    public static SearchSynonyms Empty { get; } = new([], []);

    /// <summary>How many groups of words were kept.</summary>
    public int GroupCount => this.groups.Length;

    /// <summary>How many classes of equivalent symbols were kept: groups sharing a symbol make one.</summary>
    public int SymbolClassCount => this.symbolClasses.Length;

    /// <summary>An emoji's search keys, their symbols read as their class's first (see <see cref="Canonical"/>).</summary>
    public sealed record SymbolKeys(IReadOnlyList<string> CharacterKeys, IReadOnlyList<EmojiKeyword> SymbolKeywords);

    private static string FilePath => Path.Combine(AppContext.BaseDirectory, FileName);

    /// <summary>The synonyms to use, and the reason the user's file is not valid — null when it is, or when there was none.</summary>
    public sealed record LoadResult(SearchSynonyms Synonyms, string? Error);

    /// <summary>
    /// The words <paramref name="typed"/> — a normalized word (see <see cref="EmojiSearch.Normalize"/>) — also looks
    /// for: every word of every group holding a word it starts or equals (<c>bag</c> → the group of <c>bagnole</c>, so
    /// <c>car</c>, <c>voiture</c>…), each once, in the file's order. None under <see cref="MinPrefixLength"/> letters,
    /// or when no group word starts with it.
    /// </summary>
    public IReadOnlyList<string> AlternativesOf(string typed)
    {
        if (typed.Length < MinPrefixLength)
        {
            return [];
        }

        // The first word not before typed, then every word starting with it.
        int first = Array.BinarySearch(this.sortedWords, typed, StringComparer.Ordinal);
        if (first < 0)
        {
            first = ~first;
        }

        var matched = new SortedSet<int>();
        for (int index = first;
            index < this.sortedWords.Length && this.sortedWords[index].StartsWith(typed, StringComparison.Ordinal);
            index++)
        {
            matched.UnionWith(this.groupsOfWord[this.sortedWords[index]]);
        }

        return [.. matched.SelectMany(group => this.groups[group]).Distinct()];
    }

    /// <summary>
    /// <paramref name="folded"/> — a folded text (see <see cref="EmojiSearch.Fold"/>) —, every symbol of a symbol group
    /// read as the first symbol of its class: with <c>["'", "`"]</c>, <c>```cs</c> → <c>'''cs</c>. One character for
    /// one: the length is kept. The text itself when it holds no such symbol.
    /// </summary>
    public string Canonical(string folded)
    {
        if (this.canonicalSymbols.Count == 0 || !folded.Any(this.canonicalSymbols.ContainsKey))
        {
            return folded;
        }

        return string.Create(folded.Length, (Text: folded, Map: this.canonicalSymbols), static (span, state) =>
        {
            for (int index = 0; index < span.Length; index++)
            {
                char character = state.Text[index];
                span[index] = state.Map.TryGetValue(character, out char canonical) ? canonical : character;
            }
        });
    }

    /// <summary>
    /// The character keys and symbol keywords of <paramref name="emoji"/>, read through <see cref="Canonical"/> — the
    /// emoji's own lists when there is no symbol group.
    /// </summary>
    public SymbolKeys KeysOf(Emoji emoji) => this.keysOfEmoji.GetValue(emoji, this.ComputeKeysOf);

    private SymbolKeys ComputeKeysOf(Emoji emoji) => this.canonicalSymbols.Count == 0
        ? new SymbolKeys(emoji.CharacterKeys, emoji.SymbolKeywords)
        : new SymbolKeys(
            [.. emoji.CharacterKeys.Select(this.Canonical).Distinct()],
            [.. emoji.SymbolKeywords.Select(keyword => keyword with { Word = this.Canonical(keyword.Word) })]);

    /// <summary>
    /// The synonyms of <paramref name="emoji"/>, for the details panel: the other words of every group holding one of
    /// its keyword words, the words among its keyword words left out — each once, in the file's order. 🚗 →
    /// <c>bagnole</c>, <c>tuture</c>…; none when no group holds one of its words. Then the symbols equivalent to a
    /// character key of the emoji that is itself a symbol of a group — an alias or its text, typed whole: <c>`</c> →
    /// <c>'</c>; a symbol only inside a keyword (<c>o’clock</c>) adds nothing.
    /// </summary>
    public IReadOnlyList<string> SynonymsOf(Emoji emoji) => this.synonymsOfEmoji.GetValue(emoji, this.ComputeSynonymsOf);

    private IReadOnlyList<string> ComputeSynonymsOf(Emoji emoji)
    {
        HashSet<string> own = emoji.Keywords.Select(keyword => keyword.Word).ToHashSet(StringComparer.Ordinal);
        var matched = new SortedSet<int>();
        foreach (string word in own)
        {
            if (this.groupsOfWord.TryGetValue(word, out int[]? holding))
            {
                matched.UnionWith(holding);
            }
        }

        IEnumerable<string> words = matched.SelectMany(group => this.groups[group]).Where(word => !own.Contains(word));
        HashSet<char> ownSymbols = [.. emoji.CharacterKeys.Where(key => key.Length == 1).Select(key => key[0])];
        IEnumerable<string> symbols = this.symbolClasses
            .Where(symbolClass => symbolClass.Any(ownSymbols.Contains))
            .SelectMany(symbolClass => symbolClass.Where(symbol => !ownSymbols.Contains(symbol)))
            .Select(symbol => symbol.ToString());
        return [.. words.Concat(symbols).Distinct()];
    }

    /// <summary>
    /// The synonyms of <see cref="FileName"/> when it is valid. Missing, the file is written from the embedded list, then
    /// that list is used; invalid or unreadable, the embedded list is used and the file left as it is.
    /// </summary>
    public static LoadResult Load()
    {
        byte[] embedded = ReadEmbedded();
        SearchSynonyms embeddedSynonyms = Parse(embedded, out _)
            ?? throw new InvalidOperationException("The embedded synonyms are not valid.");

        byte[]? file;
        try
        {
            file = File.Exists(FilePath) ? File.ReadAllBytes(FilePath) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"SearchSynonyms: {FileName} not read — {exception.Message}");
            return new LoadResult(embeddedSynonyms, null);
        }

        if (file is null)
        {
            Debug.WriteLine($"SearchSynonyms: {FileName} missing — written from the embedded copy");
            try
            {
                Write(embedded);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine($"SearchSynonyms: {FileName} not written — {exception.Message}");
            }

            return new LoadResult(embeddedSynonyms, null);
        }

        if (Parse(file, out string? error) is SearchSynonyms synonyms)
        {
            return new LoadResult(synonyms, null);
        }

        Debug.WriteLine($"SearchSynonyms: {FileName} invalid — the embedded copy used, the file kept: {error}");
        return new LoadResult(embeddedSynonyms, error);
    }

    /// <summary>
    /// Parses a synonyms file: <c>{ "groups": [ ["car", "voiture"], … ] }</c>. Null when it is not valid — not JSON, or
    /// no <c>groups</c> list —, <paramref name="error"/> then saying why.
    /// </summary>
    public static SearchSynonyms? Parse(byte[] json, out string? error)
    {
        ReadOnlyMemory<byte> content = json;
        if (json.AsSpan().StartsWith((ReadOnlySpan<byte>)[0xEF, 0xBB, 0xBF]))
        {
            content = content[3..];
        }

        try
        {
            using JsonDocument document = JsonDocument.Parse(content, JsonOptions);
            if (document.RootElement.ValueKind != JsonValueKind.Object
                || !document.RootElement.TryGetProperty("groups", out JsonElement groups)
                || groups.ValueKind != JsonValueKind.Array)
            {
                error = "no \"groups\" list.";
                return null;
            }

            error = null;
            return FromGroups(groups.EnumerateArray()
                .Where(group => group.ValueKind == JsonValueKind.Array)
                .Select(group => group.EnumerateArray()
                    .Where(entry => entry.ValueKind == JsonValueKind.String)
                    .Select(entry => entry.GetString()!)));
        }
        catch (JsonException exception)
        {
            error = exception.Message;
            return null;
        }
    }

    // Each entry normalized to one word — none or several left out — or kept as one symbol; each group keeps its words
    // when it has two at least, its symbols likewise.
    private static SearchSynonyms FromGroups(IEnumerable<IEnumerable<string>> groups)
    {
        string[][] entries = [.. groups.Select(group => group.ToArray())];
        return new(
            [
                .. entries
                    .Select(group => group
                        .Select(EmojiSearch.Words)
                        .Where(entryWords => entryWords.Length == 1)
                        .Select(entryWords => entryWords[0])
                        .Distinct()
                        .ToArray())
                    .Where(words => words.Length >= 2),
            ],
            [
                .. entries
                    .Select(group => group
                        .Select(SymbolOf)
                        .OfType<char>()
                        .Distinct()
                        .ToArray())
                    .Where(symbols => symbols.Length >= 2),
            ]);
    }

    // An entry standing for one symbol — one character, neither a letter, a digit nor a space, once trimmed and folded
    // (’ is read as ') —; null for any other entry.
    private static char? SymbolOf(string entry)
    {
        string folded = EmojiSearch.Fold(entry.Trim());
        return folded.Length == 1 && !char.IsLetterOrDigit(folded[0]) && !char.IsWhiteSpace(folded[0]) ? folded[0] : null;
    }

    // The symbol groups joined where they share a symbol, each class in the order its symbols first appear: its first
    // symbol is the one the others are read as.
    private static char[][] SymbolClasses(char[][] symbolGroups)
    {
        var order = new List<char>();
        var parent = new Dictionary<char, char>();
        char Root(char symbol)
        {
            while (parent[symbol] != symbol)
            {
                symbol = parent[symbol];
            }

            return symbol;
        }

        foreach (char[] group in symbolGroups)
        {
            foreach (char symbol in group)
            {
                if (parent.TryAdd(symbol, symbol))
                {
                    order.Add(symbol);
                }
            }

            foreach (char symbol in group.Skip(1))
            {
                char first = Root(group[0]);
                char other = Root(symbol);
                if (first == other)
                {
                    continue;
                }

                // The root met first in the file stays the root: it is its class's first symbol.
                if (order.IndexOf(first) < order.IndexOf(other))
                {
                    parent[other] = first;
                }
                else
                {
                    parent[first] = other;
                }
            }
        }

        return [.. order.GroupBy(Root).Select(symbolClass => symbolClass.ToArray())];
    }

    // Written through a temporary file then a replace: a crash never leaves it half-written. Throws IOException or
    // UnauthorizedAccessException when it cannot be written; the temporary file is then deleted.
    private static void Write(byte[] content)
    {
        string temporary = Path.Combine(AppContext.BaseDirectory, TemporaryFileName);
        try
        {
            File.WriteAllBytes(temporary, content);
            File.Move(temporary, FilePath, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            try
            {
                File.Delete(temporary);
            }
            catch (Exception deleteException) when (deleteException is IOException or UnauthorizedAccessException)
            {
            }

            throw;
        }
    }

    private static byte[] ReadEmbedded()
    {
        using Stream stream = typeof(SearchSynonyms).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Missing embedded resource {ResourceName}.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }
}
