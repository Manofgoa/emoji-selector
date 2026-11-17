using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace EmojiSelector.Data;

/// <summary>
/// The <b>snippet groups</b>: named lists of texts awkward to type (<c>```cs</c>, <c>`</c>, <c>=&gt;</c>), one tab each
/// after the special characters', read at launch from <see cref="FileName"/> next to the exe — a file the user may
/// edit. A copy of the default groups is embedded in the exe: it writes the file when it is missing, never over an
/// existing one, so the user's edits win over a newer exe.
/// </summary>
/// <remarks>
/// An invalid file — not JSON, or without a <c>groups</c> list — is kept as it is, for the user to fix: the embedded
/// groups are used meanwhile, and <see cref="LoadResult.Error"/> says why. Inside a valid file, a snippet without its
/// text, or whose text holds a line break, is left out; a text given twice — in its group or another — keeps its first
/// entry; a group without a name or a snippet is left out; missing names and aliases are empty. A folder that cannot be
/// written is not an error: the embedded groups are used in memory.
/// </remarks>
internal static class SnippetGroups
{
    public const string FileName = "snippet-groups.json";

    /// <summary>The file being written, before it replaces <see cref="FileName"/>.</summary>
    public const string TemporaryFileName = FileName + ".tmp";

    /// <summary>The tab glyph of a group without a valid <c>icon</c>: Code, in Segoe Fluent Icons and Segoe MDL2 Assets.</summary>
    public const char DefaultIcon = '';

    private const string ResourceName = "EmojiSelector.Data.SnippetGroups.json";

    // The icon fonts' glyphs: Unicode's private use area.
    private const int FirstIcon = 0xE000;
    private const int LastIcon = 0xF8FF;

    // Lenient on what a hand edit leaves behind: comments and trailing commas are read.
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static string FilePath => Path.Combine(AppContext.BaseDirectory, FileName);

    /// <summary>
    /// The groups to offer, each one a category in the file's order — its section's header a "…" button —, and the
    /// reason the user's file is not valid: null when it is, or when there was none.
    /// </summary>
    public sealed record LoadResult(IReadOnlyList<EmojiCategory> Groups, string? Error);

    /// <summary>
    /// The groups of <see cref="FileName"/> when it is valid. Missing, the file is written from the embedded groups,
    /// then those are used; invalid or unreadable, the embedded groups are used and the file left as it is.
    /// </summary>
    public static LoadResult Load()
    {
        byte[] embedded = ReadEmbedded();
        IReadOnlyList<EmojiCategory> embeddedGroups = Parse(embedded, out _)
            ?? throw new InvalidOperationException("The embedded snippet groups are not valid.");

        byte[]? file;
        try
        {
            file = File.Exists(FilePath) ? File.ReadAllBytes(FilePath) : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"SnippetGroups: {FileName} not read — {exception.Message}");
            return new LoadResult(embeddedGroups, null);
        }

        if (file is null)
        {
            Debug.WriteLine($"SnippetGroups: {FileName} missing — written from the embedded copy");
            try
            {
                Write(embedded);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine($"SnippetGroups: {FileName} not written — {exception.Message}");
            }

            return new LoadResult(embeddedGroups, null);
        }

        if (Parse(file, out string? error) is IReadOnlyList<EmojiCategory> groups)
        {
            return new LoadResult(groups, null);
        }

        Debug.WriteLine($"SnippetGroups: {FileName} invalid — the embedded copy used, the file kept: {error}");
        return new LoadResult(embeddedGroups, error);
    }

    /// <summary>
    /// Parses a snippet groups file into one category per group, in the file's order, every snippet a text of the grid
    /// (<see cref="Emoji.IsSnippet"/>). Null when it is not valid, <paramref name="error"/> then saying why.
    /// </summary>
    public static IReadOnlyList<EmojiCategory>? Parse(byte[] json, out string? error)
    {
        FileEntry? file;
        try
        {
            file = JsonSerializer.Deserialize<FileEntry>(json, JsonOptions);
        }
        catch (JsonException exception)
        {
            error = exception.Message;
            return null;
        }

        if (file?.Groups is not List<GroupEntry?> groupEntries)
        {
            error = "no \"groups\" list.";
            return null;
        }

        error = null;
        var seen = new HashSet<string>();
        var groups = new List<EmojiCategory>();
        foreach (GroupEntry? group in groupEntries)
        {
            if (string.IsNullOrWhiteSpace(group?.Name))
            {
                continue;
            }

            List<Emoji> snippets = (group.Snippets ?? [])
                .Where(entry => !string.IsNullOrEmpty(entry?.Text) && !entry.Text.Any(character => character is '\r' or '\n')
                    && seen.Add(entry.Text))
                .Select(entry => CreateSnippet(entry!))
                .ToList();
            if (snippets.Count > 0)
            {
                groups.Add(new EmojiCategory(group.Name.Trim(), IconOf(group.Icon), snippets, HasMenu: true));
            }
        }

        return groups;
    }

    // A snippet: a text of the grid, searched like a special character — and its text's words holding a symbol are
    // name symbol keywords too, first, so a typed part of it finds it: ' (or `) finds ```cs, = finds => and !=.
    private static Emoji CreateSnippet(SnippetEntry entry)
    {
        Emoji snippet = SpecialCharacters.CreateText(entry.Text!, entry.Name, entry.FrenchName, entry.Aliases);
        return snippet with
        {
            IsSnippet = true,
            SymbolKeywords =
            [
                .. EmojiSearch.SymbolWords(entry.Text!)
                    .Select(word => new EmojiKeyword(word, IsName: true))
                    .Concat(snippet.SymbolKeywords)
                    .DistinctBy(keyword => keyword.Word),
            ],
        };
    }

    /// <summary>
    /// A group's tab glyph: its <c>icon</c>, a code point of the icon fonts in hex (<c>E943</c>); <see cref="DefaultIcon"/>
    /// when missing, not hex, or out of their private use area.
    /// </summary>
    public static char IconOf(string? icon) =>
        int.TryParse(icon?.Trim(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int code)
            && code is >= FirstIcon and <= LastIcon
            ? (char)code
            : DefaultIcon;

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
        using Stream stream = typeof(SnippetGroups).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"Missing embedded resource {ResourceName}.");
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    // The file as read: anything may be missing.
    private sealed record FileEntry(List<GroupEntry?>? Groups);

    private sealed record GroupEntry(string? Name, string? Icon, List<SnippetEntry?>? Snippets);

    private sealed record SnippetEntry(string? Text, string? Name, string? FrenchName, List<string?>? Aliases);
}
