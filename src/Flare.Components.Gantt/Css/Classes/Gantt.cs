namespace Flare.Css.Classes;

/// <summary><c>FlareGantt</c> timeline, its panels, rows and layers.</summary>
public static class Gantt
{
    /// <summary>The <c>flare-gantt</c> CSS class.</summary>
    public const string Root = "flare-gantt";
    /// <summary>The <c>flare-gantt--compact</c> CSS class.</summary>
    public const string Compact = "flare-gantt--compact";
    /// <summary>The <c>flare-gantt--panels</c> CSS class: the panels are laid out as resizable panes.</summary>
    public const string PanelsMode = "flare-gantt--panels";
    /// <summary>The <c>flare-gantt__scroll</c> CSS class.</summary>
    public const string Scroll = "flare-gantt__scroll";
    /// <summary>The <c>flare-gantt__panels</c> CSS class: the container of the chart's panels.</summary>
    public const string PanelsContainer = "flare-gantt__panels";
    /// <summary>The <c>flare-gantt__panel-scroll</c> CSS class: the scrollport wrapping a panel's body in the pane layout.</summary>
    public const string PanelScroll = "flare-gantt__panel-scroll";
    /// <summary>The <c>flare-gantt__panel-splitter</c> CSS class: the separator between adjacent resizable panels.</summary>
    public const string PanelSplitter = "flare-gantt__panel-splitter";
    /// <summary>The <c>flare-gantt__header</c> CSS class.</summary>
    public const string Header = "flare-gantt__header";
    /// <summary>The <c>flare-gantt__corner</c> CSS class.</summary>
    public const string Corner = "flare-gantt__corner";
    /// <summary>The <c>flare-gantt__side-splitter</c> CSS class: the separator on the row-header column's edge.</summary>
    public const string SideSplitter = "flare-gantt__side-splitter";
    /// <summary>The <c>flare-gantt__scale</c> CSS class.</summary>
    public const string Scale = "flare-gantt__scale";
    /// <summary>The <c>flare-gantt__scale-row</c> CSS class.</summary>
    public const string ScaleRow = "flare-gantt__scale-row";
    /// <summary>The <c>flare-gantt__scale-row--major</c> CSS class.</summary>
    public const string ScaleRowMajor = "flare-gantt__scale-row--major";
    /// <summary>The <c>flare-gantt__axis-captions</c> CSS class: the strip of axis-header captions.</summary>
    public const string AxisCaptions = "flare-gantt__axis-captions";
    /// <summary>The <c>flare-gantt__axis-caption</c> CSS class.</summary>
    public const string AxisCaption = "flare-gantt__axis-caption";
    /// <summary>The <c>flare-gantt__axis-caption--region</c> CSS class.</summary>
    public const string AxisCaptionRegion = "flare-gantt__axis-caption--region";
    /// <summary>The <c>flare-gantt__tick</c> CSS class.</summary>
    public const string Tick = "flare-gantt__tick";
    /// <summary>The <c>flare-gantt__tick--nonworking</c> CSS class.</summary>
    public const string TickNonWorking = "flare-gantt__tick--nonworking";
    /// <summary>The <c>flare-gantt__tick-caption</c> CSS class.</summary>
    public const string TickCaption = "flare-gantt__tick-caption";
    /// <summary>The <c>flare-gantt__panel</c> CSS class.</summary>
    public const string Panel = "flare-gantt__panel";
    /// <summary>The <c>flare-gantt__panel-header</c> CSS class.</summary>
    public const string PanelHeader = "flare-gantt__panel-header";
    /// <summary>The <c>flare-gantt__body</c> CSS class.</summary>
    public const string Body = "flare-gantt__body";
    /// <summary>The <c>flare-gantt__overlay</c> CSS class.</summary>
    public const string Overlay = "flare-gantt__overlay";
    /// <summary>The <c>flare-gantt__overlay--front</c> CSS class.</summary>
    public const string OverlayFront = "flare-gantt__overlay--front";
    /// <summary>The <c>flare-gantt__gridline</c> CSS class.</summary>
    public const string GridLine = "flare-gantt__gridline";
    /// <summary>The <c>flare-gantt__nonworking</c> CSS class.</summary>
    public const string NonWorking = "flare-gantt__nonworking";
    /// <summary>The <c>flare-gantt__row</c> CSS class.</summary>
    public const string Row = "flare-gantt__row";
    /// <summary>The <c>flare-gantt__row--parent</c> CSS class.</summary>
    public const string RowParent = "flare-gantt__row--parent";
    /// <summary>The <c>flare-gantt__side</c> CSS class.</summary>
    public const string Side = "flare-gantt__side";
    /// <summary>The <c>flare-gantt__side-content</c> CSS class.</summary>
    public const string SideContent = "flare-gantt__side-content";
    /// <summary>The <c>flare-gantt__toggle</c> CSS class.</summary>
    public const string Toggle = "flare-gantt__toggle";
    /// <summary>The <c>flare-gantt__toggle--expanded</c> CSS class.</summary>
    public const string ToggleExpanded = "flare-gantt__toggle--expanded";
    /// <summary>The <c>flare-gantt__toggle-space</c> CSS class.</summary>
    public const string ToggleSpace = "flare-gantt__toggle-space";
    /// <summary>The <c>flare-gantt__track</c> CSS class.</summary>
    public const string Track = "flare-gantt__track";
    /// <summary>The <c>flare-gantt__region</c> CSS class.</summary>
    public const string Region = "flare-gantt__region";
    /// <summary>The <c>flare-gantt__region-label</c> CSS class.</summary>
    public const string RegionLabel = "flare-gantt__region-label";
    /// <summary>The <c>flare-gantt__cell</c> CSS class.</summary>
    public const string Cell = "flare-gantt__cell";
    /// <summary>The <c>flare-gantt__bar-slot</c> CSS class.</summary>
    public const string BarSlot = "flare-gantt__bar-slot";
    /// <summary>The <c>flare-gantt__bar</c> CSS class.</summary>
    public const string Bar = "flare-gantt__bar";
    /// <summary>The <c>flare-gantt__bar--summary</c> CSS class.</summary>
    public const string BarSummary = "flare-gantt__bar--summary";
    /// <summary>The <c>flare-gantt__bar--selected</c> CSS class.</summary>
    public const string BarSelected = "flare-gantt__bar--selected";
    /// <summary>The <c>flare-gantt__bar--critical</c> CSS class.</summary>
    public const string BarCritical = "flare-gantt__bar--critical";
    /// <summary>The <c>flare-gantt__bar--suggested</c> CSS class.</summary>
    public const string BarSuggested = "flare-gantt__bar--suggested";
    /// <summary>The <c>flare-gantt__bar--preview</c> CSS class.</summary>
    public const string BarPreview = "flare-gantt__bar--preview";
    /// <summary>The <c>flare-gantt__bar--link-source</c> CSS class.</summary>
    public const string BarLinkSource = "flare-gantt__bar--link-source";
    /// <summary>The <c>flare-gantt__bar-content</c> CSS class.</summary>
    public const string BarContent = "flare-gantt__bar-content";
    /// <summary>The <c>flare-gantt__handle</c> CSS class.</summary>
    public const string Handle = "flare-gantt__handle";
    /// <summary>The <c>flare-gantt__handle--start</c> CSS class.</summary>
    public const string HandleStart = "flare-gantt__handle--start";
    /// <summary>The <c>flare-gantt__handle--end</c> CSS class.</summary>
    public const string HandleEnd = "flare-gantt__handle--end";
    /// <summary>The <c>flare-gantt__segment</c> CSS class.</summary>
    public const string Segment = "flare-gantt__segment";
    /// <summary>The <c>flare-gantt__progress</c> CSS class.</summary>
    public const string Progress = "flare-gantt__progress";
    /// <summary>The <c>flare-gantt__marker</c> CSS class.</summary>
    public const string Marker = "flare-gantt__marker";
    /// <summary>The <c>flare-gantt__marker-label</c> CSS class.</summary>
    public const string MarkerLabel = "flare-gantt__marker-label";
    /// <summary>The <c>flare-gantt__links</c> CSS class.</summary>
    public const string Links = "flare-gantt__links";
    /// <summary>The <c>flare-gantt__link</c> CSS class.</summary>
    public const string Link = "flare-gantt__link";
    /// <summary>The <c>flare-gantt__link--critical</c> CSS class.</summary>
    public const string LinkCritical = "flare-gantt__link--critical";
    /// <summary>The <c>flare-gantt__link-handle</c> CSS class: the grip at a bar's end a link is drawn from.</summary>
    public const string LinkHandle = "flare-gantt__link-handle";
    /// <summary>The <c>flare-gantt__link--draft</c> CSS class: the connector that follows the pointer while a link is drawn.</summary>
    public const string LinkDraft = "flare-gantt__link--draft";
    /// <summary>The <c>flare-gantt__arrow</c> CSS class: the arrowhead at the end of a connector.</summary>
    public const string Arrow = "flare-gantt__arrow";
    /// <summary>The <c>flare-gantt__drop</c> CSS class.</summary>
    public const string Drop = "flare-gantt__drop";
    /// <summary>The <c>flare-gantt__drop-unit</c> CSS class: the lit unit under the pointer inside a row drop zone.</summary>
    public const string DropUnit = "flare-gantt__drop-unit";
    /// <summary>The <c>flare-gantt__spacer</c> CSS class: the height of the rows a virtualized panel skips above the drawn ones.</summary>
    public const string Spacer = "flare-gantt__spacer";

