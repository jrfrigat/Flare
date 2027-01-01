using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Components.Resources;
using Flare.Icons;
using Querio;

namespace Flare.Components;

// Code-behind for FlareQueryBuilder: query draft editing and spec emission.
public partial class FlareQueryBuilder
{
    private static readonly System.Globalization.CultureInfo Culture = System.Globalization.CultureInfo.InvariantCulture;

    private QueryDraft _draft = new();
    private QueryValidationResult _validation = new([]);
    private QuerySpec? _emitted;
    private QuerySpec? _specParameter;
    private QuerySchema? _boundSchema;
    private QueryChoices? _choices;

    /// <summary>The entities, relations and functions a query may use. Required.</summary>
    [Parameter, EditorRequired] public QuerySchema? Schema { get; set; }

    /// <summary>
    /// What the query is ultimately going to run on. Setting it narrows every list the designer
    /// offers to what that target can actually express - a backend with no set operators stops
    /// offering "is one of", one that cannot keep unmatched rows stops offering an outer join. Null
    /// offers everything the schema allows.
    /// </summary>
    [Parameter] public IQueryCapabilities? Capabilities { get; set; }

    /// <summary>
    /// The query being composed. Two-way bindable, so a spec built in code or restored from storage
    /// opens in the designer and carries on from there.
    /// </summary>
    [Parameter] public QuerySpec? Spec { get; set; }

    /// <summary>Raised whenever the composed query changes.</summary>
    [Parameter] public EventCallback<QuerySpec> SpecChanged { get; set; }

    /// <summary>Raised when the query is submitted. Never fires while the query has problems.</summary>
    [Parameter] public EventCallback<QuerySpec> OnSubmit { get; set; }

    /// <summary>Whether the submit button is shown.</summary>
    [Parameter] public bool ShowSubmit { get; set; } = true;

    /// <summary>Whether the list of problems is shown.</summary>
    [Parameter] public bool ShowValidation { get; set; } = true;

    /// <summary>Every caption the designer shows.</summary>
    [Parameter] public QueryBuilderLabels? Labels { get; set; }
    private readonly QueryLabelsCache _labelCache = new();
    private QueryBuilderLabels EffectiveLabels => _labelCache.Resolve(Labels, LocalizationState,
        InterfaceCulture, Localizer<Flare.Components.Resources.QueryStrings>());

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.QueryBuilder.Root;

    protected override void OnParametersSet()
    {
        if (Schema is null) return;

        // Reopen the draft when the host swaps the schema, or hands in a spec this component did not
        // itself emit - otherwise every keystroke would be undone by the round trip.
        var externalSpecChanged = !ReferenceEquals(Spec, _specParameter) && !ReferenceEquals(Spec, _emitted);
        _specParameter = Spec;
        if (!ReferenceEquals(_boundSchema, Schema) || externalSpecChanged)
        {
            _boundSchema = Schema;
            _draft = QueryDraft.FromSpec(Spec, Schema);
            Revalidate();
        }
        else if (!ReferenceEquals(_choices?.Capabilities, Capabilities ?? QueryCapabilities.All))
        {
            // Retargeting mid-edit keeps the query but re-reads what may be offered for it.
            Revalidate();
        }
    }

    private void Rebuild()
    {
        Revalidate();
        if (SpecChanged.HasDelegate) SpecChanged.InvokeAsync(_emitted);
    }

    private void Revalidate()
    {
        if (Schema is null) return;
        _emitted = _draft.ToSpec();
        _validation = _emitted.Validate(Schema);
        // What the query may be offered next is worked out by the core, not here: a designer is only
        // one of the things that builds a query, and they must all agree on what is allowed.
        _choices = QueryChoices.For(_emitted, Schema, Capabilities);
    }

    private async Task Submit()
    {
        if (_emitted is null || !_validation.IsValid) return;
        if (OnSubmit.HasDelegate) await OnSubmit.InvokeAsync(_emitted);
    }

    private static int? ParseCount(string? raw)
        => int.TryParse(raw, System.Globalization.NumberStyles.Integer, Culture, out var value) ? value : null;


