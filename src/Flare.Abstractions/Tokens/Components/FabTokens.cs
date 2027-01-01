using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme tokens for <c>FlareFloatingActionButton</c>. A size step is expressed via
/// padding around the glyph (S/M/L), with per-size corner radius, icon size and label typography; an
/// extended FAB adds its own block/inline padding and icon-label gap, which the large step may ramp
/// further, and shadows for the resting, hover and pressed states.</summary>
public sealed record FabTokens
{
    /// <summary>Space around the glyph at the sm size. The FAB has no explicit height, so the padding is
    /// what sets the overall size.</summary>
    [CssVar(Fab.Padding.Sm)] public string PaddingSm { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Space around the glyph at the md size.</summary>
    [CssVar(Fab.Padding.Md)] public string PaddingMd { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space around the glyph at the lg size.</summary>
    [CssVar(Fab.Padding.Lg)] public string PaddingLg { get; init; } = Var(Css.Tokens.Spacing.S16);

    /// <summary>Corner radius at the sm size.</summary>
    [CssVar(Fab.Radius.Sm)] public string RadiusSm { get; init; } = Var(Css.Tokens.Shape.Medium);
    /// <summary>Corner radius at the md size.</summary>
    [CssVar(Fab.Radius.Md)] public string RadiusMd { get; init; } = Var(Css.Tokens.Shape.Large);
    /// <summary>Corner radius at the lg size.</summary>
    [CssVar(Fab.Radius.Lg)] public string RadiusLg { get; init; } = Var(Css.Tokens.Shape.ExtraLarge);

    /// <summary>Space between the icon and the label on an extended FAB.</summary>
    [CssVar(Fab.Gap)] public string Gap { get; init; } = Var(Css.Tokens.Spacing.S6);

    /// <summary>Space between the icon and the label on a small extended FAB. Defaults to
    /// <see cref="Gap"/>; a language whose small extended FAB tightens the gap moves this step.</summary>
    [CssVar(Fab.GapSm)] public string GapSm { get; init; } = Var(Css.Tokens.Fab.Gap);
    /// <summary>Space between the icon and the label on a large extended FAB. A language whose
    /// extended FAB ramps its gap with the container moves this step; by default it follows
    /// <see cref="Gap"/>.</summary>
    [CssVar(Fab.GapLg)] public string GapLg { get; init; } = Var(Css.Tokens.Fab.Gap);

    /// <summary>Space above and below an extended FAB's content. With the icon it sets the extended
    /// height, which is why a theme whose redline states a different height moves this step.</summary>
    [CssVar(Fab.ExtendedPaddingBlock)] public string ExtendedPaddingBlock { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space between an extended FAB's side edges and its icon/label.</summary>
    [CssVar(Fab.ExtendedPaddingInline)] public string ExtendedPaddingInline { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space before an extended FAB's content.</summary>
    [CssVar(Fab.ExtendedLeadingSpace)] public string ExtendedLeadingSpace { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space after an extended FAB's content.</summary>
    [CssVar(Fab.ExtendedTrailingSpace)] public string ExtendedTrailingSpace { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Space before a small extended FAB's content. Defaults to <see cref="ExtendedLeadingSpace"/>.</summary>
    [CssVar(Fab.ExtendedLeadingSpaceSm)] public string ExtendedLeadingSpaceSm { get; init; } = Var(Css.Tokens.Fab.ExtendedLeadingSpace);
    /// <summary>Space after a small extended FAB's content. Defaults to <see cref="ExtendedTrailingSpace"/>.</summary>
    [CssVar(Fab.ExtendedTrailingSpaceSm)] public string ExtendedTrailingSpaceSm { get; init; } = Var(Css.Tokens.Fab.ExtendedTrailingSpace);
    /// <summary>Space before a large extended FAB's content. Defaults to <see cref="ExtendedPaddingInlineLg"/>.</summary>
    [CssVar(Fab.ExtendedLeadingSpaceLg)] public string ExtendedLeadingSpaceLg { get; init; } = Var(Css.Tokens.Fab.ExtendedPaddingInlineLg);
    /// <summary>Space after a large extended FAB's content. Defaults to <see cref="ExtendedPaddingInlineLg"/>.</summary>
    [CssVar(Fab.ExtendedTrailingSpaceLg)] public string ExtendedTrailingSpaceLg { get; init; } = Var(Css.Tokens.Fab.ExtendedPaddingInlineLg);

    /// <summary>Space above and below a large extended FAB's content. Defaults to
    /// <see cref="ExtendedPaddingBlock"/>; a language whose large extended FAB has its own height
    /// overrides it.</summary>
    [CssVar(Fab.ExtendedPaddingBlockLg)] public string ExtendedPaddingBlockLg { get; init; } = Var(Css.Tokens.Fab.ExtendedPaddingBlock);
    /// <summary>Space between a large extended FAB's side edges and its icon/label. Defaults to
    /// <see cref="ExtendedPaddingInline"/>.</summary>
    [CssVar(Fab.ExtendedPaddingInlineLg)] public string ExtendedPaddingInlineLg { get; init; } = Var(Css.Tokens.Fab.ExtendedPaddingInline);

    /// <summary>Family of a FAB label at the small size.</summary>
    [CssVar(Fab.Label.Sm.Font)] public string LabelFontSm { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);
    /// <summary>Weight of a FAB label at the small size.</summary>
    [CssVar(Fab.Label.Sm.Weight)] public string LabelWeightSm { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);
    /// <summary>Size of a FAB label at the small size.</summary>
    [CssVar(Fab.Label.Sm.Size)] public string LabelSizeSm { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);
    /// <summary>Line height of a FAB label at the small size.</summary>
    [CssVar(Fab.Label.Sm.Height)] public string LabelHeightSm { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Height);
    /// <summary>Letter spacing of a FAB label at the small size.</summary>
    [CssVar(Fab.Label.Sm.Spacing)] public string LabelSpacingSm { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Family of a FAB label at the medium (baseline) size.</summary>
    [CssVar(Fab.Label.Md.Font)] public string LabelFontMd { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);
    /// <summary>Weight of a FAB label at the medium (baseline) size.</summary>
    [CssVar(Fab.Label.Md.Weight)] public string LabelWeightMd { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);
    /// <summary>Size of a FAB label at the medium (baseline) size.</summary>
    [CssVar(Fab.Label.Md.Size)] public string LabelSizeMd { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);
    /// <summary>Line height of a FAB label at the medium (baseline) size.</summary>
    [CssVar(Fab.Label.Md.Height)] public string LabelHeightMd { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Height);
    /// <summary>Letter spacing of a FAB label at the medium (baseline) size.</summary>
    [CssVar(Fab.Label.Md.Spacing)] public string LabelSpacingMd { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Family of a FAB label at the large size.</summary>
    [CssVar(Fab.Label.Lg.Font)] public string LabelFontLg { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);
    /// <summary>Weight of a FAB label at the large size.</summary>
    [CssVar(Fab.Label.Lg.Weight)] public string LabelWeightLg { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);
    /// <summary>Size of a FAB label at the large size.</summary>
    [CssVar(Fab.Label.Lg.Size)] public string LabelSizeLg { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);
    /// <summary>Line height of a FAB label at the large size.</summary>
    [CssVar(Fab.Label.Lg.Height)] public string LabelHeightLg { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Height);
    /// <summary>Letter spacing of a FAB label at the large size.</summary>
    [CssVar(Fab.Label.Lg.Spacing)] public string LabelSpacingLg { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Shadow that lifts the FAB above the content it floats over.</summary>
    [CssVar(Fab.Shadow)] public string Shadow { get; init; } = Var(Css.Tokens.Elevation.Level3);
    /// <summary>Shadow the FAB lifts to on hover. A theme with a flat FAB matches it to
    /// <see cref="Shadow"/>.</summary>
    [CssVar(Fab.HoverShadow)] public string HoverShadow { get; init; } = Var(Css.Tokens.Elevation.Level4);
    /// <summary>Shadow while the FAB is pressed. Defaults to the resting shadow, so a press settles
    /// back onto the surface instead of staying lifted; a redline that raises the FAB further under
    /// a press overrides it.</summary>
    [CssVar(Fab.PressedShadow)] public string PressedShadow { get; init; } = Var(Css.Tokens.Fab.Shadow);

    /// <summary>Distance an anchored FAB sits from the screen edge.</summary>
    [CssVar(Fab.AnchorOffset)] public string AnchorOffset { get; init; } = Var(Css.Tokens.Spacing.S12);

    /// <summary>Distance between the FAB trigger and the nearest action of its menu. A theme may widen or
    /// close the gap; leaving it unset keeps the spacing scale's step.</summary>
    [CssVar(Fab.MenuOffset)] public string MenuOffset { get; init; } = Var(Css.Tokens.Spacing.S6);

    /// <summary>Fill of a FAB with no Color set. A Color on the FAB still wins.</summary>
    [CssVar(Fab.Container)] public string Container { get; init; } = Var(Css.Tokens.Color.PrimaryContainer);
    /// <summary>Label and icon colour of a FAB with no Color set.</summary>
    [CssVar(Fab.Content)] public string Content { get; init; } = Var(Css.Tokens.Color.OnPrimaryContainer);
    /// <summary>Fill of a surface FAB (the small actions inside a FAB menu) with no Color set.</summary>
    [CssVar(Fab.SurfaceContainer)] public string SurfaceContainer { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHigh);
    /// <summary>Label and icon colour of a surface FAB with no Color set.</summary>
    [CssVar(Fab.SurfaceContent)] public string SurfaceContent { get; init; } = Var(Css.Tokens.Color.Primary);

    /// <summary>Glyph size of the icon on a small FAB.</summary>
    [CssVar(Fab.IconSize.Sm)] public required string IconSizeSm { get; init; }
    /// <summary>Glyph size of the icon on a baseline FAB.</summary>
    [CssVar(Fab.IconSize.Md)] public required string IconSizeMd { get; init; }
    /// <summary>Glyph size of the icon on a large FAB.</summary>
    [CssVar(Fab.IconSize.Lg)] public required string IconSizeLg { get; init; }
}
