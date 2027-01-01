using Flare.Abstractions.Tokens.Components;

namespace Flare.Abstractions.Tokens;

/// <summary>
/// The non-color half of a theme: typography, shape, motion, state, elevation GEOMETRY,
/// component tokens, focus ring and extended overrides. Mode-independent -- the same
/// <see cref="DesignTokens"/> serves both light and dark; only the <see cref="ColorScheme"/>
/// changes between modes. Elevation shadow COLOR lives in <see cref="ColorScheme"/>
/// (ShadowUmbra/ShadowPenumbra); here Elevation holds only the geometry referencing them.
/// Every field is overridable via <c>with</c> from a published reference instance.
/// </summary>
public sealed record DesignTokens
{
    /// <summary>CSS value for the focus ring outline.</summary>
    [Flare.Css.CssVar(Flare.Css.Tokens.Vars.FocusRing)] public required string FocusRing { get; init; }

    /// <summary>Typography token.</summary>
    public required TypographyTokens Typography { get; init; }
    /// <summary>Shape token.</summary>
    public required ShapeTokens Shape { get; init; }
    /// <summary>Elevation token.</summary>
    public required ElevationTokens Elevation { get; init; }
    /// <summary>Motion token.</summary>
    public required MotionTokens Motion { get; init; }
    /// <summary>State token.</summary>
    public required StateTokens State { get; init; }

    /// <summary>Spacing scale (padding/margin/gap). A theme may tighten or loosen the whole scale
    /// via <c>with</c> to make the UI denser or roomier.</summary>
    public required SpacingTokens Spacing { get; init; }

    /// <summary>Border scale (rule width, style and the divider/outline shorthands). A theme may lighten,
    /// thicken or remove every rule in the library from here.</summary>
    public required BorderTokens Border { get; init; }

    /// <summary>Scrollbar scale (width, thumb, track). Applied to the document by the reset, and
    /// <c>scrollbar-color</c> inherits, so it reaches every scroll container from one place.</summary>
    public required ScrollbarTokens Scrollbar { get; init; }

    /// <summary>Badge token.</summary>
    public required BadgeTokens Badge { get; init; }
    /// <summary>Alert token.</summary>
    public required AlertTokens Alert { get; init; }
    /// <summary>Empty state token.</summary>
    public required EmptyStateTokens EmptyState { get; init; }
    /// <summary>Button token.</summary>
    public required ButtonTokens Button { get; init; }
    /// <summary>Button group token.</summary>
    public required ButtonGroupTokens ButtonGroup { get; init; }
    /// <summary>Split button token.</summary>
    public required SplitButtonTokens SplitButton { get; init; }
    /// <summary>Menu button token.</summary>
    public required MenuButtonTokens MenuButton { get; init; }
    /// <summary>Toggle button token.</summary>
    public required ToggleButtonTokens ToggleButton { get; init; }
    /// <summary>Fab token.</summary>
    public required FabTokens Fab { get; init; }
    /// <summary>FAB menu token.</summary>
    public required FabMenuTokens FabMenu { get; init; }
    /// <summary>Menu token.</summary>
    public required MenuTokens Menu { get; init; }
    /// <summary>List token.</summary>
    public required ListTokens List { get; init; }
    /// <summary>Accordion token.</summary>
    public required AccordionTokens Accordion { get; init; }
    /// <summary>Collapse token.</summary>
    public required CollapseTokens Collapse { get; init; }
    /// <summary>Checkbox token.</summary>
    public required CheckboxTokens Checkbox { get; init; }
    /// <summary>Radio token.</summary>
    public required RadioTokens Radio { get; init; }
    /// <summary>Chip token.</summary>
    public required ChipTokens Chip { get; init; }
    /// <summary>Tabs token.</summary>
    public required TabsTokens Tabs { get; init; }

    /// <summary>Slider geometry/colors. A theme supplies the shape (e.g. a bar handle or a thin rail with a circular thumb).</summary>
    public required SliderTokens Slider { get; init; }

    /// <summary>Splitter gutter/grip geometry and colors.</summary>
    public required SplitterTokens Splitter { get; init; }

    /// <summary>Input/Select/TextArea form field tokens.</summary>
    public required InputTokens Input { get; init; }

    /// <summary>Dialog modal tokens.</summary>
    public required DialogTokens Dialog { get; init; }

    /// <summary>Drag-and-drop tokens, shared by every surface that reorders.</summary>
    public required DragTokens Drag { get; init; }

    /// <summary>Drawer navigation tokens.</summary>
    public required DrawerTokens Drawer { get; init; }

    /// <summary>Snackbar notification tokens.</summary>
    public required SnackbarTokens Snackbar { get; init; }

    /// <summary>Tooltip tokens.</summary>
    public required TooltipTokens Tooltip { get; init; }

    /// <summary>Measurements shared by every surface that has to fit the screen.</summary>
    public required OverlayTokens Overlay { get; init; }

    /// <summary>Popover tokens.</summary>
    public required PopoverTokens Popover { get; init; }

