using Flare.Css;
using static Flare.Css.Tokens.Vars;
using Names = Flare.Css.Tokens.Ide.Vars;

namespace Flare.Components.IDE;

/// <summary>Optional property-sheet overrides. Defaults follow the base theme; map with <c>CssVarMap.FlattenTokens</c>.</summary>
public sealed record PropGridTokens
{
    /// <summary>Background of the property sheet root. Defaults to <c>transparent</c>.</summary>
    [CssVar(PropGridTokenNames.RootBg)] public string RootBg { get; init; } = "transparent";
    /// <summary>Text color of the property sheet root. Defaults to <c>inherit</c>.</summary>
    [CssVar(PropGridTokenNames.RootColor)] public string RootColor { get; init; } = "inherit";
    /// <summary>Border of the property sheet root, as a <c>border</c> shorthand. Defaults to <c>none</c>.</summary>
    [CssVar(PropGridTokenNames.RootBorder)] public string RootBorder { get; init; } = "none";
    /// <summary>Corner radius of the property sheet root. Defaults to <c>0</c>.</summary>
    [CssVar(PropGridTokenNames.RootRadius)] public string RootRadius { get; init; } = "0";
    /// <summary>Overflow of the property sheet root; a themed frame sets <c>hidden</c> to clip rows to its
    /// radius. Defaults to <c>visible</c>.</summary>
    [CssVar(PropGridTokenNames.RootOverflow)] public string RootOverflow { get; init; } = "visible";

    /// <summary>Font family of the rows at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowFont)]
    public string RowFont { get; init; } = $"var({Names.TypescaleBodyMediumFont}, {Var(Css.Tokens.Typography.BodyMedium.Font)})";
    /// <summary>Font size of the rows at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowSize)]
    public string RowSize { get; init; } = $"var({Names.TypescaleBodyMediumSize}, {Var(Css.Tokens.Typography.BodyMedium.Size)})";
    /// <summary>Font weight of the rows at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowWeight)]
    public string RowWeight { get; init; } = $"var({Names.TypescaleBodyMediumWeight}, {Var(Css.Tokens.Typography.BodyMedium.Weight)})";
    /// <summary>Line box of the rows at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowLineHeight)]
    public string RowLineHeight { get; init; } = $"var({Names.TypescaleBodyMediumHeight}, {Var(Css.Tokens.Typography.BodyMedium.Height)})";
    /// <summary>Letter spacing of the rows at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowSpacing)]
    public string RowSpacing { get; init; } = $"var({Names.TypescaleBodyMediumSpacing}, {Var(Css.Tokens.Typography.BodyMedium.Spacing)})";

