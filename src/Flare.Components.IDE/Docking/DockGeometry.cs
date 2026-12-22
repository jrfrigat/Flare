using System.Globalization;
using System.Text;
using Flare.Components;
using Flare.Css.Tokens;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.IDE;

internal sealed class DockGeometry
{
    internal const int Gutter = 12;
    internal const int GroupMin = 96;

    internal sealed record Entry(string Id, string Style, DockGroup? Group = null, DockSplit? Split = null,
        string? Item = null, double Size = 0, double Min = 0, double Max = 0, double Available = 0,
        string? BodyStyle = null, DockGroupTabs? Tabs = null, bool Collapsed = false, bool Overlay = false,
        RenderFragment? Caption = null, bool ShowTabs = true, bool Reverse = false);

    internal sealed record Rail(DockPanelSide Side, DockSidePanelMode Mode, string Style);

    private Func<DockGroup, DockGroupTabs>? _groupTabs;
    private Func<DockGroup, RenderFragment?>? _captionTemplate;
    private Func<DockGroup, bool>? _showTabStrip;
    private DockSidePanel? _startPanel;
    private DockSidePanel? _endPanel;
    private DockSidePanel? _bottomPanel;

    internal List<Entry> Entries { get; } = [];
    internal List<Rail> Rails { get; } = [];
    internal string Style { get; private set; } = "";

    internal static DockGeometry Build(DockNode root, Func<string, string> id, double width, double height,
        int gutter, int groupMin, Func<DockGroup, DockGroupTabs>? groupTabs = null,
        DockSidePanel? startPanel = null, DockSidePanel? endPanel = null, DockSidePanel? bottomPanel = null,
        Func<DockGroup, RenderFragment?>? captionTemplate = null, Func<DockGroup, bool>? showTabStrip = null)
    {
        var layout = new DockGeometry
        {
            _groupTabs = groupTabs,
            _startPanel = startPanel,
            _endPanel = endPanel,
            _bottomPanel = bottomPanel,
            _captionTemplate = captionTemplate,
            _showTabStrip = showTabStrip
        };
        var size = new Dictionary<string, (int Width, int Height)>(StringComparer.Ordinal);
        layout.Measure(root, size, gutter, groupMin);
        var min = size[root.Key];
        var css = new StringBuilder($"min-inline-size:{min.Width}px;min-block-size:{min.Height}px;");
        layout.Add(root, id, size, css, "0px", "0px", "100%", "100%",
            Math.Max(width, min.Width), Math.Max(height, min.Height), gutter);
        layout.Style = css.ToString();
        return layout;
    }

    private (int Width, int Height) Measure(DockNode node, Dictionary<string, (int Width, int Height)> sizes,
        int gutter, int groupMin)
    {
        var result = (Width: groupMin, Height: groupMin);
        if (node is DockSplit split)
        {
            var first = Measure(split.First, sizes, gutter, groupMin);
            var next = Measure(split.Second, sizes, gutter, groupMin);
            if (SideOf(split) is { } panel)
            {
                var other = panel.Side == DockPanelSide.Start ? next : first;
                result = (RailWidth(panel.Panel) + other.Width, other.Height);
            }
            else if (BottomOf(split) is { } bottom)
            {
                // The rail always reserves its height at the bottom edge; the overlay branch floats
                // over the first branch and must not add height to the split.
                result = (first.Width, first.Height + RailWidth(bottom));
            }
            else
            {
                result = split.Axis == DockAxis.Horizontal
                    ? (first.Width + gutter + next.Width, Math.Max(first.Height, next.Height))
                    : (Math.Max(first.Width, next.Width), first.Height + gutter + next.Height);
            }
        }
        sizes.Add(node.Key, result);
        return result;
    }

