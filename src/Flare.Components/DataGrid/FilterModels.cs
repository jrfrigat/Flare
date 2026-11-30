namespace Flare.Components;

using Flare.Components.Resources;
using Microsoft.Extensions.Localization;

/// <summary>One editable condition row in the advanced filter builder.</summary>
public sealed class FilterCondition
{
    /// <summary>Column key this condition filters on.</summary>
    public string Key { get; set; } = "";
    /// <summary>Comparison operator.</summary>
    public FilterOperator Operator { get; set; } = FilterOperator.Equals;
    /// <summary>Primary comparison value.</summary>
    public string? Value { get; set; }
    /// <summary>Second value for range operators (e.g. Between).</summary>
    public string? Value2 { get; set; }
    /// <summary>Values for set operators (e.g. In).</summary>
    public List<string> Values { get; } = [];
}

/// <summary>A logical group in the advanced builder: child conditions and sub-groups combined with AND/OR.</summary>
public sealed class FilterGroupNode
{
    /// <summary>Or.</summary>
    public bool Or { get; set; }                       // false = And, true = Or
    /// <summary>Conditions.</summary>
    public List<FilterCondition> Conditions { get; } = [];
    /// <summary>Groups.</summary>
    public List<FilterGroupNode> Groups { get; } = [];
}

// Shared presentation of the filter operators: the menu filter offers a short list, both menus use the
// same localized labels, and every operator gets an icon that says what it compares.
internal static class DataGridFilterOperators
{
    /// <summary>Operators offered by the per-column menu filter.</summary>
    public static readonly FilterOperator[] Menu =
    [
        FilterOperator.Contains,
        FilterOperator.Equals,
        FilterOperator.NotEquals,
        FilterOperator.StartsWith,
        FilterOperator.EndsWith,
        FilterOperator.GreaterThan,
        FilterOperator.LessThan,
    ];

    public static string Label(IStringLocalizer<FlareStrings> text, FilterOperator op) => op switch
    {
        FilterOperator.Contains => text["DataGrid_OpContains"],
        FilterOperator.Equals => text["DataGrid_OpEquals"],
        FilterOperator.NotEquals => text["DataGrid_OpNotEquals"],
        FilterOperator.StartsWith => text["DataGrid_OpStartsWith"],
        FilterOperator.EndsWith => text["DataGrid_OpEndsWith"],
        FilterOperator.GreaterThan => text["DataGrid_OpGreaterThan"],
        FilterOperator.GreaterThanOrEqual => text["DataGrid_OpGreaterOrEqual"],
        FilterOperator.LessThan => text["DataGrid_OpLessThan"],
        FilterOperator.LessThanOrEqual => text["DataGrid_OpLessOrEqual"],
        FilterOperator.Between => text["DataGrid_OpBetween"],
        FilterOperator.NotBetween => text["DataGrid_OpNotBetween"],
        FilterOperator.In => text["DataGrid_OpIn"],
        FilterOperator.NotIn => text["DataGrid_OpNotIn"],
        FilterOperator.IsNull => text["DataGrid_OpIsNull"],
        FilterOperator.IsNotNull => text["DataGrid_OpIsNotNull"],
        _ => op.ToString(),
    };

    public static FlareSvgIcon Icon(FilterOperator op) => op switch
    {
        FilterOperator.Contains => FlareIcons.Search,
        FilterOperator.Equals => FlareIcons.DragHandle,        // two bars: the "=" sign
        FilterOperator.NotEquals => FlareIcons.Close,
        FilterOperator.StartsWith => FlareIcons.ArrowForward,
        FilterOperator.EndsWith => FlareIcons.ArrowBack,
        FilterOperator.GreaterThan or FilterOperator.GreaterThanOrEqual => FlareIcons.ChevronRight,
        FilterOperator.LessThan or FilterOperator.LessThanOrEqual => FlareIcons.ChevronLeft,
        FilterOperator.Between or FilterOperator.NotBetween => FlareIcons.Tune,
        FilterOperator.In => FlareIcons.Check,
        FilterOperator.NotIn => FlareIcons.Close,
        FilterOperator.IsNull => FlareIcons.VisibilityOff,
        FilterOperator.IsNotNull => FlareIcons.Visibility,
        _ => FlareIcons.FilterAlt,
    };
}
