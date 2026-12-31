using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// Public [Parameter] surface of FlareDataGrid (data source, paging, selection, editing, theming,
// server-side change events). Split out of FlareDataGrid.razor for readability.
public partial class FlareDataGrid<TItem>
{
    /// <summary>In-memory data source bound to the grid. The grid treats another collection reference
    /// or a changed <see cref="ICollection{TItem}.Count"/> as new data; a list edited in place without
    /// changing its count is not re-read on a parent render, so give the grid a new list (or change its
    /// count) after such an edit.</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }
    /// <summary>Server-side data provider for paging and sorting.</summary>
    [Parameter] public Func<DataGridRequest, Task<DataGridResult<TItem>>>? ItemsProvider { get; set; }
    /// <summary>A queryable data source (e.g. an EF Core <c>DbSet</c>). When set, the grid translates
    /// its sort/filter/paging into a LINQ expression tree via <see cref="DataGridQuery"/> and runs it
    /// against this query - so the database does the work, with no hand-written <see cref="ItemsProvider"/>.
    /// An explicit <see cref="ItemsProvider"/> takes precedence. Executes synchronously; for async EF
    /// execution supply an <see cref="ItemsProvider"/> instead.
    /// <para>Requires dynamic code: not available when publishing with NativeAOT. Use
    /// <see cref="ItemsProvider"/> there.</para></summary>
    [Parameter] public IQueryable<TItem>? Queryable { get; set; }
    /// <summary>FlareColumn descriptors defining the grid columns.</summary>
    [Parameter] public RenderFragment? Columns { get; set; }
    /// <summary>Columns supplied as data instead of markup - generated from metadata, kept in a field,
    /// shared between grids or reordered in C#. Combines with <see cref="Columns"/>: markup columns come
    /// first (their band structure fixes their header positions), then these, and a definition whose
    /// <see cref="DataGridColumn{TItem}.Key"/> a markup column already uses is ignored.</summary>
    [Parameter] public IEnumerable<DataGridColumn<TItem>>? ColumnDefinitions { get; set; }
    /// <summary>
    /// Number of rows on a page, or <c>0</c> (the default) for no paging at all: every row goes into
    /// one page and the grid scrolls inside whatever height it was given. Paging and scrolling are
    /// independent - a paged grid still scrolls when its page is taller than <see cref="Height"/>.
    /// <para>
    /// Composes with <see cref="Virtual"/>: a virtualized grid recycles the rows of its current page.
    /// <see cref="InfiniteScroll"/> is the exception - loading the next page on scroll IS a paging
    /// strategy, so it replaces the pager.
    /// </para>
    /// <para>
    /// With an <see cref="ItemsProvider"/> or <see cref="Queryable"/>, <c>0</c> means one request for
    /// the whole set unless <see cref="Virtual"/> is on, which fetches a window at a time. That is what
    /// "no paging" has to mean against a remote source, so set a page size, <see cref="Virtual"/> or
    /// <see cref="InfiniteScroll"/> when the source is large.
    /// </para>
    /// </summary>
    [Parameter] public int PageSize { get; set; }
    /// <summary>Custom content displayed when no data rows are available. Defaults to FlareEmptyState.</summary>
    [Parameter] public RenderFragment? EmptyStateContent { get; set; }
    /// <summary>Overrides the loading indicator text.</summary>
    [Parameter] public string? LoadingText { get; set; }
    /// <summary>Accessible name of the grid's table element. <c>AdditionalAttributes</c> land on the
    /// root container, so this is the only way to name the table itself.</summary>
    [Parameter] public string? TableAriaLabel { get; set; }
    /// <summary>Overrides the placeholder text shown in filter inputs.</summary>
    [Parameter] public string? FilterPlaceholder { get; set; }
    /// <summary>Overrides the rows-per-page label shown next to the page size selector.</summary>
    [Parameter] public string? RowsLabel { get; set; }
    /// <summary>
    /// Recycles rows: only the visible window plus an overscan margin lives in the DOM. It decides
    /// nothing else - paging, grouping, the tree, detail rows, row reorder and cell selection all behave
    /// exactly as they do without it, and a paged grid recycles the rows of its current page.
    /// <para>
    /// <c>null</c> (the default) lets the grid decide: it recycles an in-memory source of more than 500
    /// rows when it has a height to scroll in (<see cref="Height"/> or <see cref="FlareContainerBase.FillHeight"/>). Set it
    /// explicitly to <c>true</c> or <c>false</c> to take the decision yourself - <c>false</c> is the
    /// answer when every row must be in the DOM for the browser's own find or for printing. With an
    /// <see cref="ItemsProvider"/> the choice is always yours, since the grid would have to fetch the
    /// whole set once to find out how big it is; combine the two to load rows on demand as the user
    /// scrolls.
    /// </para>
    /// <para>
    /// For an in-memory client-side set without grouping, banding, row details or infinite scroll, the
    /// grid measures rendered row heights (wrapped text and templates included), keeps the overscan
    /// above and below the visible rows, and anchors the top visible row when heights change. Replacing
    /// <see cref="Items"/> with a new list that keeps the existing rows in place and appends new rows
    /// keeps the measured heights and the scroll position, so a streamed result grows without flashing
    /// the first rows. Set <see cref="VirtualMode"/> to
    /// <see cref="VirtualizationMode.Virtualize"/> to force the fixed-item virtualizer on that
    /// path instead.
    /// </para>
    /// </summary>
    [Parameter] public bool? Virtual { get; set; }
    /// <summary>
    /// Which virtualizer renders the rows when the grid virtualizes. The default,
    /// <see cref="VirtualizationMode.Auto"/>, keeps the measured scroll-driven window on the
    /// simple client-side path and the fixed-item virtualizer (<c>Virtualize</c>) everywhere else;
    /// <see cref="VirtualizationMode.Virtualize"/> forces the fixed-item virtualizer on the
    /// simple path too as an escape hatch, and
    /// <see cref="VirtualizationMode.ScrollWindow"/> forces the measured window where it
    /// applies.
    /// <para>
    /// Grouping, banded composite records, row details, infinite scroll and an
    /// <see cref="ItemsProvider"/> always use the fixed-item virtualizer, whichever mode is set.
    /// </para>
    /// </summary>
    [Parameter] public VirtualizationMode VirtualMode { get; set; } = VirtualizationMode.Auto;
    /// <summary>
    /// Accumulates rows chunk by chunk as the user reaches the bottom, instead of paging. No pager is
    /// shown: this is a paging strategy of its own and it replaces <see cref="PageSize"/>'s.
    /// <para>
    /// It differs from <see cref="Virtual"/> in what it asks of the source, which is the whole reason
    /// both exist. A virtualized provider is asked for an arbitrary window - "rows 4000 to 4050" - and
    /// has to report a total, because the scrollbar cannot be sized without one. This one walks
    /// sequentially from the first chunk and learns where the end is by getting a short one, so it works
    /// against a source that can neither seek nor count: a cursor- or keyset-paginated API, a search
    /// endpoint, anything whose <c>COUNT</c> is too expensive to run per keystroke. Where the source can
    /// do both, <see cref="Virtual"/> is the better answer - it gives a real scrollbar and does not grow
    /// without bound.
    /// </para>
    /// <para>
    /// The chunk size is <see cref="PageSize"/>, or 50 when that is <c>0</c> (which means "do not page"
    /// and is no answer to "how much to fetch"). Loading stops when a chunk comes back shorter than the
    /// chunk size, or when the reported total is reached. Combine with <see cref="Virtual"/> to recycle
    /// what has accumulated - otherwise a long enough scroll ends with the whole set in the DOM.
    /// </para>
    /// </summary>
    [Parameter] public bool InfiniteScroll { get; set; }
    /// <summary>
    /// Keeps the header group - band rows, column titles and the filter row - pinned to the top of
    /// the table container while the rows scroll under it. Default <c>true</c>. Turn it off for a
    /// tall multi-row header that would eat the visible area, or for a print-shaped view where the
    /// header should scroll away with its rows. Has no visible effect on a grid with no height of its
    /// own, which does not scroll on its own to begin with. Pinned rows
    /// (<see cref="PinnedTopRows"/>, <see cref="PinnedBottomRows"/>) and the aggregate footer are separate
    /// promises and are not affected.
    /// </summary>
    [Parameter] public bool StickyHeader { get; set; } = true;
    /// <summary>
    /// How tall the whole component may be, as a CSS length - the toolbar, the pager and the footer
    /// are inside the budget, and the table container scrolls in what is left. Applies in EVERY mode,
    /// paged or not, virtualized or not. Ignored when <see cref="FlareContainerBase.FillHeight"/> is set.
    /// <para>
    /// Unset by default: the grid spends the height its parent gives it, the same way
    /// <see cref="FlareContainerBase.FillHeight"/> does. In a block or flex parent with a definite
    /// height it fills that height; where the parent has none it grows with its rows, so the page
    /// scrolls. <c>"auto"</c> and <c>"none"</c> opt out of filling explicitly and keep that
    /// content-sized behavior.
    /// </para>
    /// <para>
    /// A written length is a CAP: a grid with fewer rows than that is as tall as its rows. A
    /// PERCENTAGE is a height rather than a cap, because a percentage cap against a content-sized
    /// parent computes to <c>none</c>; it needs an ancestor with a definite height, and falls back to
    /// content height where there is none. When the height is the layout's answer rather than a number
    /// the page can write down, leave this unset or set
    /// <see cref="FlareContainerBase.FillHeight"/>.
    /// </para>
    /// </summary>
    [Parameter] public string? Height { get; set; }
    /// <summary>How the loading state is shown: a circular ring (default), skeleton rows, or text only.</summary>
    [Parameter] public DataGridLoadingIndicator LoadingIndicator { get; set; } = DataGridLoadingIndicator.Spinner;
    /// <summary>
    /// Estimated row height in pixels for the virtual scroller. On the in-memory client-side path the
    /// value is the starting estimate for rows not measured yet; rendered rows are measured and drive
    /// the scroll extent, so wrapped rows and templates of different heights do not need a fixed value.
    /// <list type="bullet">
    ///   <item><description><c>null</c> (default): reads the theme row-height token for the active size and <see cref="Dense"/> state. For content-sized <see cref="FlareSize.Xs"/> and <see cref="FlareSize.Sm"/> rows it computes the row height from the table cell line-height, vertical padding (the dense padding when <see cref="Dense"/> is set) and border width tokens. A fixed estimate is used when the tokens are unavailable.</description></item>
    ///   <item><description><c>&gt; 0</c>: fixed starting estimate and item height for the provider and other fixed-item virtual paths - faster rendering, use when all rows have the same height.</description></item>
    /// </list>
    /// </summary>
    [Parameter] public float? ItemSize { get; set; }
    /// <summary>
    /// Number of extra rows to render above/below the visible area (also fetched for <see cref="ItemsProvider"/>).
    /// On the in-memory client-side path the window re-centres with at least this many rows on each side of
    /// the visible rows and shifts in blocks rather than on every row boundary. While the grid is idle or
    /// scrolling slowly the window holds only this overscan; during a fast scroll it widens just enough to
    /// cover the rows that can pass while the next render is in flight, so a large count does not inflate
    /// the window by a second overscan-sized guard band.
    /// <list type="bullet">
    ///   <item><description><c>null</c> (default): 20 rows, or 10 when <see cref="Dense"/> is set.</description></item>
    ///   <item><description><c>&gt; 0</c>: custom overscan count for fine-tuning.</description></item>
    /// </list>
    /// </summary>
    [Parameter] public int? OverscanCount { get; set; }
    /// <summary>Enables drag-and-drop reordering of columns by dragging their headers.</summary>
    [Parameter] public bool ReorderableColumns { get; set; }
    /// <summary>Controlled column display order by column key - <c>Id</c>, else <c>SortKey</c>, else
    /// <c>Title</c> (left to right). Columns not listed keep their declared order at the end. When set,
    /// treat the grid as controlled and update this value from <see cref="OnColumnOrderChanged"/>.</summary>
    [Parameter] public IReadOnlyList<string>? ColumnOrder { get; set; }
    /// <summary>Raised after the user reorders columns, with the new left-to-right order (column keys).</summary>
    [Parameter] public EventCallback<IReadOnlyList<string>> OnColumnOrderChanged { get; set; }
    /// <summary>Enables row reordering. Pointer drag-and-drop and a keyboard gesture both raise
    /// <see cref="OnRowReordered"/>; the owner updates the backing data (the grid does not mutate
    /// <see cref="Items"/>). The keyboard gesture is Alt+ArrowUp/Down, which moves the
    /// focused row one position; plain Space, Enter and the arrows keep their selection and navigation
    /// meaning.</summary>
    [Parameter] public bool RowReorderable { get; set; }
    /// <summary>Raised after the user drags a row onto another row, with the dragged item, the drop
    /// target, and their indices within the current page.</summary>
    [Parameter] public EventCallback<DataGridRowReorder<TItem>> OnRowReordered { get; set; }
    /// <summary>Grouping levels, declared as nested <see cref="DataGridGroup{TItem}"/> child components
    /// (outermost first). When present, rows are grouped into nested, collapsible sections with optional
    /// per-level or grid-level aggregates. The level keys also flow to a server provider via
    /// <c>DataGridRequest.GroupKeys</c>.
    /// <example><code>
    /// &lt;Grouping&gt;
    ///   &lt;DataGridGroup Key="Role" Selector="@(p =&gt; p.Role)" /&gt;
    ///   &lt;DataGridGroup Key="City" Selector="@(p =&gt; p.City)" /&gt;
    /// &lt;/Grouping&gt;
    /// </code></example></summary>
    [Parameter] public RenderFragment? Grouping { get; set; }