    private void Add(DockNode node, Func<string, string> id, Dictionary<string, (int Width, int Height)> sizes,
        StringBuilder css, string x, string y, string w, string h, double width, double height, int gutter)
    {
        var key = id(node.Key);
        x = Variable(css, key, "x", x);
        y = Variable(css, key, "y", y);
        w = Variable(css, key, "w", w);
        h = Variable(css, key, "h", h);
        if (node is DockGroup group)
        {
            AddGroup(group, key, x, y, w, h);
            return;
        }

        var split = (DockSplit)node;
        if (SideOf(split) is { } panel)
        {
            AddSide(split, panel.Side, panel.Panel, id, sizes, css, x, y, w, h, width, height, gutter);
            return;
        }

        if (BottomOf(split) is { } bottomPanel)
        {
            AddBottom(split, bottomPanel, id, sizes, css, x, y, w, h, width, height, gutter);
            return;
        }

        var horizontal = split.Axis == DockAxis.Horizontal;
        var start = sizes[split.First.Key];
        var end = sizes[split.Second.Key];
        var available = (horizontal ? width : height) - gutter;
        var min = (double)(horizontal ? start.Width : start.Height);
        var max = Math.Max(min, available - (horizontal ? end.Width : end.Height));
        var firstSize = Math.Clamp(available * split.Fraction, min, max);
        var axis = horizontal ? w : h;
        var farMin = horizontal ? end.Width : end.Height;
        var preferred = $"calc(({axis} - {gutter}px) * {CssNumber(split.Fraction)})";
        var first = $"var({Preview(key)}, clamp({CssNumber(min)}px, {preferred}, calc({axis} - {gutter + farMin}px)))";
        first = Variable(css, key, "first", first);
        var next = $"calc({axis} - {first} - {gutter}px)";
        if (horizontal)
        {
            Add(split.First, id, sizes, css, x, y, first, h, firstSize, height, gutter);
            Entries.Add(new(key, Position($"calc({x} + {first})", y, $"{gutter}px", h), Split: split,
                Size: firstSize, Min: min, Max: max, Available: available));
            Add(split.Second, id, sizes, css, $"calc({x} + {first} + {gutter}px)", y, next, h, available - firstSize, height, gutter);
        }
        else
        {
            Add(split.First, id, sizes, css, x, y, w, first, width, firstSize, gutter);
            Entries.Add(new(key, Position(x, $"calc({y} + {first})", w, $"{gutter}px"), Split: split,
                Size: firstSize, Min: min, Max: max, Available: available));
            Add(split.Second, id, sizes, css, x, $"calc({y} + {first} + {gutter}px)", w, next, width, available - firstSize, gutter);
        }
    }

    private void AddGroup(DockGroup group, string key, string x, string y, string w, string h)
    {
        var paneY = y;
        var paneHeight = h;
        if (_captionTemplate?.Invoke(group) is { } caption)
        {
            var captionId = $"{key}-caption";
            var captionHeight = $"var({HeaderVar(captionId)}, var(--flare-spacing-6, 24px))";
            Entries.Add(new(captionId, Position(x, y, w, "auto"), Group: group, Caption: caption));
            paneY = $"calc({y} + {captionHeight})";
            paneHeight = $"calc({h} - {captionHeight})";
        }

        var showTabs = _showTabStrip?.Invoke(group) ?? true;
        var tabs = _groupTabs?.Invoke(group) ?? new DockGroupTabs();
        var stripSize = tabs.Placement is TabsPlacement.Left or TabsPlacement.Right
            ? $"var({HeaderVar(key)}, var(--flare-spacing-32, 2rem))"
            : $"var({HeaderVar(key)}, var(--flare-spacing-16))";
        string stripStyle;
        string body;
        if (tabs.Placement is TabsPlacement.Left or TabsPlacement.Right)
        {
            // The strip is a vertical column on one side of the pane; the caption stays above both.
            var atStart = tabs.Placement == TabsPlacement.Left;
            var stripX = atStart ? x : $"calc({x} + {w} - {stripSize})";
            stripStyle = Position(stripX, paneY, stripSize, paneHeight);
            var bodyX = atStart && showTabs ? $"calc({x} + {stripSize})" : x;
            var bodyWidth = showTabs ? $"calc({w} - {stripSize})" : w;
            body = Position(bodyX, paneY, bodyWidth, paneHeight);
        }
        else
        {
            var below = tabs.Placement == TabsPlacement.Bottom;
            var stripY = below ? $"calc({y} + {h} - {stripSize})" : paneY;
            var bodyY = showTabs && !below ? $"calc({paneY} + {stripSize})" : paneY;
            var bodyHeight = showTabs ? $"calc({paneHeight} - {stripSize})" : paneHeight;
            stripStyle = Position(x, stripY, w, "auto");
            body = Position(x, bodyY, w, bodyHeight);
        }

        var rotation = tabs.Rotation switch
        {
            TabLabelRotation.Rotate90 => 90,
            TabLabelRotation.Rotate180 => 180,
            TabLabelRotation.Rotate270 => 270,
            _ => 0
        };
        if (rotation != 0)
        {
            stripStyle += $"{LocalVars.TabLabelRotation}:{rotation}deg;";
        }
        if (!string.IsNullOrWhiteSpace(tabs.IconSize))
        {
            // The tab wrapper carries the shared tab class, whose icon rule reads the tabs icon token;
            // scoping it on the group header sizes the icons of this strip only.
            stripStyle += $"{Css.Tokens.Tabs.IconSize}:{CssValue(tabs.IconSize)};";
        }

        Entries.Add(new(key, stripStyle, Group: group, BodyStyle: body,
            Tabs: tabs, ShowTabs: showTabs));
        foreach (var item in group.Items)
        {
            Entries.Add(new(key, body, Group: group, Item: item, ShowTabs: showTabs));
        }
    }

