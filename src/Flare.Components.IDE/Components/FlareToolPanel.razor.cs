using Flare.Components;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.IDE;

/// <summary>
/// A collapsible tool panel. Wraps content with a header bar containing a title, an optional toolbar
/// and a collapse button. Composed from base Flare components - no custom tokens. Standalone; a host
/// that needs several tools as tabs composes <see cref="FlareTabs"/> with one <see cref="FlareTab"/>
/// per tool and places this panel (or any other content) inside each tab.
/// </summary>
public partial class FlareToolPanel : FlareLocalizedComponentBase
{
    private Microsoft.Extensions.Localization.IStringLocalizer<IdeStrings> IdeText => Localizer<IdeStrings>();

    /// <summary>Panel title displayed in the header.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Content rendered inside the panel body.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Optional toolbar content in the header (e.g. filter, settings buttons).</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Whether to show the toolbar area.</summary>
    [Parameter] public bool ShowToolbar { get; set; }

    /// <summary>Position of the panel in the IDE chrome.</summary>
    [Parameter] public ToolPanelPosition Position { get; set; } = ToolPanelPosition.Left;

    /// <summary>Whether the panel is currently collapsed.</summary>
    [Parameter] public bool Collapsed { get; set; }

    /// <summary>Callback when the collapsed state changes.</summary>
    [Parameter] public EventCallback<bool> CollapsedChanged { get; set; }

    protected override string ComponentCssClass => Css.Classes.Ide.ToolPanel.Root;

    private string? _positionClass => Position switch
    {
        ToolPanelPosition.Right => Css.Classes.Ide.ToolPanel.Right,
        ToolPanelPosition.Bottom => Css.Classes.Ide.ToolPanel.Bottom,
        _ => Css.Classes.Ide.ToolPanel.Left
    };

    // Standalone collapse: the panel narrows to its header rail.
    private string? _collapsedClass => Collapsed ? Css.Classes.Ide.ToolPanel.Collapsed : null;

    private string? _rootStyle => Collapsed
        ? $"width:40px;min-width:40px;{Style}"
        : Style;

    private async Task ToggleCollapsed()
    {
        Collapsed = !Collapsed;
        await CollapsedChanged.InvokeAsync(Collapsed);
    }
}
