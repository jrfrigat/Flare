# Flare.Components.LikeC4

Просмотрщик архитектуры LikeC4 для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare): разбирает
LikeC4 DSL, раскладывает архитектурную карту и рисует ее с масштабом, уровнями детализации, видами, сценариями,
фокусом, легендой и панелью деталей. Пакет-дополнение к `Flare.Components`.

```sh
dotnet add package Flare.Components.LikeC4
```

## Подключение

```csharp
builder.Services.AddFlare();
builder.Services.AddFlareLikeC4();
```

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.LikeC4/css/likec4.css" />
```

```razor
<FlareLikeC4 Source="@likeC4Source" ViewIdChanged="OnViewChanged" SelectionChanged="OnSelectionChanged" />
```

Нужны `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и тема `Flare.Theme.*`.
Просмотрщик читает семантические токены `--flare-*`, а каждое переопределение
`--flare-likec4-*` наследует их в месте использования; самой теме ничего для LikeC4 задавать не нужно.

## Возможности

- **Разбор LikeC4 DSL** (`specification`, `model`, `views`, `dynamic view`, метки, метаданные, заметки) через
  `LikeC4Parser.Parse` / `TryParse` или готовая модель через `Model`.
- **Фиксированная детерминированная раскладка**: вложенные контейнеры, слои по связям или сетка, маршруты связей
  со стрелками и подписями по центру. Картинка не перестраивается при панораме и масштабе.
- **Панорама и масштаб**: колесо вокруг указателя, перетаскивание фона, pinch, `Fit`, двойной клик по элементу
  для его связей, клавиши `1`-`9` (уровни детализации), `+` `-`, `F`, `Esc`, `[` `]` (сценарии).
- **Перетаскивание**: тяните узел за заголовок, чтобы изменить его положение на карте; контейнер перемещается
  вместе с содержимым, связи и границы сцены пересчитываются, а позиции сохраняются при смене вида, сценария и
  фокуса до смены модели. Жест работает через общие `FlareDragContext` / `FlareDropZone` Flare.
- **Уровни приближения задает приложение**: `ZoomLevels` принимает произвольное число `LikeC4ZoomLevel` (`Id`,
  `Title`, `MinZoom`, `MaxDepth`, `TargetZoom`, `Compact`, `ShowEdgeLabels`). Без него просмотрщик использует
  четыре уровня по умолчанию (обзор, контейнеры, компоненты, детали), локализуемые при отрисовке. Узлы, связи и
  подписи глубже `MaxDepth` скрываются на этом уровне, `Compact` скрывает summary и метки узлов, а
  `ShowEdgeLabels` включает подписи связей. Узел на собственном уровне показывает крупный заголовок по центру.
  Связи со скрытыми концами агрегируются на видимые контейнеры (`Тип xN`).
- **Виды и фильтры по тегам**: `include *`, явные include/exclude-шаблоны, теги `#tag`, скоуп-виды
  (`view name of element`) сохраняют предков, чтобы элементы не теряли свои контейнеры.
- **Проекция связей объекта**: `FocusId` / `FocusIdChanged` и `SetFocusAsync`, `FocusBackAsync`,
  `ClearFocusAsync` показывают выбранный элемент, его непосредственных соседей и связи с ним, с историей
  «Назад» и переходами по связям.
- **Сценарии** (dynamic view): выбор в тулбаре или `[` `]`, подсветка шагов анимированным пунктиром, подписи и
  заметки шагов в панели.
- **Легенда и панель деталей**: легенда строится по видам элементов и связей на сцене; панель показывает
  технологию, summary, абзацы и списки описания, метки, метаданные, столбцы и переходы по связям для
  элементов, связей и сценариев.
- **Живая локализация**: `FlareLocalizedComponentBase` + `IStringLocalizer<LikeC4Strings>` с английскими и
  русскими ресурсами; смонтированные подписи обновляются при смене культуры, а приложение может переопределять
  отдельные ключи.

## Модель

| Тип | Что это |
| --- | --- |
| `LikeC4Model` | `Specification`, корневые `Elements`, `Relationships`, `Views`, `DynamicViews`; `FindElement(id)`. |
| `LikeC4Specification` | Объявленные виды элементов, связей и тегов со стилевыми подсказками. |
| `LikeC4Element` | `Id`, `Kind`, `Title`, `Technology`, `Summary`, `Description`, `Tags`, `Metadata`, `Children`. |
| `LikeC4Relationship` | `From`, `To`, `Kind`, `Label`, `Description`, `Tags`. |
| `LikeC4View` | `Id`, `Title`, `Description`, `Of`, `IncludeAll`, `Include`, `Exclude`. |
| `LikeC4DynamicView` | `Id`, `Title`, `Description`, `Steps` (`From`, `To`, `Label`, `Notes`). |
| `LikeC4ZoomLevel` | `Id`, `Title`, `MinZoom`, `MaxDepth`, `TargetZoom`, `Compact`, `ShowEdgeLabels`. |
| `LikeC4Selection` | `Kind` (`None`, `Element`, `Relationship`, `DynamicStep`), `Id`, `Index`. |

## Компонент

Параметры `FlareLikeC4`: `Source`, `Model`, `ViewId`/`ViewIdChanged`, `FlowId`/`FlowIdChanged`,
`FocusId`/`FocusIdChanged`, `Selection`/`SelectionChanged`, `ShowLegend`, `ShowDetails`, `ShowToolbar`,
`AriaLabel`, `EmptyText`, `ZoomLevels`, `ZoomChanged`, а также унаследованные `Class`, `Style` и дополнительные
атрибуты. Методы: `FitAsync`, `FocusAsync`, `SetViewAsync`, `SetFlowAsync`, `SetFocusAsync`, `FocusBackAsync`,
`ClearFocusAsync`, `SelectAsync`.

## Вид и тексты

Все визуальные значения вынесены в `LikeC4Tokens` (`--flare-likec4-*`): поверхности, границы, радиусы, отступы,
размеры типографики, прозрачности, пунктир, движение и семантическая палитра тонов. Большинство значений
по умолчанию построены из базовых токенов темы; несколько структурных значений заданы литералами там, где
базовой шкалы нет (text-transform, прозрачность связей). Переопределения применяются через
`CssVarMap.FlattenTokens`:

```csharp
var tokens = new LikeC4Tokens { Radius = Var(Css.Tokens.Shape.ExtraLarge) }.FlattenTokens();
```

Стилевые подсказки из DSL (тон, форма, граница, линия, размер) выводятся атрибутами `data-*` поверх семантических
ролей; все классы живут в `Flare.Css.Classes.LikeC4`.

MIT.
