namespace Flare.Components;

// Export snapshot: the visible columns in display order and the full filtered and sorted row set, with
// the same FlareExportColumn shape the DOM grid builds, so DataGridExport and the standard exporters
// work against a canvas grid through DataGridContext.
public partial class FlareCanvasDataGrid<TItem>
{
    /// <summary>Builds the export snapshot for the current grid state: the visible columns in display
    /// order and the full filtered and sorted row set (all pages). Each column carries the raw value
    /// and type/format-aware display text matching what the canvas draws, including
    /// <see cref="CanvasGridColumn{TItem}.IndexedValue"/> row numbers. Pass the result to an
    /// <see cref="IDataGridExporter{TItem}"/>, or wire a <c>DataGridExport</c> through
    /// <see cref="Context"/>.</summary>
    /// <param name="fileName">Base file name (without extension) the exporter applies its own
    /// extension to.</param>
    /// <returns>The export payload.</returns>
    public DataGridExportData<TItem> GetExportData(string fileName)
    {
        var rows = GetRows();
#pragma warning disable CS8714
        Dictionary<TItem, int>? rowIndexByItem = null;
#pragma warning restore CS8714
        for (var i = 0; i < _gridColumns.Count && rowIndexByItem is null; i++)
        {
            if (_gridColumns[i].IndexedValue is null) continue;
#pragma warning disable CS8714
            rowIndexByItem = new Dictionary<TItem, int>(rows.Count);
#pragma warning restore CS8714
            for (var r = 0; r < rows.Count; r++) rowIndexByItem.TryAdd(rows[r], r);
        }

        var columns = new List<FlareExportColumn<TItem>>(_gridColumns.Count);
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            if (!column.HasValue) continue;
            var indexed = column.IndexedValue;
            if (indexed is not null)
            {
                var map = rowIndexByItem;
                object? ReadIndexed(TItem row) =>
                    map is not null && map.TryGetValue(row, out var index) ? indexed(row, index) : null;
                columns.Add(new FlareExportColumn<TItem>(column.Title, ReadIndexed)
                {
                    Text = row => FormatCellText(column, row, ReadIndexed(row)),
                });
            }
            else
            {
                columns.Add(new FlareExportColumn<TItem>(column.Title, column.GetValue)
                {
                    Text = row => FormatCellText(column, row, column.GetValue(row)),
                });
            }
        }

        return new DataGridExportData<TItem>
        {
            Columns = columns,
            Rows = rows,
            FileName = fileName,
        };
    }
}