    private IReadOnlyList<string> EntityKeys => Schema?.Entities.Select(entity => entity.Key).ToList() ?? [];

    private string EntityLabel(string key) => Schema?.FindEntity(key)?.Label ?? key;

    // The root may be an entity or a table function, so one dropdown carries both, tagged by prefix.
    // Which of the two are on offer is the core's answer, not this component's.
    private IReadOnlyList<string> Sources
        => Schema is null
            ? []
            : QueryChoices.Roots(Schema, Capabilities)
                .Select(root => (root.Kind == QuerySourceKind.Function ? "fn:" : "e:") + root.Key)
                .ToList();

    private string SourceLabel(string token)
        => token.StartsWith("fn:", StringComparison.Ordinal)
            ? (Schema?.FindFunction(token[3..])?.Label ?? token[3..]) + "()"
            : EntityLabel(token[2..]);

    private string RootToken
        => string.IsNullOrEmpty(_draft.RootFunction) ? "e:" + _draft.RootEntity : "fn:" + _draft.RootFunction;

    private void SetRoot(string? token)
    {
        if (string.IsNullOrEmpty(token)) return;
        _draft.RootArguments.Clear();

        if (token.StartsWith("fn:", StringComparison.Ordinal))
        {
            _draft.RootFunction = token[3..];
            _draft.RootEntity = string.Empty;
            var function = Schema?.FindFunction(_draft.RootFunction);
            if (function is not null)
            {
                foreach (var _ in function.Parameters) _draft.RootArguments.Add(new QueryArgumentDraft());
            }
        }
        else
        {
            _draft.RootFunction = null;
            _draft.RootEntity = token[2..];
        }

        if (string.IsNullOrEmpty(_draft.RootAlias)) _draft.RootAlias = SuggestAlias(_draft.RootEntity);
        Rebuild();
    }

    // Seeded from a join the core says is actually available, so a freshly added row already reaches
    // something rather than waiting to be corrected.
    private void AddJoin()
    {
        var offered = _choices?.Joins.FirstOrDefault();
        var entity = offered?.Entity ?? EntityKeys.FirstOrDefault() ?? string.Empty;
        _draft.Joins.Add(new QueryJoinDraft
        {
            Entity = entity,
            Alias = offered?.SuggestedAlias ?? SuggestAlias(entity),
            Relation = offered?.Relation,
        });
        Rebuild();
    }

    private void SetJoinEntity(QueryJoinDraft join, string? entity)
    {
        join.Entity = entity ?? string.Empty;
        join.Relation = RelationsFor(join).FirstOrDefault();
        Rebuild();
    }

    // Only relations that reach something already in the query are worth offering; anything else
    // would build a join the validator immediately rejects.
    private IReadOnlyList<string> RelationsFor(QueryJoinDraft join)
        => string.IsNullOrEmpty(join.Entity) || _choices is null
            ? []
            : _choices.Joins
                .Where(choice => string.Equals(choice.Entity, join.Entity, StringComparison.OrdinalIgnoreCase))
                .Select(choice => choice.Relation)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

    private string RelationLabel(string key) => Schema?.FindRelation(key)?.Label ?? key;

    private IReadOnlyList<QueryJoinKind> JoinKinds => _choices?.JoinKinds ?? [];

    private string SuggestAlias(string key) => _choices?.SuggestAlias(key) ?? key;


    private IReadOnlyList<string> ValueTargets
    {
        get
        {
            if (_choices is null) return [];
            var targets = _choices.Fields.Select(member => $"f:{member}").ToList();
            targets.AddRange(_choices.ValueFunctions.Select(function => "fn:" + function.Key));
            return targets;
        }
    }

    private string ValueTargetLabel(string token)
        => token.StartsWith("fn:", StringComparison.Ordinal)
            ? (Schema?.FindFunction(token[3..])?.Label ?? token[3..]) + "()"
            : token[2..];

    private static string ColumnToken(QueryColumnDraft column)
        => string.IsNullOrEmpty(column.Function)
            ? $"f:{column.Alias}.{column.Field}"
            : "fn:" + column.Function;

