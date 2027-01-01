using System.Diagnostics.CodeAnalysis;

namespace Flare.Components;

/// <summary>
/// Builds an edit form from the public properties of <typeparamref name="TModel"/>: one typed field per property,
/// chosen by its type (text, numeric, checkbox, date or date-time picker, or an enum select), described by
/// <see cref="FlareFormFieldAttribute"/>, and validated with data annotations.
/// </summary>
/// <typeparam name="TModel">The model type whose public properties become the form's fields.</typeparam>
// The fields are read from the model by reflection, so a trimmed app keeps its public properties.
public partial class FlareFormBuilder<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TModel>;