    /// <summary>Tree-grid configuration for hierarchical data. When set, enables expand/collapse UI
    /// and recursive row rendering based on the ChildrenSelector.</summary>
    [Parameter] public DataGridTreeConfig<TItem>? Tree { get; set; }

    /// <summary>Controlled set of expanded tree rows. When null, expansion stays inside the grid and is
    /// seeded from <c>Tree.InitiallyExpanded</c>. When set, the grid is controlled: update this value
    /// from <see cref="ExpandedItemsChanged"/>.</summary>
    [Parameter] public HashSet<TItem>? ExpandedItems { get; set; }

    /// <summary>Raised when the user expands or collapses a tree row, with the new expanded set.</summary>
    [Parameter] public EventCallback<HashSet<TItem>> ExpandedItemsChanged { get; set; }

    /// <summary>Raised for each tree expansion change, with the row and its new state.</summary>
    [Parameter] public EventCallback<DataGridTreeExpandChanged<TItem>> OnExpandedChanged { get; set; }

    /// <summary>Row selection mode - none, single, or multiple.</summary>
    [Parameter] public SelectionMode SelectionMode { get; set; } = SelectionMode.None;
    /// <summary>Enables Excel-like cell-range selection. With the grid focused, arrow keys move the
    /// active cell, Shift+Arrow (and Shift+Home/End) extend a rectangular selection, click-drag and
    /// Shift+Click select with the mouse, and Ctrl+A selects the loaded filtered cells. Ctrl+C copies
    /// tab-separated text and an HTML table when supported, Ctrl+Shift+C includes column titles,
    /// and Ctrl+V pastes tab-separated text.</summary>
    [Parameter] public bool CellSelection { get; set; }
    /// <summary>Rows pinned to the top of the grid - always shown above the scrolling data, outside
    /// sorting, filtering and paging (e.g. a totals or highlighted row). Sticky in scrolling grids.</summary>
    [Parameter] public IReadOnlyList<TItem>? PinnedTopRows { get; set; }
    /// <summary>Rows pinned to the bottom of the grid - always shown below the scrolling data, outside
    /// sorting, filtering and paging. Sticky in scrolling grids (above any aggregate row).</summary>
    [Parameter] public IReadOnlyList<TItem>? PinnedBottomRows { get; set; }
    /// <summary>Raised on Ctrl+V when <see cref="CellSelection"/> is enabled: the clipboard's
    /// tab-separated text is parsed and mapped onto the cells starting at the top-left of the current
    /// selection. The handler applies each cell's value to its row item (the grid cannot write through
    /// the read-only column accessors itself).</summary>
    [Parameter] public EventCallback<DataGridPaste<TItem>> OnPaste { get; set; }
    /// <summary>Currently selected items for two-way binding.</summary>
    [Parameter] public HashSet<TItem>? SelectedItems { get; set; }
    /// <summary>Callback fired when the selected items set changes.</summary>
    [Parameter] public EventCallback<HashSet<TItem>> SelectedItemsChanged { get; set; }
    /// <summary>Callback fired when a row is clicked.</summary>
    [Parameter] public EventCallback<TItem> RowClick { get; set; }
    /// <summary>Template rendered as an expandable detail row below each data row.</summary>
    [Parameter] public RenderFragment<TItem>? RowDetailTemplate { get; set; }

