namespace EmojiSelector.UI;

/// <summary>
/// Where everything sits in the <see cref="EmojiGrid"/>, in content coordinates (y = 0 at the top of the first
/// section, before scrolling): one section per category — its header, then its emojis in fixed-size cells, as many
/// columns as the width holds. Every cell has the same width, so the columns line up; a section may have taller
/// cells (<see cref="Section.RowHeight"/>). Each section starts on a new row.
/// </summary>
/// <remarks>
/// A section with <b>spans</b> (<see cref="Section.Spans"/>) gives an item several cells side by side — a snippet's
/// text wider than a cell —: its rows are packed, a new row starting before an item that does not fit, and each item
/// keeps the column it starts at. Without spans, every item is one cell and its column is its place in its row.
/// </remarks>
/// <remarks>
/// A section with <b>sub-categories</b> (<see cref="Section.Breaks"/>) starts a new row at each of them, and leaves
/// its label column on its left — <see cref="Section.LabelWidth"/>, its own: it holds fewer columns. A sub-category
/// longer than a row continues on the next ones.
/// </remarks>
internal sealed class EmojiGridLayout
{
    private readonly Section[] sections;
    private readonly int[] counts;
    private readonly int[] headerTops;
    private readonly int[] cellsTops;

    // Each section's left edge, column count, and the index of the first emoji of each of its rows.
    private readonly int[] lefts;
    private readonly int[] columns;
    private readonly int[][] rowStarts;
    private readonly int width;

    // Each item's span and starting column, for a section with spans; null for the others.
    private readonly int[]?[] spans;
    private readonly int[]?[] columnStarts;

    /// <param name="sections">Each section's emoji count and row bounds, in order.</param>
    /// <param name="width">The width the cells fit in, padding included.</param>
    /// <param name="viewportHeight">The visible height: the content is tall enough to bring the last header to the top.</param>
    public EmojiGridLayout(IReadOnlyList<Section> sections, int width, int viewportHeight, int cellSize, int headerHeight, int padding)
    {
        this.sections = [.. sections];
        this.CellSize = cellSize;
        this.HeaderHeight = headerHeight;
        this.Padding = padding;
        this.width = width;
        this.Columns = Math.Max(1, (width - 2 * padding) / cellSize);

        this.lefts = [.. sections.Select(section => padding + LabelColumn(section))];
        this.columns = [.. sections.Select(section => Math.Max(1, (width - 2 * padding - LabelColumn(section)) / cellSize))];

        // A span never wider than its section's row: a narrow window clamps it.
        this.spans = [.. sections.Select((section, index) => section.Spans is null ? null
            : Enumerable.Range(0, section.Count)
                .Select(item => Math.Clamp(item < section.Spans.Count ? section.Spans[item] : 1, 1, this.columns[index]))
                .ToArray())];

        // A section with a row limit shows only the emojis its rows hold: more or fewer as the columns change.
        this.counts = new int[this.sections.Length];
        this.rowStarts = new int[this.sections.Length][];
        this.columnStarts = new int[]?[this.sections.Length];
        for (int section = 0; section < this.sections.Length; section++)
        {
            (List<int> starts, this.columnStarts[section]) = Pack(
                this.sections[section].Breaks, this.sections[section].Count, this.columns[section], this.spans[section]);
            this.counts[section] = this.sections[section].Count;
            if (this.sections[section].MaxRows is int maxRows && starts.Count > maxRows)
            {
                this.counts[section] = starts[maxRows];
                starts.RemoveRange(maxRows, starts.Count - maxRows);
            }

            this.rowStarts[section] = [.. starts];
        }

        this.headerTops = new int[this.counts.Length];
        this.cellsTops = new int[this.counts.Length];

        int y = 0;
        for (int section = 0; section < this.counts.Length; section++)
        {
            this.headerTops[section] = y;
            y += headerHeight;
            this.cellsTops[section] = y;
            y += this.RowCount(section) * this.RowHeight(section);
        }

        // Without the room below the last section, a short last section could never scroll its header to the top:
        // its tab could not become the active one.
        int lastHeaderTop = this.counts.Length == 0 ? 0 : this.headerTops[^1];
        this.ContentHeight = Math.Max(y + padding, lastHeaderTop + viewportHeight);
    }

