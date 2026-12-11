namespace Flare.Components;

/// <summary>Semantic state of a table row. The state is presentation only: it tells the theme what
/// the row means, and the theme decides the color, tint and decoration.</summary>
public enum TableRowState
{
    /// <summary>No state.</summary>
    None,
    /// <summary>The row is marked for deletion.</summary>
    Deleted,
    /// <summary>The row contains an error.</summary>
    Error,
    /// <summary>The row contains a warning.</summary>
    Warning,
    /// <summary>The row carries informational content.</summary>
    Info,
    /// <summary>The row completed successfully.</summary>
    Success,
    /// <summary>The row is visually muted. This is presentation only; the row stays interactive.</summary>
    Muted,
}

/// <summary>Maps a row state to its accessible label resource.</summary>
internal static class TableRowStateText
{
    internal static string? Key(TableRowState state) => state switch
    {
        TableRowState.Deleted => "Table_RowStateDeleted",
        TableRowState.Error => "Table_RowStateError",
        TableRowState.Warning => "Table_RowStateWarning",
        TableRowState.Info => "Table_RowStateInfo",
        TableRowState.Success => "Table_RowStateSuccess",
        TableRowState.Muted => "Table_RowStateMuted",
        _ => null,
    };
}
