using Flare.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;

namespace Flare.Components;

/// <summary>
/// Base class for the Flare field family (text field, numeric, mask, textarea, password, select,
/// multi-select, combobox, tag field, and the date/time pickers).
/// Centralizes the shared field plumbing so it is not re-implemented per component: the EditContext
/// validation wiring (subscription, bound-field identifier, validation-message lookup and change
/// notification) and the shared field parameters (label, placeholder, helper/error text, disabled,
/// read-only, required, and the visual Variant/Size/Typo). Every member forwards Variant/Size/Typo
/// to the shared <see cref="FlareFieldChrome"/> frame, so they live here once rather than being
/// re-declared per component.
/// </summary>
public abstract class FlareFieldBase : FlareLocalizedComponentBase, IFlareField, IFlareSized
{
    /// <summary>Label text shown for the field. Ignored when <see cref="LabelContent"/> is set.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>
    /// Markup rendered as the field label instead of <see cref="Label"/> - a unit, a help affordance, a
    /// link in a consent line. Named rather than <c>ChildContent</c> because a field's content is its
    /// control, not its label.
    /// </summary>
    [Parameter] public RenderFragment? LabelContent { get; set; }

    /// <summary>Placeholder text shown when the field is empty. Not every field renders it (e.g. toggles).</summary>
    [Parameter] public string? Placeholder { get; set; }

    /// <summary>Helper text shown below the field.</summary>
    [Parameter] public string? HelperText { get; set; }

    /// <summary>Error text; when set it overrides <see cref="HelperText"/> and marks the field invalid.</summary>
    [Parameter] public string? ErrorText { get; set; }

    /// <summary>Disables the field (no input, dimmed).</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Makes the field read-only (value shown but not editable). Not every field renders it.</summary>
    [Parameter] public bool ReadOnly { get; set; }

    /// <summary>Marks the field as required (visual indicator + native <c>required</c> where applicable).</summary>
    [Parameter] public bool Required { get; set; }

    /// <summary>Visual variant (Filled/Outlined/Bare) of the field, independent of the active theme.
    /// <see cref="InputVariant.Default"/> (the default) keeps the theme's own field style.</summary>
    [Parameter] public InputVariant Variant { get; set; } = InputVariant.Default;

    /// <summary>Control size (Xs..Xl). <see cref="FlareSize.Md"/> (the default) is the standard field height.
    /// When the caller does not supply it, the nearest <see cref="FlareSizeScope"/> supplies the step.</summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Md;

    /// <summary>The size every derived field forwards to its control and frame: the explicit
    /// <see cref="Size"/>, the nearest size scope, or the field default, in that order.</summary>
    protected FlareSize EffectiveSize => ResolveSize(Size, SizeContext);

    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    /// <summary>Optional typography scale for the field's text. Overrides the size-derived font;
    /// null (the default) keeps the size default.</summary>
    [Parameter] public TypographyScale? Typo { get; set; }

    /// <summary>
    /// Attributes splatted onto the field's inner control - the <c>&lt;input&gt;</c>, <c>&lt;textarea&gt;</c>
    /// or combobox element the user interacts with - rather than onto the wrapper. This is where
    /// <c>data-testid</c>, <c>name</c>, <c>form</c>, <c>autofocus</c>, <c>tabindex</c> and extra
    /// <c>aria-*</c> belong: an unmatched attribute written directly on the component lands on the field's
    /// root element, following the same rule as every other Flare component, and a test that targets it
    /// would be pointing at the wrapper.
    /// A field built from several equal inputs - the OTP field and the duration picker - has no single
    /// control and ignores this.
    /// </summary>
    [Parameter] public IReadOnlyDictionary<string, object>? InputAttributes { get; set; }

    /// <summary>The cascaded edit context used for validation when the field is bound with a <c>For</c> accessor.</summary>
    [CascadingParameter] protected EditContext? EditContext { get; set; }

    /// <summary>The form's field map, so a validation summary can turn a message into a link to this control.</summary>
    [CascadingParameter] private Dictionary<FieldIdentifier, string>? FieldRegistry { get; set; }

    /// <summary>Identifier of the bound model field, created from the component's <c>For</c> accessor.</summary>
    protected FieldIdentifier FieldId { get; private set; }