    /// <summary>
    /// Optional leading row-header slot: a dedicated column before the data columns whose cells are
    /// <c>&lt;th scope="row"&gt;</c> and receive the row item and its logical position through
    /// <see cref="DataGridRowHeader{TItem}"/>. Null (the default) renders no row-header column.
    /// <para>
    /// Unlike a <see cref="DataGridColumn{TItem}"/> it is not a data column: it is outside the column
    /// picker, sorting, filtering, editing, cell-range selection, clipboard copy and export, and it
    /// carries no <c>role="gridcell"</c>. Its cell is not keyed by a DOM position, so virtualization,
    /// paging, sorting and filtering produce the logical <see cref="DataGridRowHeader{TItem}.Index"/>
    /// documented on that type (paged grids continue numbering across pages; infinite scroll numbers
    /// only the rows loaded so far rather than assuming an unknown remote total).
    /// </para>
    /// </summary>
    [Parameter] public RenderFragment<DataGridRowHeader<TItem>>? RowHeaderTemplate { get; set; }

    /// <summary>Header text of the leading row-header column, e.g. <c>"#"</c> or a localized row label.
    /// Empty by default; the body cells keep their <c>&lt;th scope="row"&gt;</c> semantics without it.</summary>
    [Parameter] public string? RowHeaderTitle { get; set; }

