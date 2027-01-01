# Flare.Components.Gantt

Лента времени для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare): дерево задач, люди,
переговорные или станки на одной оси времени. Пакет-дополнение к `Flare.Components`.

```sh
dotnet add package Flare.Components.Gantt
```

## Подключение

```csharp
builder.Services.AddFlare();
builder.Services.AddFlareGantt();
```

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Gantt/css/gantt.css" />
```

Нужны `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и тема `Flare.Theme.*`. Лента берет вид из семантических токенов темы `--flare-*`; самой теме ничего для Gantt
задавать не нужно.

## Граница

- **Рисует и сообщает, но не считает предметную область.** Емкость, перегрузку, риски и расписание считает
  приложение и передает готовые даты, значения и статусы.
- **Не меняет данные приложения.** Любое действие пользователя приходит отменяемым событием с предложенными
  положениями; применяет их приложение.
- **Встроенные расчеты** - только геометрия графа (`GanttGraph`): каскад последователей, критический путь, проверка
  циклов; плюс свертка сводных полос (`GanttRollup`).

## Модель

| Тип | Что это |
| --- | --- |
| `GanttSpan` | Полуинтервал [Start, End). `Day`, `FromDays(первый, последний)` для целых дней, `FromOffsets(..., зона)` для моментов. |
| `GanttScale` | Шаг оси: Hour, Day, Week, Month, Quarter, Year. |
| `GanttSegment(Kind, Span, Label?)` | Часть полосы: работа, ожидание, стадия. |
| `GanttMarker(Kind, At, RowKey?, Label?)` | Точка во времени: веха, срок, сегодня. Без `RowKey` - на всю высоту. |
| `GanttRegion(Kind, Span, RowKey?, Label?)` | Подсвеченный диапазон: спринт, отпуск, ТО. |
| `GanttCell(RowKey, Span, Kind, Text?, Title?)` | Значение строки на отрезке оси со статусом: часы в день, занятость. |
| `GanttLink(FromKey, ToKey, Type, Lag, Kind?)` | Связь FS / SS / FF / SF с лагом. |
| `GanttChange(ItemKey, Span, RowKey?)` | Новое положение элемента; так же задаются предложения (`Suggested`). |

Строки и элементы - **ваши собственные типы** с селекторами, оберток нет. **Kind** - строка-ключ: она выводится в
класс `flare-gantt--kind-{kind}` и атрибут `data-kind`.

## Компоненты

- `FlareGantt` - общая ось: `Range`, `Scale`, `UnitWidth`, `RowHeight`, `BarInset`, `SideWidth`, `Culture`,
  `NonWorking`, общие `Markers` и `Regions`, `SelectedKey`/`SelectedKeyChanged`, `Compact`, `Corner`,
  `FillWidth`, `Virtual` (рисует только строки и колонки рядом с видимой частью), `Endless` + `@bind-Range`,
  `ResizableSide` + `SideWidthChanged` (край колонки - `FlareSplitter`), `Height`,
  `ResizablePanels` + `PanelSizes`/`PanelSizesChanged`, `ScrollTo(момент)`.
- `FlareGanttPanel<TRow, TItem>` - одна проекция. Панели на одной оси делят шкалу, прокрутку и выбор по ключу
  элемента. Строки (`Rows`, `RowKey`, `RowChildren`, `RowHeader`, `RowClass`), элементы (`Items`, `ItemKey`, `ItemRow`,
  `ItemSpan`, `ItemKind`, `ItemSegments`, `ItemProgress`, `ItemLabel`, `ItemTemplate`, `ItemTooltip`, `OnItemClick`),
  слои (`Cells`, `Regions`, `Markers`, `Links`, `ShowCriticalPath`, `Suggested`, `RollupParents`), редактирование
  (`Editable`, `ScheduleMode`, `AllowRowChange`, `ItemCover`, `NewLinkType`, `OnChange`, `OnLinkCreate`,
  `OnLinkRejected`, `DropGroup`, `ItemDropGroup`), размер панели (`PanelKey`, `MinHeight`, `MaxHeight`).
