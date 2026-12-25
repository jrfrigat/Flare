namespace Flare.Components;

/// <summary>
/// One data column of a <c>FlareDataGrid</c> whose value selector keeps its type: sorting compares
/// the values in their own type and filtering compares native values, so number and date columns do
/// not box or format every row. Everything else - heading, formatting, editing, composite layout,
/// bands, custom comparisons and filter predicates - matches <c>FlareColumn</c>.
/// </summary>
/// <typeparam name="TItem">Row type of the grid this column belongs to.</typeparam>
/// <typeparam name="TValue">Type of the values this column reads from a row.</typeparam>
public partial class FlareTypedColumn<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicProperties | System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicFields)] TItem, TValue>;