    /// <summary>Fixed CSS width of the leading row-header column (for example <c>"3rem"</c>). Null lets
    /// the table size it from its content and header.</summary>
    [Parameter] public string? RowHeaderWidth { get; set; }

    /// <summary>Sticks the leading row-header column to the start edge while the table scrolls
    /// horizontally, like a frozen column; frozen data columns stack after it. Default false.</summary>
    [Parameter] public bool RowHeaderFrozen { get; set; }
    /// <summary>Custom content rendered in the toolbar area above the table. Child components placed
    /// here (quick filter, presets, export, filter builder, column picker, pager) resolve the grid
    /// automatically via the cascade - no <c>Grid</c> binding needed.</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Custom content rendered in the footer area below the table (the toolbar's counterpart
    /// at the bottom). Like <see cref="ToolbarContent"/>, child components placed here resolve the grid
    /// automatically via the cascade. Use it to position grid controls (e.g. a
    /// <see cref="FlareDataGridPager{TItem}"/>) below the data.</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>Whether the grid renders its own built-in pager below the table (default true). Set to
    /// false to suppress it and place a <see cref="FlareDataGridPager{TItem}"/> yourself (e.g. in
    /// <see cref="FooterContent"/> or <see cref="ToolbarContent"/>).</summary>
    [Parameter] public bool ShowPager { get; set; } = true;