    /// <summary>DataGrid tokens.</summary>
    public required DataGridTokens DataGrid { get; init; }

    /// <summary>Chart tokens: the categorical series palette, the sequential ramp, and the plot chrome.</summary>
    public required ChartTokens Chart { get; init; }

    /// <summary>Gauge tokens: the track, fill, needle, ticks and readout of <c>FlareGauge</c>.</summary>
    public required GaugeTokens Gauge { get; init; }

    /// <summary>Card tokens.</summary>
    public required CardTokens Card { get; init; }

    /// <summary>Divider tokens: the indents of the inset variants.</summary>
    public required DividerTokens Divider { get; init; }

    /// <summary>Carousel tokens.</summary>
    public required CarouselTokens Carousel { get; init; }

    /// <summary>Avatar tokens.</summary>
    public required AvatarTokens Avatar { get; init; }

    /// <summary>Progress tokens.</summary>
    public required ProgressTokens Progress { get; init; }

    /// <summary>Rating (star) tokens.</summary>
    public required RatingTokens Rating { get; init; }

    /// <summary>Pagination tokens.</summary>
    public required PaginationTokens Pagination { get; init; }

    /// <summary>Timeline tokens.</summary>
    public required TimelineTokens Timeline { get; init; }

    /// <summary>Stepper tokens.</summary>
    public required StepperTokens Stepper { get; init; }

    /// <summary>Tree (TreeView) tokens.</summary>
    public required TreeTokens Tree { get; init; }

    /// <summary>Calendar tokens.</summary>
    public required CalendarTokens Calendar { get; init; }

    /// <summary>Switch tokens.</summary>
    public required SwitchTokens Switch { get; init; }

    /// <summary>Navigation (nav item + active indicator) tokens.</summary>
    public required NavTokens Nav { get; init; }

    /// <summary>Mobile bottom-navigation bar tokens.</summary>
    public required BottomNavTokens BottomNav { get; init; }

    /// <summary>Stacking ladder: where each kind of detached surface paints relative to the others.</summary>
    public required LayerTokens Layer { get; init; }

    /// <summary>FlareTableOfContents / FlareOnThisPage tokens.</summary>
    public required TableOfContentsTokens TableOfContents { get; init; }

    /// <summary>FlareColorPicker checkerboard + native range-thumb tokens.</summary>
    public required ColorPickerTokens ColorPicker { get; init; }

    /// <summary>appbar geometry tokens.</summary>
    public required AppBarTokens AppBar { get; init; }

    /// <summary>breadcrumb geometry tokens.</summary>
    public required BreadcrumbTokens Breadcrumb { get; init; }

    /// <summary>datetimepicker geometry tokens.</summary>
    public required DateTimePickerTokens DateTimePicker { get; init; }

    /// <summary>File upload drop-zone geometry tokens.</summary>
    public required FileUploadTokens FileUpload { get; init; }

    /// <summary>form geometry tokens.</summary>
    public required FormTokens Form { get; init; }

    /// <summary>layout geometry tokens.</summary>
    public required LayoutTokens Layout { get; init; }

    /// <summary>link geometry tokens.</summary>
    public required LinkTokens Link { get; init; }

    /// <summary>otp geometry tokens.</summary>
    public required OtpTokens Otp { get; init; }

    /// <summary>picker geometry tokens.</summary>
    public required PickerTokens Picker { get; init; }

    /// <summary>scrim geometry tokens.</summary>
    public required ScrimTokens Scrim { get; init; }

    /// <summary>pointer-ergonomics tokens (the minimum target a coarse pointer gets).</summary>
    public required TouchTokens Touch { get; init; }

    /// <summary>scroll geometry tokens.</summary>
    public required ScrollTopTokens ScrollTop { get; init; }

    /// <summary>page header spacing, surface and eyebrow tokens.</summary>
    public required PageHeaderTokens PageHeader { get; init; }

    /// <summary>skeleton geometry tokens.</summary>
    public required SkeletonTokens Skeleton { get; init; }

    /// <summary>icon motion tokens (the glyph-swap transition).</summary>
    public required IconTokens Icon { get; init; }

    /// <summary>Code block tokens. Optional: its suggestion cap defaults to the select dropdown's cap,
    /// so a theme that does not distinguish code suggestions inherits the field family's height.</summary>
    public CodeBlockTokens CodeBlock { get; init; } = new();

    /// <summary>alternating-row stripe, shared by table, data grid and description list.</summary>
    public required StripeTokens Stripe { get; init; }

    /// <summary>table geometry tokens.</summary>
    public required TableTokens Table { get; init; }

    /// <summary>timepicker geometry tokens.</summary>
    public required TimePickerTokens TimePicker { get; init; }

    /// <summary>Theme-specific extras not in the core schema (e.g. extra focus-ring vars a theme needs).</summary>
    public IReadOnlyDictionary<string, string> Extended { get; init; }
        = new Dictionary<string, string>();
}