    private void SetColumn(QueryColumnDraft column, string? token)
    {
        column.Function = null;
        column.Arguments.Clear();
        column.Alias = string.Empty;
        column.Field = string.Empty;

        if (!string.IsNullOrEmpty(token))
        {
            if (token.StartsWith("fn:", StringComparison.Ordinal))
            {
                column.Function = token[3..];
                var function = Schema?.FindFunction(column.Function);
                if (function is not null)
                {
                    foreach (var _ in function.Parameters) column.Arguments.Add(new QueryArgumentDraft());
                }
            }
            else
            {
                var body = token[2..];
                var dot = body.IndexOf('.');
                if (dot > 0)
                {
                    column.Alias = body[..dot];
                    column.Field = body[(dot + 1)..];
                }
            }
        }

        if (string.IsNullOrEmpty(column.OutputAlias)) column.OutputAlias = column.Function ?? column.Field;
        Rebuild();
    }

    private void AddColumn()
    {
        var column = new QueryColumnDraft();
        _draft.Columns.Add(column);
        var first = ValueTargets.FirstOrDefault();
        if (first is not null) SetColumn(column, first);
        else Rebuild();
    }

    private QueryFieldChoice? ColumnField(QueryColumnDraft column)
        => _choices is null || string.IsNullOrEmpty(column.Alias) || string.IsNullOrEmpty(column.Field)
            ? null
            : _choices.Find(new QueryFieldRef(column.Alias, column.Field));

    private QueryFieldType? ColumnType(QueryColumnDraft column)
        => string.IsNullOrEmpty(column.Function)
            ? ColumnField(column)?.Type
            : Schema?.FindFunction(column.Function!)?.ReturnType;

    private bool IsTimestampColumn(QueryColumnDraft column) => ColumnType(column) == QueryFieldType.DateTime;

    // Offering only what the schema permits and the target can compute keeps the grid from producing
    // a query that would be rejected, or that would fail once it was rendered.
    private IReadOnlyList<string> AggregatesFor(QueryColumnDraft column)
    {
        var options = new List<string> { string.Empty };
        var allowed = ColumnField(column)?.Aggregates;
        if (allowed is null)
        {
            var type = ColumnType(column);
            if (type is null || _choices is null) return options;
            allowed = _choices.AggregatesForType(type.Value);
        }
        foreach (var aggregate in allowed) options.Add(aggregate.ToString());
        return options;
    }

    private string AggregateLabel(string value) => string.IsNullOrEmpty(value) ? EffectiveLabels.None : value;

    private void SetAggregate(QueryColumnDraft column, string? value)
    {
        column.Aggregate = string.IsNullOrEmpty(value)
            ? null
            : (QueryAggregate)Enum.Parse(typeof(QueryAggregate), value);
        if (column.Aggregate is not null) column.Truncate = null;
        Rebuild();
    }

    private IReadOnlyList<string> Periods
        => new[] { string.Empty }
            .Concat((_choices?.Periods ?? []).Select(period => period.ToString()))
            .ToList();

    private string PeriodLabel(string value) => string.IsNullOrEmpty(value) ? EffectiveLabels.None : value;

    private void SetPeriod(QueryColumnDraft column, string? value)
    {
        column.Truncate = string.IsNullOrEmpty(value)
            ? null
            : (QueryDateTruncation)Enum.Parse(typeof(QueryDateTruncation), value);
        Rebuild();
    }

    private static readonly IReadOnlyList<string> SortOptions =
        [string.Empty, nameof(QuerySortDirection.Ascending), nameof(QuerySortDirection.Descending)];

    private string SortLabel(string value) => value switch
    {
        nameof(QuerySortDirection.Ascending) => EffectiveLabels.Ascending,
        nameof(QuerySortDirection.Descending) => EffectiveLabels.Descending,
        _ => EffectiveLabels.None,
    };

    private void SetSort(QueryColumnDraft column, string? value)
    {
        column.Sort = string.IsNullOrEmpty(value)
            ? null
            : (QuerySortDirection)Enum.Parse(typeof(QuerySortDirection), value);
        Rebuild();
    }
}