    private (DockPanelSide Side, DockSidePanel Panel)? SideOf(DockSplit split)
    {
        if (split.Axis != DockAxis.Horizontal)
        {
            return null;
        }

        if (_startPanel is { Mode: DockSidePanelMode.Collapsed or DockSidePanelMode.Overlay } start &&
            start.SplitKey == split.Key)
        {
            return (DockPanelSide.Start, start);
        }

        if (_endPanel is { Mode: DockSidePanelMode.Collapsed or DockSidePanelMode.Overlay } end &&
            end.SplitKey == split.Key)
        {
            return (DockPanelSide.End, end);
        }

        return null;
    }

    private DockSidePanel? BottomOf(DockSplit split)
    {
        if (split.Axis != DockAxis.Vertical)
        {
            return null;
        }

        return _bottomPanel is { Mode: DockSidePanelMode.Collapsed or DockSidePanelMode.Overlay } bottom &&
               bottom.SplitKey == split.Key
            ? bottom
            : null;
    }

    private static int RailWidth(DockSidePanel panel) => Math.Max(1, panel.RailSize);

    private void AddSide(DockSplit split, DockPanelSide side, DockSidePanel panel,
        Func<string, string> id, Dictionary<string, (int Width, int Height)> sizes, StringBuilder css,
        string x, string y, string w, string h, double width, double height, int gutter)
    {
        var atStart = side == DockPanelSide.Start;
        var rail = RailWidth(panel);
        var railX = atStart ? x : $"calc({x} + {w} - {rail}px)";
        Rails.Add(new Rail(side, panel.Mode, Position(railX, y, $"{rail}px", h)));

        var branch = atStart ? split.First : split.Second;
        var other = atStart ? split.Second : split.First;
        var otherX = atStart ? $"calc({x} + {rail}px)" : x;
        var otherW = $"calc({w} - {rail}px)";
        var otherWidth = Math.Max(1, width - rail);
        var minOverlay = Math.Min(sizes[branch.Key].Width, otherWidth);
        // The handle sits on the overlay edge, so the overlay stops one gutter short of the canvas.
        var maxOverlay = Math.Max(minOverlay, otherWidth - gutter);
        var preferred = (width - gutter) * (atStart ? split.Fraction : 1 - split.Fraction);
        var overlayWidth = Math.Clamp(preferred, minOverlay, maxOverlay);
        var overlayId = $"{id(split.Key)}-overlay";
        var overlayW = $"var({Preview(overlayId)}, {CssNumber(overlayWidth)}px)";
        var overlayX = atStart ? otherX : $"calc({railX} - {overlayW})";

        var firstEntry = Entries.Count;
        var firstNestedRail = Rails.Count;
        var collapsed = panel.Mode == DockSidePanelMode.Collapsed;
        Add(branch, id, sizes, css, overlayX, y, overlayW, h, overlayWidth, height, gutter);
        if (collapsed)
        {
            Rails.RemoveRange(firstNestedRail, Rails.Count - firstNestedRail);
        }

        for (var index = firstEntry; index < Entries.Count; index++)
        {
            var entry = Entries[index];
            Entries[index] = entry with { Collapsed = collapsed || entry.Collapsed, Overlay = !collapsed };
        }

        if (!collapsed)
        {
            var splitterX = atStart
                ? $"calc({overlayX} + {overlayW})"
                : $"calc({railX} - {overlayW} - {gutter}px)";
            Entries.Add(new(overlayId, Position(splitterX, y, $"{gutter}px", h), Split: split,
                Size: overlayWidth, Min: minOverlay, Max: maxOverlay,
                Available: width - gutter, Overlay: true, Reverse: !atStart));
        }

        Add(other, id, sizes, css, otherX, y, otherW, h, otherWidth, height, gutter);
    }