    /// <summary>Edit mode: None (default), Inline (one row at a time), Batch (several rows), or Cell
    /// (one cell at a time). In Cell mode clicking, pressing F2 or Enter, or typing in an editable cell
    /// renders an editor for that cell only; Enter and Tab commit (and move to the next editable cell),
    /// Escape cancels, and leaving the editor commits. The row edit-actions column is not rendered.</summary>
    [Parameter] public DataGridEditMode EditMode { get; set; } = DataGridEditMode.None;
    /// <summary>Callback fired when a single row is saved (inline edit).</summary>
    [Parameter] public EventCallback<TItem> OnRowSaved { get; set; }
    /// <summary>Callback fired when a single row edit is cancelled.</summary>
    [Parameter] public EventCallback<TItem> OnRowCancelled { get; set; }
    /// <summary>Callback fired when a single cell edit is committed in <see cref="DataGridEditMode.Cell"/>.
    /// The payload carries the row item, column key and edited text; <see cref="GetEditValues"/> also
    /// exposes the buffer while the callback runs.</summary>
    [Parameter] public EventCallback<DataGridCellEdit<TItem>> OnCellSaved { get; set; }
    /// <summary>Callback fired when a single cell edit is cancelled in <see cref="DataGridEditMode.Cell"/>.</summary>
    [Parameter] public EventCallback<DataGridCellEdit<TItem>> OnCellCancelled { get; set; }
    /// <summary>Raised when a data cell is clicked, with the row item, column and click details. Uses the
    /// grid's delegated cell listener, so no per-cell handlers are attached. Materialized rows only
    /// (windowed <see cref="ItemsProvider"/> rows do not reach this callback).</summary>
    [Parameter] public EventCallback<DataGridCellClick<TItem>> OnCellClick { get; set; }
    /// <summary>Callback raised when batch save is requested. The parameter contains all edited items with their edit values.</summary>
    [Parameter] public EventCallback<IReadOnlyDictionary<TItem, IReadOnlyDictionary<string, string>>> OnBatchSave { get; set; }
    /// <summary>Callback raised when batch edit is cancelled.</summary>
    [Parameter] public EventCallback OnBatchCancel { get; set; }
    /// <summary>Optional predicate applied to every row after column filters; rows returning false are hidden.</summary>
    [Parameter] public Func<TItem, bool>? QuickFilter { get; set; }
    /// <summary>Returns extra CSS class string(s) for each data row, given the row item. Use for
    /// row-level conditional formatting (e.g. highlight rows by status).</summary>
    [Parameter] public Func<TItem, string>? RowClassFunc { get; set; }
    /// <summary>Returns an inline style string for each data row, given the row item.</summary>
    [Parameter] public Func<TItem, string>? RowStyleFunc { get; set; }
    /// <summary>Returns the semantic state of each data row. The state is painted through the shared
    /// table row-state tokens and announced to assistive technology; <see cref="TableRowState.None"/>
    /// leaves the row unstyled. <see cref="RowClassFunc"/> and <see cref="RowStyleFunc"/> still apply.</summary>
    [Parameter] public Func<TItem, TableRowState>? RowStateFunc { get; set; }
    /// <summary>Available page-size choices rendered in the pagination row-count selector. When empty the selector is hidden.</summary>
    [Parameter] public IReadOnlyList<int> RowsPerPageOptions { get; set; } = [];
    /// <summary>Aggregate definitions rendered as a footer row (Sum/Count/Average/Min/Max per column).</summary>
    [Parameter] public IReadOnlyList<AggregateDefinition<TItem>>? Aggregates { get; set; }