    /// <summary>Font family of the rows at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowXsFont)] public string RowXsFont { get; init; } = Var(Css.Tokens.Typography.BodySmall.Font);
    /// <summary>Font weight of the rows at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowXsWeight)] public string RowXsWeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Weight);
    /// <summary>Font size of the rows at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowXsSize)] public string RowXsSize { get; init; } = Var(Css.Tokens.Typography.BodySmall.Size);
    /// <summary>Line box of the rows at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowXsHeight)] public string RowXsHeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Height);
    /// <summary>Letter spacing of the rows at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowXsSpacing)] public string RowXsSpacing { get; init; } = Var(Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Font family of the rows at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowSmFont)] public string RowSmFont { get; init; } = Var(Css.Tokens.Typography.BodySmall.Font);
    /// <summary>Font weight of the rows at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowSmWeight)] public string RowSmWeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Weight);
    /// <summary>Font size of the rows at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowSmSize)] public string RowSmSize { get; init; } = Var(Css.Tokens.Typography.BodySmall.Size);
    /// <summary>Line box of the rows at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowSmHeight)] public string RowSmHeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Height);
    /// <summary>Letter spacing of the rows at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowSmSpacing)] public string RowSmSpacing { get; init; } = Var(Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Font family of the rows at the lg step.</summary>
    [CssVar(PropGridTokenNames.RowLgFont)] public string RowLgFont { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Font);
    /// <summary>Font weight of the rows at the lg step.</summary>
    [CssVar(PropGridTokenNames.RowLgWeight)] public string RowLgWeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Weight);
    /// <summary>Font size of the rows at the lg step.</summary>
    [CssVar(PropGridTokenNames.RowLgSize)] public string RowLgSize { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Size);
    /// <summary>Line box of the rows at the lg step.</summary>
    [CssVar(PropGridTokenNames.RowLgHeight)] public string RowLgHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);
    /// <summary>Letter spacing of the rows at the lg step.</summary>
    [CssVar(PropGridTokenNames.RowLgSpacing)] public string RowLgSpacing { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Spacing);

    /// <summary>Font family of the rows at the xl step.</summary>
    [CssVar(PropGridTokenNames.RowXlFont)] public string RowXlFont { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Font);
    /// <summary>Font weight of the rows at the xl step.</summary>
    [CssVar(PropGridTokenNames.RowXlWeight)] public string RowXlWeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Weight);
    /// <summary>Font size of the rows at the xl step.</summary>
    [CssVar(PropGridTokenNames.RowXlSize)] public string RowXlSize { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Size);
    /// <summary>Line box of the rows at the xl step.</summary>
    [CssVar(PropGridTokenNames.RowXlHeight)] public string RowXlHeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Height);
    /// <summary>Letter spacing of the rows at the xl step.</summary>
    [CssVar(PropGridTokenNames.RowXlSpacing)] public string RowXlSpacing { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Spacing);

    /// <summary>Background of the title header. Defaults to the IDE surface variant with the base surface variant as fallback.</summary>
    [CssVar(PropGridTokenNames.TitleBg)]
    public string TitleBg { get; init; } = $"var({Names.SurfaceVariant}, {Var(Css.Tokens.Color.SurfaceVariant)})";
    /// <summary>Text color of the title header. Defaults to <c>inherit</c>.</summary>
    [CssVar(PropGridTokenNames.TitleColor)] public string TitleColor { get; init; } = "inherit";
    /// <summary>Font family of the title header. Null follows the active row typography.</summary>
    [CssVar(PropGridTokenNames.TitleFont)] public string? TitleFont { get; init; }
    /// <summary>Font size of the title header. Null follows the active row typography.</summary>
    [CssVar(PropGridTokenNames.TitleSize)] public string? TitleSize { get; init; }
    /// <summary>Font weight of the title header. Defaults to the IDE label-small weight with the base role as fallback.</summary>
    [CssVar(PropGridTokenNames.TitleWeight)]
    public string TitleWeight { get; init; } = $"var({Names.TypescaleLabelSmallWeight}, {Var(Css.Tokens.Typography.LabelSmall.Weight)})";
    /// <summary>Line box of the title header. Null follows the active row typography.</summary>
    [CssVar(PropGridTokenNames.TitleLineHeight)] public string? TitleLineHeight { get; init; }
    /// <summary>Letter spacing of the title header. Null follows the active row typography.</summary>
    [CssVar(PropGridTokenNames.TitleSpacing)] public string? TitleSpacing { get; init; }
    /// <summary>Block padding of the title header.</summary>
    [CssVar(PropGridTokenNames.TitlePaddingBlock)]
    public string TitlePaddingBlock { get; init; } = $"var({Names.Spacing2}, {Var(Css.Tokens.Spacing.S2)})";
    /// <summary>Inline padding of the title header.</summary>
    [CssVar(PropGridTokenNames.TitlePaddingInline)]
    public string TitlePaddingInline { get; init; } = $"var({Names.Spacing4}, {Var(Css.Tokens.Spacing.S4)})";
    /// <summary>Color of the line under the title header.</summary>
    [CssVar(PropGridTokenNames.TitleBorderColor)]
    public string TitleBorderColor { get; init; } = $"var({Names.OutlineVariant}, {Var(Css.Tokens.Color.OutlineVariant)})";
    /// <summary>Thickness of the line under the title header.</summary>
    [CssVar(PropGridTokenNames.TitleBorderWidth)]
    public string TitleBorderWidth { get; init; } = $"var({Names.BorderWidth}, {Var(Css.Tokens.Border.Width)})";
    /// <summary>Style of the line under the title header.</summary>
    [CssVar(PropGridTokenNames.TitleBorderStyle)]
    public string TitleBorderStyle { get; init; } = $"var({Names.BorderStyle}, {Var(Css.Tokens.Border.Style)})";

    /// <summary>Text color of the property name cell.</summary>
    [CssVar(PropGridTokenNames.NameColor)]
    public string NameColor { get; init; } = $"var({Names.OnSurfaceVariant}, {Var(Css.Tokens.Color.OnSurfaceVariant)})";
    /// <summary>Text color of the value cell. Defaults to <c>inherit</c>.</summary>
    [CssVar(PropGridTokenNames.ValueColor)] public string ValueColor { get; init; } = "inherit";
    /// <summary>Color of the line between rows.</summary>
    [CssVar(PropGridTokenNames.RowBorderColor)]
    public string RowBorderColor { get; init; } = $"var({Names.OutlineVariant}, {Var(Css.Tokens.Color.OutlineVariant)})";
    /// <summary>Thickness of the line between rows.</summary>
    [CssVar(PropGridTokenNames.RowBorderWidth)]
    public string RowBorderWidth { get; init; } = $"var({Names.BorderWidth}, {Var(Css.Tokens.Border.Width)})";
    /// <summary>Style of the line between rows.</summary>
    [CssVar(PropGridTokenNames.RowBorderStyle)]
    public string RowBorderStyle { get; init; } = $"var({Names.BorderStyle}, {Var(Css.Tokens.Border.Style)})";
    /// <summary>Background of a row. Defaults to <c>transparent</c>.</summary>
    [CssVar(PropGridTokenNames.RowBg)] public string RowBg { get; init; } = "transparent";
    /// <summary>Background of a row under the pointer. Defaults to <c>transparent</c>.</summary>
    [CssVar(PropGridTokenNames.RowBgHover)] public string RowBgHover { get; init; } = "transparent";
    /// <summary>Minimum height of a row. Null keeps the IDE layout variable <c>--flare-ide-propgrid-row-min-height</c>
    /// with its 26px fallback.</summary>
    [CssVar(Flare.Css.Tokens.Ide.Layout.PropGridRowMinHeight)] public string? RowMinHeight { get; init; }
    /// <summary>Grid track size of the name column. Null keeps the 40% default.</summary>
    [CssVar(PropGridTokenNames.NameColumnWidth)] public string? NameColumnWidth { get; init; }
    /// <summary>Block padding of the cells at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingBlock)]
    public string RowPaddingBlock { get; init; } = $"var({Names.Spacing1}, {Var(Css.Tokens.Spacing.S1)})";
    /// <summary>Inline padding of the cells at the default (md) step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingInline)]
    public string RowPaddingInline { get; init; } = $"var({Names.Spacing4}, {Var(Css.Tokens.Spacing.S4)})";
    /// <summary>Block padding of the cells at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingBlockXs)] public string RowPaddingBlockXs { get; init; } = Var(Css.Tokens.Spacing.S0);
    /// <summary>Block padding of the cells at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingBlockSm)] public string RowPaddingBlockSm { get; init; } = Var(Css.Tokens.Spacing.S0);
    /// <summary>Block padding of the cells at the lg step; the step must be larger than the default.</summary>
    [CssVar(PropGridTokenNames.RowPaddingBlockLg)] public string RowPaddingBlockLg { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Block padding of the cells at the xl step; the step must be larger than lg.</summary>
    [CssVar(PropGridTokenNames.RowPaddingBlockXl)] public string RowPaddingBlockXl { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Inline padding of the cells at the xs step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingInlineXs)] public string RowPaddingInlineXs { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Inline padding of the cells at the sm step.</summary>
    [CssVar(PropGridTokenNames.RowPaddingInlineSm)] public string RowPaddingInlineSm { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Inline padding of the cells at the lg step; the step must be larger than the default.</summary>
    [CssVar(PropGridTokenNames.RowPaddingInlineLg)] public string RowPaddingInlineLg { get; init; } = Var(Css.Tokens.Spacing.S5);
    /// <summary>Inline padding of the cells at the xl step; the step must be larger than lg.</summary>
    [CssVar(PropGridTokenNames.RowPaddingInlineXl)] public string RowPaddingInlineXl { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Block padding of the name cell. Null follows the active row padding.</summary>
    [CssVar(PropGridTokenNames.NamePaddingBlock)] public string? NamePaddingBlock { get; init; }
    /// <summary>Inline padding of the name cell. Null follows the active row padding.</summary>
    [CssVar(PropGridTokenNames.NamePaddingInline)] public string? NamePaddingInline { get; init; }
    /// <summary>Block padding of the value cell. Null follows the active row padding.</summary>
    [CssVar(PropGridTokenNames.ValuePaddingBlock)] public string? ValuePaddingBlock { get; init; }
    /// <summary>Inline-start padding of the value cell. Null follows the active row padding.</summary>
    [CssVar(PropGridTokenNames.ValuePaddingInlineStart)] public string? ValuePaddingInlineStart { get; init; }
    /// <summary>Inline-end padding of the value cell. Null follows the active row padding.</summary>
    [CssVar(PropGridTokenNames.ValuePaddingInlineEnd)] public string? ValuePaddingInlineEnd { get; init; }
}

// The package's token names, in the shape Flare.CssAudit reads: a constants class under Css/Tokens.
internal static class PropGridTokenNames
{
    internal const string RootBg = "--flare-propgrid-root-bg";
    internal const string RootColor = "--flare-propgrid-root-color";
    internal const string RootBorder = "--flare-propgrid-root-border";
    internal const string RootRadius = "--flare-propgrid-root-radius";
    internal const string RootOverflow = "--flare-propgrid-root-overflow";
    internal const string RowFont = "--flare-propgrid-row-font";
    internal const string RowSize = "--flare-propgrid-row-size";
    internal const string RowWeight = "--flare-propgrid-row-weight";
    internal const string RowLineHeight = "--flare-propgrid-row-line-height";
    internal const string RowSpacing = "--flare-propgrid-row-spacing";
    internal const string RowXsFont = "--flare-propgrid-row-xs-font";
    internal const string RowXsWeight = "--flare-propgrid-row-xs-weight";
    internal const string RowXsSize = "--flare-propgrid-row-xs-size";
    internal const string RowXsHeight = "--flare-propgrid-row-xs-height";
    internal const string RowXsSpacing = "--flare-propgrid-row-xs-spacing";
    internal const string RowSmFont = "--flare-propgrid-row-sm-font";
    internal const string RowSmWeight = "--flare-propgrid-row-sm-weight";
    internal const string RowSmSize = "--flare-propgrid-row-sm-size";
    internal const string RowSmHeight = "--flare-propgrid-row-sm-height";
    internal const string RowSmSpacing = "--flare-propgrid-row-sm-spacing";
    internal const string RowLgFont = "--flare-propgrid-row-lg-font";
    internal const string RowLgWeight = "--flare-propgrid-row-lg-weight";
    internal const string RowLgSize = "--flare-propgrid-row-lg-size";
    internal const string RowLgHeight = "--flare-propgrid-row-lg-height";
    internal const string RowLgSpacing = "--flare-propgrid-row-lg-spacing";
    internal const string RowXlFont = "--flare-propgrid-row-xl-font";
    internal const string RowXlWeight = "--flare-propgrid-row-xl-weight";
    internal const string RowXlSize = "--flare-propgrid-row-xl-size";
    internal const string RowXlHeight = "--flare-propgrid-row-xl-height";
    internal const string RowXlSpacing = "--flare-propgrid-row-xl-spacing";
    internal const string TitleBg = "--flare-propgrid-title-bg";
    internal const string TitleColor = "--flare-propgrid-title-color";
    internal const string TitleFont = "--flare-propgrid-title-font";
    internal const string TitleSize = "--flare-propgrid-title-size";
    internal const string TitleWeight = "--flare-propgrid-title-weight";
    internal const string TitleLineHeight = "--flare-propgrid-title-line-height";
    internal const string TitleSpacing = "--flare-propgrid-title-spacing";
    internal const string TitlePaddingBlock = "--flare-propgrid-title-padding-block";
    internal const string TitlePaddingInline = "--flare-propgrid-title-padding-inline";
    internal const string TitleBorderColor = "--flare-propgrid-title-border-color";
    internal const string TitleBorderWidth = "--flare-propgrid-title-border-width";
    internal const string TitleBorderStyle = "--flare-propgrid-title-border-style";
    internal const string NameColor = "--flare-propgrid-name-color";
    internal const string ValueColor = "--flare-propgrid-value-color";
    internal const string RowBorderColor = "--flare-propgrid-row-border-color";
    internal const string RowBorderWidth = "--flare-propgrid-row-border-width";
    internal const string RowBorderStyle = "--flare-propgrid-row-border-style";
    internal const string RowBg = "--flare-propgrid-row-bg";
    internal const string RowBgHover = "--flare-propgrid-row-bg-hover";
    internal const string NameColumnWidth = "--flare-propgrid-name-column-width";
    internal const string RowPaddingBlock = "--flare-propgrid-row-padding-block";
    internal const string RowPaddingInline = "--flare-propgrid-row-padding-inline";
    internal const string RowPaddingBlockXs = "--flare-propgrid-row-padding-block-xs";
    internal const string RowPaddingBlockSm = "--flare-propgrid-row-padding-block-sm";
    internal const string RowPaddingBlockLg = "--flare-propgrid-row-padding-block-lg";
    internal const string RowPaddingBlockXl = "--flare-propgrid-row-padding-block-xl";
    internal const string RowPaddingInlineXs = "--flare-propgrid-row-padding-inline-xs";
    internal const string RowPaddingInlineSm = "--flare-propgrid-row-padding-inline-sm";
    internal const string RowPaddingInlineLg = "--flare-propgrid-row-padding-inline-lg";
    internal const string RowPaddingInlineXl = "--flare-propgrid-row-padding-inline-xl";
    internal const string NamePaddingBlock = "--flare-propgrid-name-padding-block";
    internal const string NamePaddingInline = "--flare-propgrid-name-padding-inline";
    internal const string ValuePaddingBlock = "--flare-propgrid-value-padding-block";
    internal const string ValuePaddingInlineStart = "--flare-propgrid-value-padding-inline-start";
    internal const string ValuePaddingInlineEnd = "--flare-propgrid-value-padding-inline-end";
}