- `FlareGanttLegend` - легенда, образцы которой - те же элементы, что рисует график.

### Регулируемые панели

При `ResizablePanels="true"` и заданной `Height` панели делят высоту графика вместо высоты по содержимому: каждая
панель прокручивает строки вертикально в собственном scrollport, все панели делят горизонтальную прокрутку и ось
времени, а вертикальный `FlareSplitter` между соседними панелями меняет высоту обоих соседей мышью или клавиатурой
в пределах их `MinHeight`/`MaxHeight` (пиксели; минимум по умолчанию - две строки). `PanelSizes` хранит доли высоты
с ключами по `PanelKey` (по `0.5`, если не задано; двусторонняя привязка с `PanelSizesChanged`); панели без записи
делят остаток поровну, панели можно добавлять и удалять на ходу. Шапка, прилипающая колонка заголовков строк и
виртуализация работают в каждой панели; горизонтальная прокрутка, сдвиг шапки и Alt+колесо синхронизированы между
панелями. Раскладка по умолчанию с выключенным флагом не меняется.

## Взаимодействие

- **Указатель:** перетаскивание полосы (время и строка), растяжение за края, связь - перетаскиванием точки на конце
  полосы на другую полосу. Предпросмотр рисует браузер, в .NET один вызов в конце жеста. Escape отменяет.
- **Клавиатура:** Ctrl+стрелки влево/вправо - сдвиг, Ctrl+Shift+влево/вправо - конец, Ctrl+вверх/вниз - строка
  (фокус остается на полосе), Enter/Space - выбор, L - начать связь, Enter или клик по цели - создать, Escape -
  отменить. Сообщения идут в `aria-live`.
- **Внешнее перетаскивание:** при `DropGroup` каждая строка - одна `FlareDropZone`; шаг оси под указателем дает
  `await gantt.ResolveDrop(e.TargetId)`. `ItemDropGroup` делает зонами сами полосы (`GanttItemDropTarget`).

## Оформление и тексты

- Все переменные `--flare-gantt-*` используют базовые семантические токены в месте использования.
  Теме не нужны специальные значения Gantt. Передайте
  `new GanttTokens { BarBg = "..." }.FlattenTokens()` в `IThemeService.SetCustomTokens` или
  `DesignTokens.Extended` (пространство расширения `Flare.Theming`). Переопределения наследуются и могут
  задаваться на родительском элементе. На классе Kind можно изменить один вид:

```css
.flare-gantt--kind-waiting {
    --flare-gantt-bar-bg: transparent;
    --flare-gantt-bar-border: var(--flare-color-error);
}
```

- Свои классы на отдельный бар, ячейку, регион или маркер добавляют `ItemClass`, `CellClass`,
  `RegionClass` и `MarkerClass` у панели. Класс выводится рядом со структурными и kind-классами, поэтому
  переопределения `--flare-gantt-*` можно привязать к нему, не опираясь на классы элементов пакета.
  `ItemClass` вызывается для баров с элементом, включая suggested-призраки с исходным элементом;
  summary-бары используют `SummaryKind`.

- Подписи, сообщения о зависимостях и объявления берутся из EN/RU ресурсов через `GanttStrings` и
  `CultureInfo.CurrentUICulture`, как в остальных компонентах Flare. Для неподдерживаемых языков используется
  английский. `Culture` графика независимо управляет датами и шкалой. `GanttStrings.Describe` форматирует
  сообщения проверки зависимостей. Прежние `Texts`, `EffectiveTexts` и `GanttTexts` удалены.

## Переход с инкубатора Alva

Пакет вырос в репозитории Alva. Отличия от той копии: обязателен `AddFlareGantt()`; тексты используют
текущую UI-культуру приложения; колонку шапок меняет `FlareSplitter` (кнопок «уже/шире/сброс»
больше нет, сброс - Home или двойной щелчок, `SideWidthChanged` сообщает пиксели); уход указателя с графика больше
не отменяет перетаскивание (отменяет Escape); настройки оформления наследуются от темы,
а базовые значения используются в каждом месте обращения к токену.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