    /// <summary>Alternating row background ("zebra" striping).</summary>
    [Parameter] public bool Striped { get; set; }
    /// <summary>Highlights the row under the pointer on hover.</summary>
    [Parameter] public bool Hoverable { get; set; }
    /// <summary>Compact row height and cell padding for dense tables.</summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>Size of every control in the grid unless it supplies its own, and the step that selects
    /// the table's own density and typography. Null (the default) keeps each control's own size and
    /// passes an enclosing <see cref="FlareSizeScope"/> through; Md leaves the default table look.</summary>
    [Parameter] public FlareSize? Size { get; set; }
    /// <summary>Draws vertical borders between columns.</summary>
    [Parameter] public bool Bordered { get; set; }
    /// <summary>Stable identity selector for each row, used for row-level state such as an expanded
    /// detail and as the Blazor render key. Left unset (the default), rows are not keyed: a sort or
    /// reorder patches them in place instead of moving them, so the components inside a row are reused
    /// rather than rebuilt. Set it to key the rows by this value; Blazor then moves a row's DOM nodes
    /// with it, at the cost of recreating the components inside the row on every reorder.</summary>
    [Parameter] public Func<TItem, object>? RowKey { get; set; }

    /// <summary>Presentation of the records. <see cref="DataGridPresentation.Table"/> (the default)
    /// keeps the ordinary table; <see cref="DataGridPresentation.Stacked"/> renders each row as a compact
    /// record; <see cref="DataGridPresentation.Auto"/> uses the stacked presentation while the grid's own
    /// width is below <see cref="PresentationBreakpoint"/>.</summary>
    [Parameter] public DataGridPresentation Presentation { get; set; } = DataGridPresentation.Table;

