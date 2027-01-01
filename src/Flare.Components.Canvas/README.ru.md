# Flare.Components.Canvas

Canvas-грид для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare) на Blazor.
Дополнительный пакет, расширяющий `Flare.Components`: плоская таблица, видимые ячейки которой
рисуются на одном canvas для очень больших наборов данных. Параметры, флаги колонок, режимы
фильтрации и редактирования и колбэки повторяют имена `FlareDataGrid`, поэтому грид переносится
сменой разметки колонок на данные.

```sh
dotnet add package Flare.Components.Canvas
```

Подключите `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`), пакет
`Flare.Theme.*` и этот пакет. Подключите оба стиля и зарегистрируйте сервисы пакета рядом с `AddFlare()`:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Canvas/css/canvas-datagrid.css" />
```

```csharp
builder.Services.AddFlare(o => o.DefaultTheme = new MaterialDesign3ExpressiveTheme());
builder.Services.AddFlareCanvas();
```

```razor
<FlareCanvasDataGrid TItem="OrderRow"
                     Items="_rows"
                     ColumnDefinitions="_columns"
                     Height="480px"
                     Dense="true"
                     Striped="true"
                     Hoverable="true"
                     Bordered="true"
                     CellSelection="true"
                     FilterMode="DataGridFilterMode.Menu"
                     EditMode="DataGridEditMode.Cell"
                     TableAriaLabel="Orders" />