    /// <summary>The columns of a section without sub-categories.</summary>
    public int Columns { get; }

    public int CellSize { get; }

    public int HeaderHeight { get; }

    public int Padding { get; }

    public int ContentHeight { get; }

    public int SectionCount => this.counts.Length;

    /// <summary>The top of <paramref name="section"/>'s header: the scroll offset bringing it to the top.</summary>
    public int HeaderTop(int section) => this.headerTops[section];

    /// <summary>The cell of an emoji, in content coordinates.</summary>
    public Rectangle CellBounds(int section, int index)
    {
        int row = this.RowOf(section, index);
        return new(
            this.lefts[section] + this.ColumnOf(section, index) * this.CellSize,
            this.cellsTops[section] + row * this.RowHeight(section),
            this.SpanOf(section, index) * this.CellSize,
            this.RowHeight(section));
    }

    /// <summary>
    /// The label of the sub-category starting at <paramref name="start"/> in <paramref name="section"/>, in content
    /// coordinates: the label column, on the sub-category's first row.
    /// </summary>
    public Rectangle LabelBounds(int section, int start)
    {
        Rectangle cell = this.CellBounds(section, start);
        return new(this.Padding, cell.Top, LabelColumn(this.sections[section]), cell.Height);
    }

    /// <summary>
    /// The section whose tab is active at scroll offset <paramref name="offset"/>: the last one whose header is at
    /// or above the top of the viewport.
    /// </summary>
    public int SectionAt(int offset)
    {
        int section = 0;
        while (section + 1 < this.headerTops.Length && this.headerTops[section + 1] <= offset)
        {
            section++;
        }

        return section;
    }

    /// <summary>The emoji under <paramref name="point"/> (content coordinates), null over a header, a label or a blank.</summary>
    public (int Section, int Index)? HitTest(Point point)
    {
        for (int section = 0; section < this.counts.Length; section++)
        {
            int top = this.cellsTops[section];
            int bottom = top + this.RowCount(section) * this.RowHeight(section);
            if (point.Y >= top && point.Y < bottom)
            {
                int row = (point.Y - top) / this.RowHeight(section);
                int column = (point.X - this.lefts[section]) / this.CellSize;
                if (point.X < this.lefts[section] || column >= this.columns[section] || row >= this.rowStarts[section].Length)
                {
                    return null;
                }

                return this.ItemAt(section, row, column) is int index ? (section, index) : null;
            }
        }

        return null;
    }

    /// <summary>
    /// The button at the right end of <paramref name="section"/>'s header — a custom group's "…" — in content
    /// coordinates: <paramref name="buttonWidth"/> wide, as high as the header.
    /// </summary>
    public Rectangle HeaderButton(int section, int buttonWidth) =>
        new(this.width - this.Padding - buttonWidth, this.headerTops[section], buttonWidth, this.HeaderHeight);

    /// <summary>
    /// Where an emoji dragged inside <paramref name="section"/> would be dropped for <paramref name="point"/> (content
    /// coordinates): the index of the emoji it would go before — the section's count for its end — and the top of the
    /// gap between two cells it goes in, the gap nearest the point on the point's row. A point out of the section
    /// counts as on its nearest row.
    /// </summary>
    public (int Index, Point Gap) Insertion(int section, Point point)
    {
        int rowHeight = this.RowHeight(section);
        int rows = this.rowStarts[section].Length;
        if (rows == 0)
        {
            return (0, new Point(this.lefts[section], this.cellsTops[section]));
        }

        int row = Math.Clamp((point.Y - this.cellsTops[section]) / rowHeight, 0, rows - 1);
        int start = this.rowStarts[section][row];
        int length = this.RowLength(section, row);

        // The gaps: before each item of the row, then after its last one — the nearest, the right one on a tie.
        int best = 0;
        int bestX = 0;
        int bestDistance = int.MaxValue;
        for (int gap = 0; gap <= length; gap++)
        {
            int column = gap < length
                ? this.ColumnOf(section, start + gap)
                : this.ColumnOf(section, start + length - 1) + this.SpanOf(section, start + length - 1);
            int x = this.lefts[section] + column * this.CellSize;
            int distance = Math.Abs(point.X - x);
            if (distance <= bestDistance)
            {
                (best, bestX, bestDistance) = (gap, x, distance);
            }
        }

        return (start + best, new Point(bestX, this.cellsTops[section] + row * rowHeight));
    }

