using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using System.Globalization;

namespace Flare.Components;

// Cell rendering and inline/batch editing: composite cell builder, edit inputs, row edit actions,
// and the batch edit buffer. Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{

    private RenderFragment RenderCell(DataGridColumn<TItem> col, TItem item) => builder => BuildCell(builder, col, item);

    private void BuildCell(RenderTreeBuilder builder, DataGridColumn<TItem> col, TItem item)
    {
        if (col.IsComposite)
            BuildCompositeCell(builder, col, item);
        else if (col.CellTemplate is not null)
            builder.AddContent(0, col.CellTemplate(item));
        else
            BuildTypedValue(builder, col.GetValue(item), col.Type, col.Format, col.NullText);
    }

    // Renders a raw cell value type-aware: a boolean as a read-only checkbox icon, everything else as
    // culture/format-aware text via DataGridValueFormatter. ColumnDataType.Auto infers from the value.
    private void BuildTypedValue(RenderTreeBuilder builder, object? value, ColumnDataType type, string? format, string? nullText)
    {
        var resolved = DataGridValueFormatter.Resolve(type, value);
        if (resolved == ColumnDataType.Boolean && value is bool b)
        {
            var stateClass = b ? Css.Classes.DataGrid.BoolOn : Css.Classes.DataGrid.BoolOff;
            builder.OpenComponent<FlareIconView>(0);
            builder.AddAttribute(1, "Value", b ? FlareIcons.CheckBox : FlareIcons.CheckBoxOutlineBlank);
            builder.AddAttribute(2, "Class", $"{Css.Classes.DataGrid.BoolCell} {stateClass}");
            builder.AddAttribute(3, "AriaLabel", b ? "true" : "false");
            builder.CloseComponent();
            return;
        }
        builder.AddContent(0, DataGridValueFormatter.FormatText(
            value, resolved, format, nullText, FormattingCulture));
    }

    // Renders a composite host column's cell as a CSS grid of labelled, stacked fields.
    private void BuildCompositeCell(RenderTreeBuilder builder, DataGridColumn<TItem> col, TItem item)
    {
        var rows = col.CompositeRows!;
        var fieldsByRow = rows.Select(r => r.Fields.Cast<FlareColumnBase<TItem>>().ToList()).ToList();
        var columns = fieldsByRow.Count > 0 ? fieldsByRow.Max(r => r.Sum(f => Math.Max(1, f.ColSpan))) : 1;

        var seq = 0;
        builder.OpenElement(seq++, "div");
        builder.AddAttribute(seq++, "class", Css.Classes.DataGrid.Composite);
        builder.AddAttribute(seq++, "style", $"grid-template-columns:repeat({columns},minmax(0,1fr));");
        foreach (var fields in fieldsByRow)
        {
            foreach (var field in fields)
            {
                builder.OpenElement(seq++, "div");
                builder.AddAttribute(seq++, "class", Css.Classes.DataGrid.CompositeField);
                builder.AddAttribute(seq++, "style", $"grid-column:span {Math.Max(1, field.ColSpan)};");
                if (!string.IsNullOrEmpty(field.Title))
                {
                    builder.OpenElement(seq++, "span");
                    builder.AddAttribute(seq++, "class", Css.Classes.DataGrid.CompositeLabel);
                    builder.AddContent(seq++, field.Title);
                    builder.CloseElement();
                }
                builder.OpenElement(seq++, "span");
                builder.AddAttribute(seq++, "class", Css.Classes.DataGrid.CompositeValue);
                if (field.Template is not null)
                    builder.AddContent(seq++, field.Template(item));
                else
                    BuildTypedValue(builder, field.ValueSelector?.Invoke(item), field.Type, field.Format, field.NullText);
                builder.CloseElement();
                builder.CloseElement();
            }
        }
        builder.CloseElement();
    }

    // Edit-aware cell: while the row is inline- or batch-edited and the column is Editable, render its
    // EditTemplate (if any) or a compact Flare editor bound to that row's edit buffer; otherwise
    // display. The editor sits in a size-contained wrapper so its intrinsic width cannot re-lay-out
    // the table's columns. Containment zeroes that width rather than keeping the old one, which let an
    // auto-layout column shrink when its widest cell became an editor - so the display cell is also
    // rendered in a hidden, zero-height block whose text keeps the column's intrinsic width unchanged.
    private RenderFragment RenderCellOrInput(DataGridColumn<TItem> col, TItem item, bool isEditing) => builder =>
    {
        var buffer = EditBufferFor(item, col);
        if (isEditing && col.Editable && buffer is not null)
        {
            // Custom templates are not duplicated: their content may register JS or render interactive
            // elements that must exist once. A caller-supplied EditTemplate owns its cell's sizing.
            if (col.CellTemplate is null)
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", Css.Classes.DataGrid.EditSizing);
                builder.AddAttribute(2, "aria-hidden", "true");
                builder.AddContent(3, RenderCell(col, item));
                builder.CloseElement();
            }

            builder.OpenElement(4, "div");
            builder.AddAttribute(5, "class", Css.Classes.DataGrid.EditInput);
            if (col.EditTemplate is not null)
            {
                builder.AddContent(6, col.EditTemplate(item));
            }
            else if (col.HasValue)
            {
                var key = col.Title;
                if (!buffer.ContainsKey(key))
                    buffer[key] = EditSeed(col, item);
                BuildTypedEditInput(builder, col, key, buffer);
            }
            builder.CloseElement();
            return;
        }
        builder.OpenRegion(0);
        BuildCell(builder, col, item);
        builder.CloseRegion();
    };

    // The buffer a row's editors write into: the per-row batch buffer while the row is in a batch,
    // the single inline buffer while the row is edited, or the cell buffer for the active cell.
    private Dictionary<string, string>? EditBufferFor(TItem item, DataGridColumn<TItem> col)
    {
        if (IsBatchEditing(item))
            return _batchEditValues.TryGetValue(item, out var batch) ? batch : null;
        if (_editingItem is not null && EqualityComparer<TItem>.Default.Equals(_editingItem, item))
            return _editValues;
        return IsCellEditing(item, col) ? _editValues : null;
    }


    // Seeds the edit buffer with a round-trip-safe string for the column type: invariant numbers and
    // ISO dates/times so the matching typed editor (and the consumer of GetEditValues) can parse them.
    private string EditSeed(DataGridColumn<TItem> col, TItem item)
    {
        var raw = col.GetValue(item);
        if (raw is null) return string.Empty;
        return ResolveColumnDataType(col.Key, col.Type) switch
        {
            ColumnDataType.Boolean => raw is bool b ? b.ToString() : raw.ToString() ?? string.Empty,
            ColumnDataType.Number => raw is IFormattable nf ? nf.ToString(null, CultureInfo.InvariantCulture) : raw.ToString() ?? string.Empty,
            ColumnDataType.Date => AsDateTime(raw)?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? raw.ToString() ?? string.Empty,
            ColumnDataType.DateTime => AsDateTime(raw)?.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) ?? raw.ToString() ?? string.Empty,
            ColumnDataType.Time => AsTime(raw)?.ToString(@"hh\:mm") ?? raw.ToString() ?? string.Empty,
            _ => raw.ToString() ?? string.Empty,
        };
    }

    private static DateTime? AsDateTime(object raw) => raw switch
    {
        DateTime dt => dt,
        DateTimeOffset dto => dto.DateTime,
        DateOnly d => d.ToDateTime(TimeOnly.MinValue),
        _ => null,
    };

    private static TimeSpan? AsTime(object raw) => raw switch
    {
        TimeOnly t => t.ToTimeSpan(),
        TimeSpan ts => ts,
        DateTime dt => dt.TimeOfDay,
        _ => null,
    };

    // Picks the inline editor from the column's data type: bool -> checkbox, enum -> select, typed
    // values -> the Flare picker/field for that type, otherwise a text box. All write back into the
    // row's string buffer; the date and time controls convert to/from their own value types.
    private void BuildTypedEditInput(RenderTreeBuilder builder, DataGridColumn<TItem> col, string key,
        Dictionary<string, string> buffer)
    {
        var current = buffer.TryGetValue(key, out var v) ? v : string.Empty;
        switch (ResolveColumnDataType(col.Key, col.Type))
        {
            case ColumnDataType.Boolean:
                builder.OpenComponent<FlareCheckbox<bool>>(0);
                builder.AddAttribute(1, "Value", string.Equals(current, "true", StringComparison.OrdinalIgnoreCase));
                builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<bool>(this, b => buffer[key] = b.ToString()));
                builder.CloseComponent();
                break;
            case ColumnDataType.Enum:
                builder.OpenComponent<FlareSelect<string>>(0);
                builder.AddAttribute(1, "Items", DistinctValues(col.Key).ToList());
                builder.AddAttribute(2, "Value", current);
                builder.AddAttribute(3, "ValueChanged", EventCallback.Factory.Create<string?>(this, val => buffer[key] = val ?? string.Empty));
                builder.AddAttribute(4, "Size", EditorSize);
                builder.CloseComponent();
                break;
            case ColumnDataType.Number: BuildEditInput(builder, buffer, key, "number"); break;
            case ColumnDataType.Date: BuildDateEditInput(builder, buffer, key, current); break;
            case ColumnDataType.DateTime: BuildDateTimeEditInput(builder, buffer, key, current); break;
            case ColumnDataType.Time: BuildTimeEditInput(builder, buffer, key, current); break;
            default: BuildEditInput(builder, buffer, key, "text"); break;
        }
    }

    private void BuildDateEditInput(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = DateOnly.TryParseExact(current, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date : (DateOnly?)null;
        builder.OpenComponent<FlareDatePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<DateOnly?>(this,
            v => buffer[key] = v?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    private void BuildDateTimeEditInput(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = DateTime.TryParseExact(current, "yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? new DateTimeOffset(date) : (DateTimeOffset?)null;
        builder.OpenComponent<FlareDateTimePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<DateTimeOffset?>(this,
            v => buffer[key] = v?.DateTime.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    private void BuildTimeEditInput(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key, string current)
    {
        var value = TimeOnly.TryParseExact(current, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time)
            ? time : (TimeOnly?)null;
        builder.OpenComponent<FlareTimePicker>(0);
        builder.AddAttribute(1, "Value", value);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<TimeOnly?>(this,
            v => buffer[key] = v?.ToString("HH:mm", CultureInfo.InvariantCulture) ?? string.Empty));
        builder.AddAttribute(3, "Size", EditorSize);
        builder.CloseComponent();
    }

    // Compact FlareField bound to the row's edit buffer for the given column key.
    private void BuildEditInput(RenderTreeBuilder builder, Dictionary<string, string> buffer, string key,
        string inputType = "text")
    {
        builder.OpenComponent<FlareField<string>>(0);
        builder.AddAttribute(1, "Value", buffer.TryGetValue(key, out var v) ? v : string.Empty);
        builder.AddAttribute(2, "ValueChanged", EventCallback.Factory.Create<string?>(
            this, val => buffer[key] = val ?? string.Empty));
        builder.AddAttribute(3, "Immediate", true);
        builder.AddAttribute(4, "Size", EditorSize);
        builder.AddAttribute(5, "Type", inputType);
        builder.CloseComponent();
    }

    // Icon-only FlareButton used for the row edit/save/cancel actions.
    private void BuildIconButton(RenderTreeBuilder builder, int seq, FlareIcon icon, string ariaLabel, Func<Task> onClick)
    {
        builder.OpenComponent<FlareButton>(seq);
        builder.AddAttribute(seq + 1, "Variant", ButtonVariant.Text);
        builder.AddAttribute(seq + 2, "Size", EditorSize);
        builder.AddAttribute(seq + 3, "AriaLabel", ariaLabel);
        builder.AddAttribute(seq + 4, "OnClick", EventCallback.Factory.Create<MouseEventArgs>(this, async _ => await onClick()));
        builder.AddAttribute(seq + 5, "ChildContent", (RenderFragment)(b =>
        {
            b.OpenComponent<FlareIconView>(0);
            b.AddAttribute(1, "Value", icon);
            b.CloseComponent();
        }));
        builder.CloseComponent();
    }

    private RenderFragment RenderEditActions(TItem item) => builder =>
    {
        // A batch row leaves the batch from its own action; the batch toolbar saves or cancels all.
        if (IsBatchEditing(item))
        {
            BuildIconButton(builder, 0, FlareIcons.Close, CoreText["DataGrid_Cancel"],
                () => { ToggleBatchEdit(item); StateHasChanged(); return Task.CompletedTask; });
            return;
        }

        // EqualityComparer.Default (not ReferenceEquals) so a struct TItem is not boxed into two
        // distinct references that never match -- and to stay consistent with selection equality.
        var isEditing = _editingItem is not null && EqualityComparer<TItem>.Default.Equals(_editingItem, item);
        if (isEditing)
        {
            BuildIconButton(builder, 0, FlareIcons.Check, CoreText["DataGrid_Save"], () => SaveRowAsync(item));
            BuildIconButton(builder, 10, FlareIcons.Close, CoreText["DataGrid_Cancel"], () => CancelRowAsync(item));
        }
        else
        {
            BuildIconButton(builder, 0, FlareIcons.Edit, CoreText["DataGrid_Edit"], () => { BeginEdit(item); return Task.CompletedTask; });
        }
    };

    /// <summary>Starts editing a row. In <see cref="DataGridEditMode.Batch"/> the row joins the batch;
    /// otherwise it is inline-edited. Does nothing when this grid has no editable column.</summary>
    /// <param name="item">The row to edit.</param>
    public Task BeginEditAsync(TItem item)
    {
        if (!_inlineEditEnabled || item is null) return Task.CompletedTask;
        if (EditMode == DataGridEditMode.Batch) BeginBatchEdit(item);
        else BeginEdit(item);
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Starts editing the selected rows. In <see cref="DataGridEditMode.Batch"/> every selected
    /// row joins the batch; otherwise the first selected row is inline-edited. Does nothing when nothing
    /// is selected or the grid has no editable column.</summary>
    public Task BeginEditSelectedAsync()
    {
        if (!_inlineEditEnabled || _selection.Count == 0) return Task.CompletedTask;
        if (EditMode == DataGridEditMode.Batch)
            foreach (var item in _selection) BeginBatchEdit(item);
        else
            BeginEdit(_selection.First());
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Adds rows to the batch edit set, whatever the <see cref="EditMode"/>: each listed row
    /// renders its editors and the batch toolbar saves or cancels them together.</summary>
    /// <param name="items">Rows to add; rows already in the batch keep their values.</param>
    public Task BeginBatchEditAsync(IEnumerable<TItem> items)
    {
        if (!_inlineEditEnabled || items is null) return Task.CompletedTask;
        foreach (var item in items)
            if (item is not null) BeginBatchEdit(item);
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Saves every row in the batch edit set; raises <c>OnBatchSave</c>.</summary>
    public Task SaveBatchEditAsync() => SaveBatchAsync();

    /// <summary>Discards every batch edit; raises <c>OnBatchCancel</c>.</summary>
    public Task CancelBatchEditAsync() => CancelBatchAsync();

    private void BeginEdit(TItem item)
    {
        if (_cellEditMode)
        {
            var columns = _visibleColumns;
            var columnIndex = -1;
            for (var i = 0; i < columns.Count; i++)
            {
                if (IsCellEditable(columns[i])) { columnIndex = i; break; }
            }
            if (columnIndex < 0) return;
            var rows = _pageItems;
            var rowIndex = -1;
            for (var i = 0; i < rows.Count; i++)
            {
                if (EqualityComparer<TItem>.Default.Equals(rows[i], item)) { rowIndex = i; break; }
            }
            if (rowIndex < 0 || !IsRowRendered(rowIndex)) return;
            if (_editingCellActive) ResetCellEditState();
            BeginCellEdit(item, columns[columnIndex], rowIndex, columnIndex);
            return;
        }
        _editingItem = item;
        _editValues.Clear();
        foreach (var col in _gridColumns.Where(c => c.Editable && c.HasValue))
            _editValues[col.Title] = EditSeed(col, item);
    }

    private async Task SaveRowAsync(TItem item)
    {
        _editingItem = default;
        await OnRowSaved.InvokeAsync(item);
        _editValues.Clear();
    }

    private async Task CancelRowAsync(TItem item)
    {
        _editingItem = default;
        _editValues.Clear();
        await OnRowCancelled.InvokeAsync(item);
    }

    /// <summary>Returns the current edit values keyed by column title. Available during OnRowSaved.</summary>
    public IReadOnlyDictionary<string, string> GetEditValues() => _editValues;


    private void BeginBatchEdit(TItem item)
    {
        _batchEditingItems.Add(item);
        if (!_batchEditValues.ContainsKey(item))
        {
            _batchEditValues[item] = new Dictionary<string, string>();
            foreach (var col in _gridColumns.Where(c => c.Editable && c.HasValue))
                _batchEditValues[item][col.Title] = EditSeed(col, item);
        }
    }

    private void ToggleBatchEdit(TItem item)
    {
        if (_batchEditingItems.Contains(item))
        {
            _batchEditingItems.Remove(item);
            _batchEditValues.Remove(item);
        }
        else
        {
            BeginBatchEdit(item);
        }
    }

    private void UpdateBatchEditValue(TItem item, string columnTitle, string value)
    {
        if (_batchEditValues.TryGetValue(item, out var values))
            values[columnTitle] = value;
    }

    private IReadOnlyDictionary<string, string>? GetBatchEditValues(TItem item)
    {
        return _batchEditValues.TryGetValue(item, out var values) ? values : null;
    }

    private bool IsBatchEditing(TItem item) => _batchEditingItems.Contains(item);

    private async Task SaveBatchAsync()
    {
#pragma warning disable CS8714
        var snapshot = new Dictionary<TItem, IReadOnlyDictionary<string, string>>();
#pragma warning restore CS8714
        foreach (var item in _batchEditingItems)
        {
            if (_batchEditValues.TryGetValue(item, out var values))
                snapshot[item] = values;
        }

        _batchEditingItems.Clear();
        _batchEditValues.Clear();

        await OnBatchSave.InvokeAsync(snapshot);
    }

    private async Task CancelBatchAsync()
    {
        _batchEditingItems.Clear();
        _batchEditValues.Clear();
        await OnBatchCancel.InvokeAsync();
    }
}