    /// <summary>Whether this field watches the cascaded edit context for value changes to render its own
    /// validation message. A wrapper field that forwards For to an inner field turns this off so the
    /// validation update renders only once.</summary>
    protected virtual bool TracksValidation => true;

    private EditContext? _validationContext;
    private bool _usesCustomValidationRendering;
    private bool _readValidationOutput;
    private string? _lastRenderedError;
    private bool _hasBoundField;
    private UnchangedParameters? _parameters;
    private bool _skipRender;

    /// <summary>
    /// When true, a render caused by the parent passing parameters that cannot change this field's markup is
    /// skipped (see <see cref="UnchangedParameters"/>), so one field committing a value does not re-render every
    /// other field on the page. Renders the field asks for itself - events, validation - are never skipped.
    /// </summary>
    protected virtual bool SkipsUnchangedParameters => false;

    /// <summary>Whether the field's markup currently reads its delegate parameters (day predicates, templates,
    /// parsers). A picker reads them only while its calendar is shown.</summary>
    protected virtual bool DelegatesAffectRender => true;

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        // A template or another delegate can read validation state beyond this field's own message.
        if (!_usesCustomValidationRendering)
        {
            foreach (var parameter in parameters)
            {
                if (parameter.Value is not Delegate) continue;
                _usesCustomValidationRendering = true;
                break;
            }
        }
        if (SkipsUnchangedParameters)
            _skipRender = (_parameters ??= new UnchangedParameters()).Matches(parameters, DelegatesAffectRender);
        var task = base.SetParametersAsync(parameters);
        SyncValidationSubscription();
        // The render the push asks for has been decided by now; a skip left unconsumed (a render was already
        // queued, so ShouldRender was not asked) must not swallow the field's next render of its own.
        _skipRender = false;
        return task;
    }

    /// <inheritdoc />
    protected override bool ShouldRender()
    {
        if (!_skipRender) return true;
        _skipRender = false;
        return false;
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        _usesCustomValidationRendering |= GetType().Assembly != typeof(FlareFieldBase).Assembly;
        SyncValidationSubscription();
    }

    private void SyncValidationSubscription()
    {
        if (!TracksValidation)
        {
            if (_validationContext is not null)
            {
                _validationContext.OnValidationStateChanged -= HandleValidationStateChanged;
                _validationContext = null;
            }
            return;
        }
        if (ReferenceEquals(_validationContext, EditContext)) return;
        if (_validationContext is not null)
            _validationContext.OnValidationStateChanged -= HandleValidationStateChanged;
        _validationContext = EditContext;
        InvalidateValidationError();
        if (_validationContext is not null)
            _validationContext.OnValidationStateChanged += HandleValidationStateChanged;
    }

    /// <summary>
    /// Recomputes <see cref="FieldId"/> from the supplied validation accessor. Call from
    /// <see cref="ComponentBase.OnParametersSet"/> with the component's <c>For</c> expression.
    /// </summary>
    /// <typeparam name="TField">Type of the bound model field.</typeparam>
    /// <param name="accessor">Lambda selecting the bound model field, or null when the field is unbound.</param>
    protected void UpdateFieldIdentifier<TField>(Expression<Func<TField>>? accessor)
    {
        InvalidateValidationError();
        if (EditContext is not null && accessor is not null)
        {
            FieldId = FieldIdentifier.Create(accessor);
            _hasBoundField = true;
        }
        else
        {
            FieldId = default;
            _hasBoundField = false;
        }
        SyncFieldRegistration();
    }

    private Dictionary<FieldIdentifier, string>? _registeredFieldRegistry;
    private FieldIdentifier _registeredField;
    private string? _registeredControlId;

    // Keeps the form's map in step with this field: a field that moves to another form unregisters
    // from the old one, and a field that stops being bound disappears from the map.
    private void SyncFieldRegistration()
    {
        if (!_hasBoundField || !ReferenceEquals(FieldRegistry, _registeredFieldRegistry)
            || _registeredControlId is not null && !_registeredField.Equals(FieldId))
            UnregisterField();
        if (FieldRegistry is null || !_hasBoundField) return;
        _registeredFieldRegistry = FieldRegistry;
        _registeredField = FieldId;
        _registeredControlId = EffectiveControlId;
        FieldRegistry[_registeredField] = _registeredControlId;
    }

    private void UnregisterField()
    {
        if (_registeredFieldRegistry is not null && _registeredControlId is not null
            && _registeredFieldRegistry.TryGetValue(_registeredField, out var current)
            && current == _registeredControlId)
        {
            _registeredFieldRegistry.Remove(_registeredField);
        }
        _registeredFieldRegistry = null;
        _registeredControlId = null;
    }

    private bool _validationErrorCached;
    private string? _cachedValidationError;

    private void InvalidateValidationError()
    {
        _validationErrorCached = false;
        _cachedValidationError = null;
    }

    /// <summary>The first validation message for the bound field, or null when the field is unbound or valid.</summary>
    protected string? ValidationError
    {
        get
        {
            if (EditContext is null || !_hasBoundField) return null;
            if (_validationErrorCached) return _cachedValidationError;
            string? error = null;
            foreach (var message in EditContext.GetValidationMessages(FieldId))
            {
                error = message;
                break;
            }
            _cachedValidationError = error;
            _validationErrorCached = true;
            return error;
        }
    }

    /// <summary>The error shown to the user: an explicit <paramref name="errorText"/> override wins over validation.</summary>
    /// <param name="errorText">The component's <c>ErrorText</c> parameter value.</param>
    /// <returns>The override, the first validation message, or null.</returns>
    protected string? DisplayedError(string? errorText)
    {
        var error = errorText ?? ValidationError;
        if (!_usesCustomValidationRendering && EditContext is not null)
        {
            _lastRenderedError = error;
            _readValidationOutput = true;
        }
        return error;
    }

    /// <summary>A stable, unique DOM id for this field's control element. Wires the label's <c>for</c>
    /// and the <c>aria-describedby</c> targets; generated once per component instance.</summary>
    protected string ControlId { get; } = $"flare-field-{Guid.NewGuid():N}";

    /// <summary>The id of the field's control as the label and the validation summary must reference it.
    /// Defaults to <see cref="ControlId"/>; a field that renders a consumer-supplied
    /// <c>InputAttributes["id"]</c> overrides it with that value.</summary>
    protected virtual string EffectiveControlId => ControlId;

    private string? _helperId;
    private string? _errorId;

    /// <summary>The DOM id of the helper-text element (derived from <see cref="ControlId"/>).</summary>
    protected string HelperId => _helperId ??= $"{ControlId}-help";

    /// <summary>The DOM id of the error-text element (derived from <see cref="ControlId"/>).</summary>
    protected string ErrorId => _errorId ??= $"{ControlId}-err";

    /// <summary>The error currently shown: the <see cref="ErrorText"/> override, else the bound
    /// validation message, else null. Parameterless convenience over <see cref="DisplayedError"/> that
    /// reads the inherited <see cref="ErrorText"/>.</summary>
    protected string? DisplayedErrorText => DisplayedError(ErrorText);

    /// <summary>The <c>aria-describedby</c> target for the control: the error id when an error is shown,
    /// else the helper id when helper text is present, else null. Fields with an EXTRA describedby source
    /// (e.g. an <c>AriaDescribedBy</c> parameter) compose this with their own.</summary>
    protected string? SupportDescribedBy =>
        !string.IsNullOrEmpty(DisplayedErrorText) ? ErrorId :
        !string.IsNullOrEmpty(HelperText) ? HelperId : null;

    /// <summary>Notifies the edit context that the bound field changed, when the field is bound.</summary>
    protected void NotifyFieldChanged()
    {
        if (EditContext is not null && _hasBoundField)
            EditContext.NotifyFieldChanged(FieldId);
    }

    private void HandleValidationStateChanged(object? sender, ValidationStateChangedEventArgs e)
        => InvokeAsync(RenderValidationChange);

    private void RenderValidationChange()
    {
        InvalidateValidationError();
        if (!_usesCustomValidationRendering
            && (!_readValidationOutput
                || string.Equals(_lastRenderedError, ErrorText ?? ValidationError, StringComparison.Ordinal)))
            return;
        StateHasChanged();
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_validationContext is not null)
            _validationContext.OnValidationStateChanged -= HandleValidationStateChanged;
        UnregisterField();
        await base.DisposeAsync();
    }
}