    /// <summary>The sections' cells overlapping the band [top, bottom), for painting the visible ones only.</summary>
    public IEnumerable<(int Section, int Index)> CellsIn(int top, int bottom)
    {
        for (int section = 0; section < this.counts.Length; section++)
        {
            int cellsTop = this.cellsTops[section];
            if (bottom <= cellsTop)
            {
                continue;
            }

            int rowHeight = this.RowHeight(section);
            int firstRow = Math.Max(0, (top - cellsTop) / rowHeight);
            int lastRow = Math.Min(this.rowStarts[section].Length - 1, (bottom - 1 - cellsTop) / rowHeight);

            for (int row = firstRow; row <= lastRow; row++)
            {
                int start = this.rowStarts[section][row];
                for (int column = 0; column < this.RowLength(section, row); column++)
                {
                    yield return (section, start + column);
                }
            }
        }
    }

    /// <summary>The first emoji of the grid, null when every section is empty.</summary>
    public (int Section, int Index)? First() => this.FirstOf(this.NextNonEmpty(-1));

    /// <summary>The last emoji of the grid, null when every section is empty.</summary>
    public (int Section, int Index)? Last() => this.LastOf(this.PreviousNonEmpty(this.counts.Length));

    /// <summary>The first emoji of <paramref name="section"/>, null when it is empty.</summary>
    public (int Section, int Index)? FirstOf(int section) =>
        section >= 0 && section < this.counts.Length && this.counts[section] > 0 ? (section, 0) : null;

    /// <summary>The last emoji of <paramref name="section"/>, null when it is empty.</summary>
    public (int Section, int Index)? LastOf(int section) =>
        section >= 0 && section < this.counts.Length && this.counts[section] > 0 ? (section, this.counts[section] - 1) : null;

    /// <summary>The emoji after <paramref name="cell"/> in grid order — across rows and sections; null after the last.</summary>
    public (int Section, int Index)? Next((int Section, int Index) cell) =>
        cell.Index + 1 < this.counts[cell.Section] ? (cell.Section, cell.Index + 1) : this.FirstOf(this.NextNonEmpty(cell.Section));

    /// <summary>The emoji before <paramref name="cell"/> in grid order — across rows and sections; null before the first.</summary>
    public (int Section, int Index)? Previous((int Section, int Index) cell) =>
        cell.Index > 0 ? (cell.Section, cell.Index - 1) : this.LastOf(this.PreviousNonEmpty(cell.Section));

    /// <summary>
    /// The emoji one row below <paramref name="cell"/>, under its centre's column: the next section's first row after a
    /// section's last row; a shorter row gives its last emoji. Null on the grid's last row.
    /// </summary>
    public (int Section, int Index)? Below((int Section, int Index) cell)
    {
        int row = this.RowOf(cell.Section, cell.Index);
        double column = this.CentreOf(cell.Section, cell.Index);
        if (row + 1 < this.rowStarts[cell.Section].Length)
        {
            return (cell.Section, this.CellOfRow(cell.Section, row + 1, column));
        }

        int next = this.NextNonEmpty(cell.Section);
        return next < this.counts.Length ? (next, this.CellOfRow(next, 0, column)) : null;
    }

    /// <summary>
    /// The emoji one row above <paramref name="cell"/>, over its centre's column: the previous section's last row above
    /// a section's first row; a shorter row gives its last emoji. Null on the grid's first row.
    /// </summary>
    public (int Section, int Index)? Above((int Section, int Index) cell)
    {
        int row = this.RowOf(cell.Section, cell.Index);
        double column = this.CentreOf(cell.Section, cell.Index);
        if (row > 0)
        {
            return (cell.Section, this.CellOfRow(cell.Section, row - 1, column));
        }

        int previous = this.PreviousNonEmpty(cell.Section);
        return previous < 0 ? null : (previous, this.CellOfRow(previous, this.rowStarts[previous].Length - 1, column));
    }

    private int NextNonEmpty(int section)
    {
        do
        {
            section++;
        }
        while (section < this.counts.Length && this.counts[section] == 0);

        return section;
    }

    private int PreviousNonEmpty(int section)
    {
        do
        {
            section--;
        }
        while (section >= 0 && this.counts[section] == 0);

        return section;
    }

