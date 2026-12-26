# Flare.Components.Canvas

Canvas-грид для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare) на Blazor.
Дополнительный пакет, расширяющий `Flare.Components`: плоская таблица, видимые ячейки которой
рисуются на одном canvas для очень больших наборов данных.

```sh
dotnet add package Flare.Components.Canvas
```

Подключите `Flare.Components`, пакет `Flare.Theme.*` и этот пакет. Подключите оба стиля и
зарегистрируйте сервисы пакета рядом с `AddFlare()`:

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
                     Columns="_columns"
                     Height="480px"
                     Dense="true"
                     Striped="true"
                     Hoverable="true"
                     Bordered="true"
                     AriaLabel="Orders" />

@code {
    private List<CanvasGridColumn<OrderRow>> _columns =
    [
        new() { Id = "id", Title = "#", Value = r => r.Id, Type = ColumnDataType.Number, Width = 56, Frozen = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Customer", Value = r => r.Name, Sortable = true, Filterable = true, Resizable = true, Editable = true, Width = 200, SetValue = (r, v) => r.Name = v is string s ? s : r.Name },
        new() { Id = "total", Title = "Total", Value = r => r.Total, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Width = 110 },
    ];
}
```

## Что умеет

- Виртуализация строк и колонок: рендерер запрашивает у .NET только видимый срез и рисует видимые
  ячейки на canvas; DOM держит нативные скроллбары, поля фильтров и одно поле редактора.
- Сортировка (клик по сортируемому заголовку; Shift добавляет колонку в стек), фильтрация по
  колонкам (поле под заголовком: текст, число или дата), ресайз колонок (перетаскивание границы
  заголовка), редактирование ячейки (двойной клик, Enter или F2; одно поле поверх ячейки; Enter/Tab
  фиксируют, Escape отменяет) и выделение диапазона ячеек с копированием по Ctrl+C в виде текста с
  табуляцией и HTML-таблицы.
- Вид берется из активной темы, а не из рендерера: скрытый probe носит настоящие классы
  `FlareDataGrid` с модификаторами, а canvas рисует вычисленные стили этого probe. Все токены
  `--flare-datagrid-*`, табличные и семантические, которые читает DOM-грид, работают и здесь,
  включая смену темы и пользовательские переопределения токенов.
- Клавиатурная навигация (стрелки, Page Up/Down, Home/End, Ctrl+A, Ctrl+C) и зеркало активной
  ячейки через `aria-activedescendant` делают грид доступным без указателя.

## Ограничения первой версии

- Только плоские таблицы: без шаблонов ячеек и заголовков, группировки, бэндов, дерева,
  detail-строк, pinned-строк, агрегатов, stacked-презентации, перестановки колонок и экспорта.
- Строки однострочные, высотой из токена темы; перенос текста не измеряется.
- Копируются отображаемые значения; логические значения показываются текстом, а не иконкой
  чекбокса.
- Редактор - одно текстовое поле поверх ячейки. Числа и даты разбираются по типу значения колонки
  в текущей или инвариантной культуре; пустой текст для нестроковых значений становится null.
- Раскладка слева направо; RTL пока не поддерживается.
- Длина прокрутки задается реальной высотой элемента, поэтому максимальная высота элемента в
  браузере ограничивает число достижимых строк (сотни тысяч при плотной высоте строки).
- Грид рисуется на клиенте после первого рендера; статический SSR отдает пустую оболочку.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
