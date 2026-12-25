using System.Globalization;
using System.Resources;
using Microsoft.Extensions.Localization;

namespace Flare.Components.LikeC4;

/// <summary>Localized interface texts of the LikeC4 viewer, in the current UI culture.</summary>
/// <remarks>
/// The static properties resolve the ambient UI culture and serve as the resource marker for
/// application overrides through <see cref="IStringLocalizer{TResource}"/>. Mounted viewers read
/// the same keys through the localization context, so a culture change updates them live.
/// </remarks>
public sealed class LikeC4Strings
{
    private LikeC4Strings()
    {
    }

    private static readonly ResourceManager Resources =
        new("Flare.Components.LikeC4.LikeC4Strings", typeof(LikeC4Strings).Assembly);

    /// <summary>Gets the localized string for a resource key.</summary>
    /// <param name="key">The resource key.</param>
    /// <returns>The localized text, or the key when the resource is missing.</returns>
    public static string Get(string key) => Resources.GetString(key, CultureInfo.CurrentUICulture) ?? key;

    /// <summary>Gets the overview detail-band label.</summary>
    public static string Overview => Get("LikeC4_Overview");
    /// <summary>Gets the containers detail-band label.</summary>
    public static string Containers => Get("LikeC4_Containers");
    /// <summary>Gets the components detail-band label.</summary>
    public static string Components => Get("LikeC4_Components");
    /// <summary>Gets the details detail-band label.</summary>
    public static string Details => Get("LikeC4_Details");
    /// <summary>Gets the fit-to-view label.</summary>
    public static string Fit => Get("LikeC4_Fit");
    /// <summary>Gets the zoom-in label.</summary>
    public static string ZoomIn => Get("LikeC4_ZoomIn");
    /// <summary>Gets the zoom-out label.</summary>
    public static string ZoomOut => Get("LikeC4_ZoomOut");
    /// <summary>Gets the legend toggle label.</summary>
    public static string Legend => Get("LikeC4_Legend");
    /// <summary>Gets the views label.</summary>
    public static string Views => Get("LikeC4_Views");
    /// <summary>Gets the flows label.</summary>
    public static string Flows => Get("LikeC4_Flows");
    /// <summary>Gets the label for showing no flow.</summary>
    public static string NoFlow => Get("LikeC4_NoFlow");
    /// <summary>Gets the previous-flow label.</summary>
    public static string PreviousFlow => Get("LikeC4_PreviousFlow");
    /// <summary>Gets the next-flow label.</summary>
    public static string NextFlow => Get("LikeC4_NextFlow");
    /// <summary>Gets the flow steps label.</summary>
    public static string Steps => Get("LikeC4_Steps");
    /// <summary>Gets the outgoing relationships label.</summary>
    public static string Outgoing => Get("LikeC4_Outgoing");
    /// <summary>Gets the incoming relationships label.</summary>
    public static string Incoming => Get("LikeC4_Incoming");
    /// <summary>Gets the tags label.</summary>
    public static string Tags => Get("LikeC4_Tags");
    /// <summary>Gets the metadata label.</summary>
    public static string Metadata => Get("LikeC4_Metadata");
    /// <summary>Gets the technology label.</summary>
    public static string Technology => Get("LikeC4_Technology");
    /// <summary>Gets the columns/details label.</summary>
    public static string Columns => Get("LikeC4_Columns");
    /// <summary>Gets the empty-model text.</summary>
    public static string Empty => Get("LikeC4_Empty");
    /// <summary>Gets the parse-error label.</summary>
    public static string ParseError => Get("LikeC4_ParseError");
    /// <summary>Gets the default viewport accessible label.</summary>
    public static string AriaLabel => Get("LikeC4_AriaLabel");
    /// <summary>Gets the flows-in-the-model label for a linked flow entry.</summary>
    public static string FlowsUsing => Get("LikeC4_FlowsUsing");
    /// <summary>Gets the label of the focus-neighborhood action.</summary>
    public static string Focus => Get("LikeC4_Focus");
    /// <summary>Gets the focus strip title with the focused element title.</summary>
    /// <param name="title">The title of the focused element.</param>
    /// <returns>The formatted focus title.</returns>
    public static string FocusTitle(string title) =>
        string.Format(CultureInfo.CurrentCulture, Get("LikeC4_FocusTitle"), title);
    /// <summary>Gets the hint shown in the focus strip.</summary>
    public static string FocusHint => Get("LikeC4_FocusHint");
    /// <summary>Gets the exit-focus action label.</summary>
    public static string ShowAll => Get("LikeC4_ShowAll");
    /// <summary>Gets the back action label.</summary>
    public static string Back => Get("LikeC4_Back");

    internal static string FocusTitle(
        string title,
        IStringLocalizer<LikeC4Strings> text,
        CultureInfo culture) =>
        string.Format(culture, text["LikeC4_FocusTitle"].Value, title);
}