    private void AddBottom(DockSplit split, DockSidePanel panel,
        Func<string, string> id, Dictionary<string, (int Width, int Height)> sizes, StringBuilder css,
        string x, string y, string w, string h, double width, double height, int gutter)
    {
        var rail = RailWidth(panel);
        Rails.Add(new Rail(DockPanelSide.Bottom, panel.Mode,
            Position(x, $"calc({y} + {h} - {rail}px)", w, $"{rail}px")));

        var branch = split.Second;
        var other = split.First;
        var otherH = $"calc({h} - {rail}px)";
        var otherHeight = Math.Max(1, height - rail);
        var minOverlay = Math.Min(sizes[branch.Key].Height, otherHeight);
        var maxOverlay = Math.Max(minOverlay, otherHeight - gutter);
        var preferred = (height - gutter) * (1 - split.Fraction);
        var overlayHeight = Math.Clamp(preferred, minOverlay, maxOverlay);
        var overlayId = $"{id(split.Key)}-overlay";
        var overlayH = $"var({Preview(overlayId)}, {CssNumber(overlayHeight)}px)";
        var overlayY = $"calc({y} + {h} - {rail}px - {overlayH})";

        var firstEntry = Entries.Count;
        var firstNestedRail = Rails.Count;
        var collapsed = panel.Mode == DockSidePanelMode.Collapsed;
        Add(branch, id, sizes, css, x, overlayY, w, overlayH, width, overlayHeight, gutter);
        if (collapsed)
        {
            Rails.RemoveRange(firstNestedRail, Rails.Count - firstNestedRail);
        }

        for (var index = firstEntry; index < Entries.Count; index++)
        {
            var entry = Entries[index];
            Entries[index] = entry with { Collapsed = collapsed || entry.Collapsed, Overlay = !collapsed };
        }

        if (!collapsed)
        {
            Entries.Add(new(overlayId, Position(x, $"calc({overlayY} - {gutter}px)", w, $"{gutter}px"),
                Split: split, Size: overlayHeight, Min: minOverlay, Max: maxOverlay,
                Available: height - gutter, Overlay: true, Reverse: true));
        }

        Add(other, id, sizes, css, x, y, w, otherH, width, otherHeight, gutter);
    }

    internal static string CssNumber(double value) => value.ToString("0.########", CultureInfo.InvariantCulture);

    // A scoped value lands inside a style attribute, so a semicolon or brace must not end the
    // declaration or the rule.
    private static string CssValue(string value) =>
        value.Trim().Replace(";", string.Empty, StringComparison.Ordinal)
            .Replace("{", string.Empty, StringComparison.Ordinal)
            .Replace("}", string.Empty, StringComparison.Ordinal);

    internal static string HeaderVar(string id) => $"--flare-dock-{id}-header";

    internal static string Preview(string id) => $"--flare-dock-preview-{id}";

    private static string Variable(StringBuilder css, string id, string axis, string value)
    {
        var name = $"--flare-dock-{id}-{axis}";
        css.Append(name).Append(':').Append(value).Append(';');
        return $"var({name})";
    }

    private static string Position(string x, string y, string width, string height) =>
        $"inset-inline-start:{x};inset-block-start:{y};inline-size:{width};block-size:{height};";
}