    /// <summary>The width tier at which <see cref="DataGridPresentation.Auto"/> returns to the table.
    /// The grid switches below the tier's lower bound (Sm is 600px by default), measured against the
    /// grid's own width rather than the viewport. Custom viewport breakpoint bounds do not apply.</summary>
    [Parameter] public Breakpoint PresentationBreakpoint { get; set; } = Breakpoint.Sm;

    /// <summary>Controls how column filters are displayed: Simple (text inputs), Menu (dropdowns), or Both.</summary>
    [Parameter] public DataGridFilterMode FilterMode { get; set; } = DataGridFilterMode.Simple;

    /// <summary>Maximum height of a menu filter's value checklist as a CSS length. Null uses the
    /// grid's <c>--flare-datagrid-filter-menu-list-max-height</c>; the user can still resize an open
    /// menu larger.</summary>
    [Parameter] public string? FilterMenuMaxHeight { get; set; }


    /// <summary>Shows a built-in "Columns" button in the toolbar that opens a checklist to show/hide
    /// individual columns. Hidden columns are tracked by their key (<c>Id</c> / SortKey / Title).</summary>
    [Parameter] public bool ShowColumnPicker { get; set; }
    /// <summary>Maximum height of the built-in column picker panel as a CSS length. Null uses the
    /// grid's <c>--flare-datagrid-column-picker-max-height</c>.</summary>
    [Parameter] public string? ColumnPickerMaxHeight { get; set; }
    /// <summary>Overrides the label on the column-picker button (defaults to a localized "Columns").</summary>
    [Parameter] public string? ColumnsButtonLabel { get; set; }
    /// <summary>Controlled set of hidden column keys. When set, the grid reflects this value and reports
    /// changes via <see cref="HiddenColumnsChanged"/>; otherwise the grid manages hiding internally.</summary>
    [Parameter] public IReadOnlyCollection<string>? HiddenColumns { get; set; }
    /// <summary>Raised with the full set of hidden column keys whenever a column is shown or hidden.</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<string>> HiddenColumnsChanged { get; set; }

    /// <summary>When set, the grid persists sort, filter and column state (order, hidden columns,
    /// user-resized widths) to localStorage under this key. State is restored on component init and
    /// saved on every user change. A saved column order keeps a column added after the order was stored
    /// at its declared place before the following column instead of moving it to the end.</summary>
    [Parameter] public string? PersistStateKey { get; set; }

    // Fire on every user change so a host can rebuild an API query or persist layout. When an
    // ItemsProvider is set the grid also re-requests automatically; these are an additional hook.

    /// <summary>Raised when the sort changes, with all active sorts in apply order.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridSort>> OnSortChanged { get; set; }
    /// <summary>Raised when a column filter changes, with the full structured filter model.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridFilter>> OnFilterChanged { get; set; }
    /// <summary>Raised when the group-by keys change (outermost first).</summary>
    [Parameter] public EventCallback<IReadOnlyList<string>> OnGroupChanged { get; set; }
    /// <summary>Raised when the current page index changes.</summary>
    [Parameter] public EventCallback<int> OnPageChanged { get; set; }
    /// <summary>Raised after any sort/filter/group/page/page-size change, with the complete grid state.</summary>
    [Parameter] public EventCallback<DataGridState> OnStateChanged { get; set; }

}