    /// <summary>A bar slot that is a drop zone for payloads dropped onto the item.</summary>
    public const string ItemDrop = "flare-gantt__item-drop";
    /// <summary>The <c>flare-gantt__announce</c> CSS class.</summary>
    public const string Announce = "flare-gantt__announce";

    /// <summary>The <c>flare-gantt-legend</c> CSS class.</summary>
    public const string Legend = "flare-gantt-legend";
    /// <summary>The <c>flare-gantt-legend__item</c> CSS class.</summary>
    public const string LegendItem = "flare-gantt-legend__item";
    /// <summary>The <c>flare-gantt-legend__sample</c> CSS class.</summary>
    public const string LegendSample = "flare-gantt-legend__sample";

    /// <summary>The modifier class for a consumer kind key, such as <c>flare-gantt--kind-waiting</c>.</summary>
    public static string Kind(string? kind) => string.IsNullOrWhiteSpace(kind) ? "" : "flare-gantt--kind-" + Sanitize(kind);

    /// <summary>The modifier class for a link type, such as <c>flare-gantt__link--fs</c>.</summary>
    public static string LinkType(Components.Gantt.GanttLinkType type) => type switch
    {
        Components.Gantt.GanttLinkType.FinishToStart => "flare-gantt__link--fs",
        Components.Gantt.GanttLinkType.StartToStart => "flare-gantt__link--ss",
        Components.Gantt.GanttLinkType.FinishToFinish => "flare-gantt__link--ff",
        _ => "flare-gantt__link--sf"
    };

    private static string Sanitize(string kind)
    {
        Span<char> buffer = stackalloc char[kind.Length];
        for (var i = 0; i < kind.Length; i++)
            buffer[i] = char.IsLetterOrDigit(kind[i]) || kind[i] is '-' or '_' ? char.ToLowerInvariant(kind[i]) : '-';
        return new string(buffer);
    }
}