@code {
    private List<CanvasGridColumn<OrderRow>> _columns =
    [
        new() { Id = "id", Title = "#", Value = r => r.Id, Type = ColumnDataType.Number, Width = "56px", Frozen = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Customer", Value = r => r.Name, Sortable = true, Filterable = true, Resizable = true, Editable = true, Width = "200px", SetValue = (r, v) => r.Name = v is string s ? s : r.Name },
        new() { Id = "total", Title = "Total", Value = r => r.Total, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Width = "110px" },
    ];
}
```

## Что умеет

- Виртуализация строк и колонок: рендерер запрашивает у .NET только видимый срез и рисует видимые
  ячейки на canvas; DOM держит нативные скроллбары, поля фильтров или значки меню в заголовке,
  типизированные редакторы редактируемой ячейки или строки и вспомогательные элементы поверх
  нарисованных ячеек.
- Сортировка (клик по сортируемому заголовку; Shift добавляет колонку в стек; `SortByAsync`),
  фильтрация строкой фильтров (текст, число, дата и выбор значений) или меню в заголовке
  (`FilterMode="DataGridFilterMode.Menu"` с общим попапом: список значений, операторы и диапазон),
  быстрые фильтры (`QuickFilter` и `ApplyQuickFilter`), ресайз колонок (перетаскивание границы
  заголовка) и выделение диапазона ячеек как в таблицах (`CellSelection`, выключено по умолчанию,
  как в DOM-гриде): протяжка мышью и Shift+клик, Shift+стрелки/Home/End, Escape снимает выделение,
  Ctrl+A выделяет все отфильтрованные ячейки, Ctrl+C копирует текст с табуляцией и HTML-таблицу,
  Ctrl+Shift+C добавляет заголовки колонок, Ctrl+V вставляет (через `OnPaste` либо `SetValue`
  колонки / записываемые свойства-поля). `SelectAllCells` и `CopyCellRangeAsync` делают то же из
  кода. Логические колонки рисуют иконки чекбокса (заполненный primary и контурный, по токенам
  булевой ячейки темы) и редактируются чекбоксом.
- Выбор строк (`SelectionMode`, `SelectedItems` / `SelectedItemsChanged`): Single переключает
  строку по клику; Multiple рисует закрепленную слева колонку чекбоксов с трехпозиционным
  чекбоксом «выбрать все» в заголовке и переключает строки по клику, чекбоксу, Space, Ctrl+A (при
  выключенном выделении ячеек) и снимает выбор по Escape; выбранные строки получают слой
  выбранного состояния темы. `SetRowSelectedAsync`, `SetSelectionAsync`, `SelectAllAsync`,
  `ClearSelectionAsync` и `BeginEditSelectedAsync` управляют выбором и пакетным редактированием
  выбранных строк из кода.
- Общий контекст DataGrid и компоненты-компаньоны: `Context` / `ActiveContext` привязывают грид к
  тому же `DataGridContext<TItem>`, что использует DOM-грид, а `ToolbarContent` / `FooterContent`
  передают контекст каскадом, поэтому `DataGridExport`, `DataGridColumnPicker`,
  `FlareDataGridPager`, `FlareDataGridQuickFilter`, `DataGridFilterBuilder` и
  `FlareDataGridFilterPresets` работают внутри canvas-грида и в любом месте страницы через
  `Context`.
- Клик по ячейке, семантические состояния ячеек и типизированные заголовки: `OnCellClick` отдает
  тот же `DataGridCellClick<TItem>`, что и DOM-грид (элемент строки, ключ и заголовок колонки,
  индексы строки и колонки, число кликов и модификаторы); `CanvasGridColumn.CellState` рисует
  ячейку приглушенной (null) или отключенной (только чтение) по токенам темы; `Subtitle` добавляет
  вторую строку заголовка, `HeaderDisabled` приглушает заголовок. `CanvasGridColumn.IndexedValue`
  получает индекс строки в отображаемом порядке (сквозной через страницы), поэтому колонка номера
  строки остается верной при сортировке, фильтрации и пагинации.
- Видимость и порядок колонок, пагинация, экспорт и персистентность: `HiddenColumns` /
  `ColumnOrder` и `ToggleColumnAsync`, `SetColumnVisibleAsync`, `SetColumnOrderAsync`,
  `MoveColumnAsync` (с перетаскиванием заголовков при `ReorderableColumns`), `PageSize`,
  `RowsPerPageOptions`, `GoToPageAsync`, `SetPageSizeAsync`, `GetExportData` и `PersistStateKey` с
  тем же `DataGridPersistedState`, что пишет DOM-грид, поэтому один ключ можно делить между обоими
  движками.
- Раскладка поддерживает закрепление колонок слева и справа (`Frozen`, `FrozenRight`). `Width`
  принимает пиксели (`"180px"` или число), `rem`, `em`, `ch`, процент ширины грида (`"20%"`) и
  единицы вьюпорта (`vw`/`vh`), рассчитанные по шрифтам темы и ширине области просмотра грида.
- Редактирование типизированными редакторами Flare: `EditMode="DataGridEditMode.Cell"` правит одну
  ячейку (двойной клик, Enter, F2 или печатный символ; Enter/Tab фиксируют и переходят дальше,
  Escape отменяет, уход фокуса фиксирует), `Inline` правит строку целиком с первого двойного клика
  с плавающей панелью сохранения и отмены, `Batch` добавляет строки по двойному клику в
  пакет и сохраняет или отменяет их вместе на панели. Колонки с `Editable` включают построчное
  редактирование даже без `EditMode`, как в DOM-гриде. `SetValue` записывает разобранное значение в
  строку; `OnCellSaved`/`OnCellCancelled`, `OnRowSaved`/`OnRowCancelled`,
  `OnBatchSave`/`OnBatchCancel` и `GetEditValues()` повторяют колбэки DOM-грида, а `BeginEditAsync`,
  `BeginBatchEditAsync`, `SaveBatchEditAsync`, `CancelBatchEditAsync` запускают правку из кода.
  Пока overlay-редактор открыт, canvas скрывает старое содержимое своей ячейки и сохраняет фон
  темы под ней (строки inline и batch также получают фон редактируемой строки DOM-грида), поэтому
  прозрачный или полупрозрачный редактор не показывает старое значение сквозь себя. При прокрутке
  открытый редактор клипуется по видимой области тела и полосе замороженных колонок, поэтому
  сохраняет фокус и введенное значение вместо коммита, а при возврате прокрутки снова видим.
- Вид берется из активной темы, а не из рендерера: скрытый probe носит настоящие классы
  `FlareDataGrid` с модификаторами, а canvas рисует вычисленные стили этого probe. Все токены
  `--flare-datagrid-*`, табличные и семантические, которые читает DOM-грид, работают и здесь,
  включая смену темы и пользовательские переопределения токенов. Редакторы и меню фильтров -
  компоненты Flare, поэтому оформлены теми же токенами.
- Клавиатурная навигация (стрелки, Page Up/Down, Home/End, Ctrl+A, Ctrl+C, Space переключает
  строку, Escape снимает выбор) и зеркало активной ячейки через `aria-activedescendant` делают
  грид доступным без указателя.

## Отличия от FlareDataGrid

- Колонки задаются данными (`CanvasGridColumn<TItem>`): нет шаблонов ячеек, заголовков и
  редакторов, а `Width` принимает перечисленные выше длины CSS, но не произвольные выражения
  (`calc()`, `minmax()`). Вторая строка заголовка - обычный текст (`Subtitle`), а акцент ячейки
  задается семантическим `CanvasGridCellState` (приглушенная, отключенная), а не CSS-классами или
  inline-стилями.
- Нет серверных провайдеров, группировки, бэндов, дерева, detail-строк, pinned-строк, агрегатов и
  stacked-презентации; текст быстрого фильтра и дерево расширенных фильтров не входят в
  сохраняемое состояние (как и в DOM-гриде).
- Колонка чекбоксов режима Multiple закреплена слева, прокручиваемые колонки уходят под нее; в
  DOM-гриде колонка выбора прокручивается вместе с колонками. Выбор строк отмечается только на
  canvas, поэтому в DOM нет атрибута `aria-selected` для каждой строки.
- Вставка из буфера пишет через `SetValue` или записываемое публичное свойство/поле с именем ключа
  колонки либо вызывает `OnPaste`; истории отмены нет.
- Строки однострочные, высотой из токена темы; перенос текста не измеряется.
- Редактирование разбирает значения по типу колонки в текущей или инвариантной культуре; пустой
  текст становится null для строковых и nullable-значений. В построчном и пакетном режимах
  `SetValue` записывает разобранные значения до колбэка, а колбэк по-прежнему получает
  отредактированный текст через `GetEditValues()` или снимок пакета.
- Раскладка слева направо; RTL пока не поддерживается.
- Длина прокрутки задается реальной высотой элемента, поэтому максимальная высота элемента в
  браузере ограничивает число достижимых строк (сотни тысяч при плотной высоте строки).
- Грид рисуется на клиенте после первого рендера; статический SSR отдает пустую оболочку.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