    /// <summary>The height of <paramref name="section"/>'s cells: <see cref="CellSize"/> unless it has its own.</summary>
    public int RowHeight(int section) => this.sections[section].RowHeight ?? this.CellSize;

    private int RowCount(int section) => Math.Max(this.sections[section].MinRows, this.rowStarts[section].Length);

    // The emojis of a row: up to the next row's first one, or the section's end.
    private int RowLength(int section, int row) =>
        (row + 1 < this.rowStarts[section].Length ? this.rowStarts[section][row + 1] : this.counts[section]) - this.rowStarts[section][row];

    // The row holding an emoji: the last one starting at or before it.
    private int RowOf(int section, int index)
    {
        int[] starts = this.rowStarts[section];
        int found = Array.BinarySearch(starts, index);
        return found >= 0 ? found : Math.Max(0, ~found - 1);
    }

    // The emoji of a row covering a column — a fractional one, an item's centre; a shorter row gives its last emoji.
    private int CellOfRow(int section, int row, double column) =>
        this.ItemAt(section, row, (int)Math.Floor(column)) ?? this.rowStarts[section][row] + this.RowLength(section, row) - 1;

    // The item of a row covering a column; null past the row's end.
    private int? ItemAt(int section, int row, int column)
    {
        int start = this.rowStarts[section][row];
        int length = this.RowLength(section, row);
        if (this.columnStarts[section] is not int[] columns)
        {
            return column >= 0 && column < length ? start + column : null;
        }

        for (int index = start; index < start + length; index++)
        {
            if (column >= columns[index] && column < columns[index] + this.SpanOf(section, index))
            {
                return index;
            }
        }

        return null;
    }

    // The column an item starts at, in its row.
    private int ColumnOf(int section, int index) =>
        this.columnStarts[section] is int[] columns ? columns[index] : index - this.rowStarts[section][this.RowOf(section, index)];

    // The cells an item takes side by side: 1 without spans.
    private int SpanOf(int section, int index) => this.spans[section] is int[] spans ? spans[index] : 1;

    // The column at an item's horizontal centre, the one the row above or below is read at.
    private double CentreOf(int section, int index) => this.ColumnOf(section, index) + this.SpanOf(section, index) / 2.0;

    // A section's label column: none without sub-categories.
    private static int LabelColumn(Section section) => section.Breaks is null ? 0 : section.LabelWidth;

    // The first emoji of each row — a new row every columns emojis, and at every break: a sub-category's first emoji —,
    // and with spans each item's starting column: a new row before an item that does not fit in what is left.
    private static (List<int> Starts, int[]? Columns) Pack(IReadOnlyList<int>? breaks, int count, int columns, int[]? spans)
    {
        var starts = new List<int>();
        int[]? columnStarts = spans is null ? null : new int[count];
        int[] bounds = [.. (breaks ?? []).Where(start => start > 0 && start < count).Prepend(0).Distinct().Order(), count];
        for (int run = 0; run + 1 < bounds.Length; run++)
        {
            if (spans is null)
            {
                for (int start = bounds[run]; start < bounds[run + 1]; start += columns)
                {
                    starts.Add(start);
                }

                continue;
            }

            int used = 0;
            for (int index = bounds[run]; index < bounds[run + 1]; index++)
            {
                if (index == bounds[run] || used + spans[index] > columns)
                {
                    starts.Add(index);
                    used = 0;
                }

                columnStarts![index] = used;
                used += spans[index];
            }
        }

        return (starts, columnStarts);
    }

    /// <summary>
    /// A section's size: its emoji count, at least <paramref name="MinRows"/> rows (room for a message when it is
    /// empty), at most <paramref name="MaxRows"/> when set; its cells <paramref name="RowHeight"/> high when set.
    /// <paramref name="Breaks"/>, when set, holds its sub-categories' first emojis: each one starts a row, its label
    /// column — <paramref name="LabelWidth"/> wide — left on their left. <paramref name="Spans"/>, when set, holds
    /// each item's width in cells — 1 for a square one —, clamped to the row.
    /// </summary>
    public readonly record struct Section(int Count, int MinRows = 0, int? MaxRows = null, int? RowHeight = null,
        IReadOnlyList<int>? Breaks = null, int LabelWidth = 0, IReadOnlyList<int>? Spans = null);
}
