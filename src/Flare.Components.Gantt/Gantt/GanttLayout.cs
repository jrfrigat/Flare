namespace Flare.Components.Gantt;

/// <summary>A bar placed on the drawing surface of a panel.</summary>
internal sealed class GanttBarLayout<TItem>
{
    internal static readonly GanttSegment[] NoSegments = [];

    public string Key { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;
    public TItem? Item { get; set; }
    public GanttSpan Span { get; set; }
    public string? Kind { get; set; }
    public string? Label { get; set; }
    public IReadOnlyList<GanttSegment> Segments { get; set; } = NoSegments;
    public double? Progress { get; set; }
    public bool IsSummary { get; set; }
    public bool IsSuggested { get; set; }
    public int Lane { get; set; }

    /// <summary>Box relative to the panel body's time area.</summary>
    public GanttBox Box { get; set; }

    /// <summary>Box relative to the row track.</summary>
    public GanttBox Local { get; set; }

    // Strings a render formats from the layout; a repeated render of the unchanged layout reuses them
    // instead of formatting every drawn bar again. Reset with the bar when it returns to the pool.
    internal string? CachedSlotKey { get; set; }
    internal string? CachedStyle { get; set; }
    internal string? CachedAriaLabel { get; set; }

    /// <summary>Clears every reference so a pooled bar never keeps the previous data alive.</summary>
    internal void Reset()
    {
        Key = string.Empty;
        RowKey = string.Empty;
        Item = default;
        Span = default;
        Kind = null;
        Label = null;
        Segments = NoSegments;
        Progress = null;
        IsSummary = false;
        IsSuggested = false;
        Lane = 0;
        Box = default;
        Local = default;
        CachedSlotKey = null;
        CachedStyle = null;
        CachedAriaLabel = null;
    }
}

/// <summary>A visible row of a panel with everything drawn on it.</summary>
internal sealed class GanttRowLayout<TRow, TItem>
{
    public int Index { get; set; }
    public string Key { get; set; } = string.Empty;
    public TRow Row { get; set; } = default!;
    public int Depth { get; set; }
    public bool HasChildren { get; set; }
    public bool Expanded { get; set; }
    public double Top { get; set; }
    public double Height { get; set; }
    public double LanesTop { get; set; }
    public List<GanttBarLayout<TItem>> Bars { get; } = [];
    public List<GanttCell> Cells { get; } = [];
    public List<GanttRegion> Regions { get; } = [];
    public List<GanttMarker> Markers { get; } = [];

    internal string? CachedRowStyle { get; set; }
    internal string? CachedTrackStyle { get; set; }
    internal string? CachedSideStyle { get; set; }

    /// <summary>Clears every reference while keeping the lists' capacity for the next layout.</summary>
    internal void Reset()
    {
        Index = 0;
        Key = string.Empty;
        Row = default!;
        Depth = 0;
        HasChildren = false;
        Expanded = false;
        Top = 0;
        Height = 0;
        LanesTop = 0;
        Bars.Clear();
        Cells.Clear();
        Regions.Clear();
        Markers.Clear();
        CachedRowStyle = null;
        CachedTrackStyle = null;
        CachedSideStyle = null;
    }
}

/// <summary>A connector between two placed bars.</summary>
internal sealed class GanttLinkLayout
{
    public GanttLink Link { get; set; } = null!;
    public string Path { get; set; } = string.Empty;
    public bool Critical { get; set; }
}
