# Flare для ИИ-агентов

> [English version ->](../en/ai-agents.md) - [Начало работы](getting-started.md) - [API Reference](../api/README.md)

Компактный, насыщенный справочник для LLM-агентов, генерирующих код Blazor с **Flare**.
Прочитайте один раз - и сможете писать корректную разметку Flare без догадок. Точные имена и типы
параметров любого компонента смотрите в сгенерированном [API Reference](../api/README.md): по одной
markdown-странице на компонент в [docs/api/components](../api/components) и на enum в [docs/api/enums](../api/enums).

---

## 1. Что такое Flare

- UI-библиотека для **.NET 8 / 9 / 10 / 11 Blazor** (приоритет net11). Работает и в Blazor WebAssembly, и в Blazor Server.
- **230+ компонентов** во всей библиотеке (180+ в базовом пакете `Flare.Components`; большинство с префиксом `Flare*`, плюс несколько помощников DataGrid и Query, например `DataGridColumnPicker` и `QueryConditionEditor`).
- **Темизация на токенах - дизайн-система в ваших руках.** Компоненты не содержат вшитых стилей; каждый
  цвет, форма, размер и анимация берутся из темы через единый API семантических токенов. Семь готовых
  дизайн-систем (Material Design 3 Expressive, MD3, MD2, Fluent UI 2, Aero, Liquid Glass, Visual Studio 2026)
  поставляются как независимые, необязательные пакеты - используйте готовую или создайте свою с нуля. CSS
  темы писать не нужно.
- **Варианты/размеры/формы компонентов - это enum'ы**, а не строки (например `Variant="ButtonVariant.Filled"`).

---

## 2. Главные правила (прочитать первыми)

1. **Большинство компонентов начинается с `Flare`** (`FlareButton`, `FlareDataGrid`); несколько помощников
   DataGrid и Query без префикса (`DataGridColumnPicker`, `QueryConditionEditor`). Кнопка-иконка - это
   `FlareIconButton`; `FlareButton` принимает содержимое иконки через фрагменты `LeadingIcon`/`TrailingIcon`.
   Если не уверены, что компонент существует, проверьте каталог в разделе 9.
2. **Двусторонняя привязка - через `@bind-Value`** (стандарт Blazor). Только чтение - `Value="..."`.
3. **Варианты - это enum'ы.** Используйте `ButtonVariant.Filled`, `TypographyScale.HeadlineMedium`,
   `SnackbarSeverity.Success` и т.д. Не передавайте строку там, где ожидается enum.
4. **Не пишите свой CSS для раскладки/отступов/цвета.** Используйте компоненты Flare, компоненты
   раскладки (`FlareStack`, `FlareGrid`, `FlareSpacer`) и систему токенов. `Style`/`Class` допустимы
   для точечных правок, но предпочитайте токены.
5. **Оборачивайте приложение в `<FlareThemeProvider>`** и регистрируйте хотя бы одну тему в DI, иначе
   ничего не отрисуется правильно.
6. **Сервисам оверлеев нужен их провайдер**, размещенный один раз в layout: `<FlareDialogProvider />`,
   `<FlareSnackbarProvider />`, `<FlareMessageBoxProvider />`.
7. **Формы используют `EditForm`/`EditContext` из Blazor** - поля Flare работают с
   `DataAnnotationsValidator` из коробки.

---

## 3. Установка

```sh
# Ядро (тянет Flare.Components (+ кольца Abstractions/Theming/Infrastructure), 180+ компонентов):
dotnet add package Flare.Blazor

# Тема - подключите preset-пакет ниже или создайте свою (docs/ru/theme-creation-guide.md):
dotnet add package Flare.Theme.MaterialDesign3Expressive
# другие: Flare.Theme.FluentUI2, Flare.Theme.Aero, Flare.Theme.LiquidGlass, Flare.Theme.VisualStudio
```

Тяжелые опциональные компоненты - в своих пакетах, подключайте только нужное:

| Пакет | Компонент |
| :-- | :-- |
| `Flare.Components.Barcode` | `FlareBarcode` |
| `Flare.Components.Canvas` | `FlareCanvasDataGrid` |
| `Flare.Components.Carousel` | `FlareCarousel` |
| `Flare.Components.Gantt` | `FlareGantt` |
| `Flare.Components.IDE` | оболочка IDE (`FlareDockWorkspace`, ribbon, панели инструментов, ...) |
| `Flare.Components.Kanban` | `FlareKanban` |
| `Flare.Components.LikeC4` | `FlareLikeC4` |
| `Flare.Components.Media` | `FlareVideoPlayer` |
| `Flare.Components.QrCode` | `FlareQrCode` |
| `Flare.Components.Query` | `FlareQueryBuilder` |
| `Flare.Components.RichTextEditor` | `FlareRichTextEditor` |
| `Flare.Components.Scheduler` | `FlareScheduler` |
| `Flare.Components.Scheduler.Ical` | локальный адаптер RFC 5545-повторений для `FlareScheduler` |
| `Flare.Components.Transfer` | `FlareTransfer` |

---

## 4. Настройка проекта (сделать все четыре пункта)

**a) DI - `Program.cs`:**
```csharp
using Flare.Extensions;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign3.Tokens;   // Md3Palettes
using Flare.Theme.FluentUI2;

builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3ExpressiveTheme();        // активная дизайн-система
    opts.DefaultPalette = Md3Palettes.Violet;    // базовая палитра
    opts.DefaultMode    = ThemeMode.Auto;        // Light | Dark | Auto
});

// Регистрируем дополнительные темы, доступные в рантайме:
builder.Services.AddFlareTheme(new FluentUI2Theme());
```
`AddFlare` также регистрирует `IDialogService`, `ISnackbarService` и `IMessageBoxService` -
отдельная регистрация не нужна. Другие точки входа: `AddFlareTheme`, `AddFlarePalette`, `AddFlareIde`,
`AddFlareVersionCheck`.

**b) Стили - `index.html` (WASM) или `App.razor`/`_Host.cshtml` (Server), в `<head>`:**
```html
<script src="_content/Flare.Components/js/flare-bootstrap.js"
        data-default-theme="md3-expressive" data-default-palette="md3-violet"></script>
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
```
CSS темы (шрифты, базовые токены) подключается автоматически через `FlareThemeProvider`; вручную не добавляйте,
если приложение не задает `Stylesheets="ThemeStylesheets.Manual"` - см. [Начало работы](getting-started.md).
Иконки - это inline-SVG (иконочный шрифт подключать не нужно).

**c) Импорты - `_Imports.razor`:**
```razor
@using Flare.Components
@using Flare.Abstractions
@using Flare.Abstractions.Tokens
```

**d) Провайдер темы - оборачиваем роутер в `App.razor`:**
```razor
<FlareThemeProvider>
    <Router AppAssembly="@typeof(App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
        </Found>
    </Router>
</FlareThemeProvider>
```
Авто-темная тема следует за ОС по умолчанию; отключается через `RespectSystemColorScheme="false"`.

---

## 5. Базовые паттерны

**Текст и типографика:**
```razor
<FlareText Typo="TypographyScale.HeadlineMedium">Заголовок</FlareText>
<FlareText Typo="TypographyScale.BodyMedium">Основной текст.</FlareText>
```

**Кнопки:**
```razor
<FlareButton Variant="ButtonVariant.Filled" OnClick="Save">Сохранить</FlareButton>
<FlareButton Variant="ButtonVariant.Outlined">
    <LeadingIcon><FlareIconView Value="@FlareIcons.Delete" /></LeadingIcon>
    Удалить
</FlareButton>
<FlareIconButton Icon="@FlareIcons.Search" AriaLabel="Поиск" />
<FlareButton Type="ButtonType.Submit" Variant="ButtonVariant.Filled">Отправить</FlareButton>
```

**Иконки** - это полиморфный тип `FlareIcon` (record). Преобразования строки в иконку нет: передавайте
типизированный член - например `Icon="@FlareIcons.Search"` у `FlareIconButton` или запись каталога
провайдера `Icon="@MaterialDesign3Icons.Regular.Delete"` - либо рисуйте отдельно через
`<FlareIconView Value="@FlareIcons.Home" />`. `FlareButton` принимает содержимое иконки через
`RenderFragment`-слоты `LeadingIcon`/`TrailingIcon` (см. пример кнопок выше). Встроенный набор - inline-SVG,
без иконочного шрифта. См. `docs/ru/icons.md`.

**Двусторонняя привязка:**
```razor
<FlareTextField @bind-Value="_name" Label="Имя" />
<FlareSelect @bind-Value="_role" Label="Роль" Items="_roles" />
<FlareCheckbox @bind-Value="_agree">Согласен</FlareCheckbox>
```

---

## 6. Сервисы

```razor
@inject IDialogService Dialog
@inject ISnackbarService Snackbar
@inject IThemeService ThemeService

@code {
    private async Task Delete()
    {
        var ok = await Dialog.ConfirmAsync("Удалить запись", "Действие необратимо.", "Удалить", "Отмена");
        if (ok == true)
            Snackbar.Show("Запись удалена", SnackbarSeverity.Success);
    }

    // Переключение темы:
    private Task UseNext() =>
        ThemeService.SetThemeAsync(ThemeService.Themes.First().Id);
}
```
`IThemeService` предоставляет `CurrentTheme`, `Themes` и `SetThemeAsync(id)`. Помните: провайдеры
(`<FlareDialogProvider/>`, `<FlareSnackbarProvider/>`, `<FlareMessageBoxProvider/>`) должны быть один
раз в layout.

---

## 7. Формы и валидация

```razor
<EditForm Model="_model" OnValidSubmit="Submit">
    <DataAnnotationsValidator />

    <FlareTextField @bind-Value="_model.Name" Label="Имя" />
    <FlareTextField @bind-Value="_model.Email" Label="Email" />
    <FlareSelect @bind-Value="_model.Role" Label="Роль" Items="_roles" />

    <FlareButton Type="ButtonType.Submit" Variant="ButtonVariant.Filled">Отправить</FlareButton>
</EditForm>
```
Сообщения валидации рендерятся на поле Flare автоматически через общий `EditContext`.

---

## 8. Таблица данных (самый частый компонент)

```razor
<FlareDataGrid Items="_people" PageSize="10">
    <FlareColumn Field="@(p => p.Name)" Title="Имя" Sortable="true" Filterable="true" />
    <FlareColumn Field="@(p => p.Age)" Title="Возраст" Align="ColumnAlign.End" Sortable="true" />
    <FlareColumn Field="@(p => p.Email)" Title="Email" Filterable="true" />
</FlareDataGrid>
```
Таблица поддерживает сортировку (в т.ч. много-колоночную), фильтрацию, пагинацию, группировку,
inline/batch-редактирование, выделение, переупорядочивание/изменение размера/видимости колонок,
виртуализацию и бандлы колонок. Полный набор параметров - в сгенерированных спецификациях:
[FlareDataGrid](../api/components/flare-components-flaredatagrid.md) /
[FlareColumn](../api/components/flare-components-flarecolumn.md).

---

## 9. Каталог компонентов

Реальные имена всех компонентов (параметры каждого - в [API Reference](../api/README.md)):

**Поля ввода и формы:** `FlareTextField`, `FlareTextArea`, `FlareNumericField`, `FlarePasswordField`,
`FlareMaskedField`, `FlareOtpField`, `FlareTagField`, `FlareSelect`, `FlareMultiSelect`,
`FlareCombobox`, `FlareCheckbox`, `FlareSwitch`, `FlareRadio`, `FlareRadioGroup`,
`FlareSlider`, `FlareRating`, `FlareDatePicker`, `FlareDateRangePicker`, `FlareTimePicker`,
`FlareDateTimePicker`, `FlareTimeSpanPicker`, `FlareCalendar`, `FlareClockDial`, `FlareColorPicker`,
`FlareZone`, `FlareFileUploadZone`,
`FlareFileUploadButton`, `FlareSignaturePad`, `FlareField`, `FlareFormField`, `FlareForm`, `FlareFormBuilder`,
`FlareValidationSummary`.

**Кнопки и действия:** `FlareButton`, `FlareButtonGroup`, `FlareSplitButton`, `FlareToggleButton`,
`FlareToggleGroup`, `FlareIconButton`, `FlareFloatingActionButton`, `FlareFloatingActionMenu`,
`FlareFloatingActionMenuItem`,
`FlareShortcuts`, `FlareShortcutEntry`, `FlareClipboard`.

**Отображение данных:** `FlareDataGrid` (+ `FlareColumn`, `FlareColumnBand`, `FlareColumnRow`,
`FlareDataGridPager`, `FlareDataGridQuickFilter`, `FlareDataGridFilterPresets`), `FlareTable`,
`FlareList`, `FlareListItem`, `FlareVirtualList`, `FlareTreeView`, `FlareDataTree`, `FlareTreeItem`,
`FlareTimeline`, `FlareTimelineItem`, `FlareChart`, `FlarePagination`, `FlareCard` (+ `FlareCardHeader`,
`FlareCardContent`, `FlareCardActions`, `FlareCardFooter`, `FlareCardMedia`), `FlarePaper`, `FlareBadge`,
`FlareChip`, `FlareChipGroup`, `FlareAvatar`, `FlareAvatarGroup`, `FlareSkeleton`, `FlareEmptyState`,
`FlareHighlighter`, `FlareImage`, `FlareIconView`, `FlarePropertyGrid`, `FlarePropertyGridItem`,
`FlareDescriptionList`, `FlareDescriptionItem`, `FlareGauge`, `FlareMeter`, `FlareMeterSegment`, `FlareStat`, `FlarePageHeader`.

**Навигация:** `FlareAppBar`, `FlareNavMenu`, `FlareNavLink`, `FlareNavGroup`, `FlareTabs`, `FlareTab`,
`FlareStepper`, `FlareStep`, `FlareBreadcrumb`, `FlareMenu`, `FlareMenuItem`, `FlareMenuGroup`,
`FlareSubMenu`, `FlareMenuBar`, `FlareToolbar`, `FlareLink`, `FlareOnThisPage`, `FlareTableOfContents`,
`FlareTocLink`, `FlareBackstage`, `FlareBackstageItem`, `FlareBottomNav`, `FlareBottomNavItem`,
`FlareNavigationGuard`.

**Оверлеи и обратная связь:** `FlareDialog`, `FlareDialogProvider`, `FlareConfirmDialogProvider`,
`FlareSnackbarProvider`, `FlareMessageBoxProvider`, `FlareTooltip`, `FlarePopover`, `FlareOverlay`,
`FlareDrawer`, `FlareProgressLinear`, `FlareProgressCircular`, `FlareAlert`, `FlareBusy`.

**Раскладка и структура:** `FlareLayout` (+ `FlareLayoutAppBar`, `FlareLayoutContent`, `FlareLayoutDrawer`),
`FlareContainer`, `FlareGrid`, `FlareCol`, `FlareStack`, `FlareSpacer`, `FlareDivider`, `FlareSplitter`,
`FlareSplitPane`, `FlareResizable`, `FlareAccordion`, `FlareAccordionPanel`, `FlareScrollTop`, `FlareInfiniteScroll`,
`FlareLazy`, `FlareMediaQuery`, `FlareHidden`, `FlareCollapse`, `FlarePullToRefresh`.

**Контент:** `FlareText`, `FlareCode`, `FlareMarkdown`, `FlareCodeBlock`.

**Темизация:** `FlareThemeProvider`, `FlareThemeScope`, `FlareColorModeToggle`, `FlareColorCustomizer`.

**Office/IDE-оболочка (`Flare.Components.IDE`):** `FlareDockWorkspace`, `FlareBackstage`, `FlareBackstageItem`,
`FlareCaptionButton`, `FlareEditorBreadcrumbBar`, `FlareEditorBreadcrumbSegment`, `FlareMenuBar`,
`FlareToolbar`, `FlareQuickAccessToolbar`, `FlareStatusBar`, `FlareToolPanel`,
`FlarePropertyGrid`, `FlarePropertyGridItem`, `FlareDiagnosticList`, `FlareShortcutEditor`, `FlareFormulaBar`,
`FlareRibbon` (+ `FlareRibbonTab`, `FlareRibbonGroup`, `FlareRibbonButton`, `FlareRibbonDropdown`,
`FlareRibbonSeparator`).

**Перетаскивание:** `FlareDragContext`, `FlareDraggable`, `FlareDropZone`. Элементы дерева подключаются к
объемлющему контексту через `FlareTreeView.ExternalDrag` / `ExternalDragGroup` (указателем и, при
`KeyboardReorder` контекста, с клавиатуры через Alt+ArrowUp/Down), а drop указателем передает `ClientX` / `ClientY`.

**Отдельные пакеты:** `FlareKanban`, `FlareVideoPlayer`, `FlareRichTextEditor`, `FlareCarousel`,
`FlareLikeC4`, `FlareTransfer`, `FlareQrCode`, `FlareBarcode`, `FlareQueryBuilder`, `FlareQueryEditor`.

---

## 10. Если вы редактируете сам Flare

При доработке исходников Flare (а не только при использовании) соблюдайте конвенции проекта:

- **Только ASCII** в коде, XML-доках и идентификаторах (без стрелок, длинных тире, многоточий, эмодзи).
  Исключение - только значения в локализуемых ресурсах (`.resx`).
- **XML-документация обязательна** на каждом public-типе, `[Parameter]`, методе и enum (она питает
  этот сгенерированный API-сайт).
- **CSS живет в глобальном бандле** (`wwwroot/css/*.css`), не scoped; стилизация через семантические
  токены (`Css.Tokens.*`, `CssVarMap`, theme-records). `FlareButton` - эталонный компонент.
- **Никогда не хардкодьте видимые пользователю строки** в Gallery - добавляйте EN+RU ресурсы.

См. [Конвенции кода компонентов](component-conventions.md) и [Архитектуру](architecture.md).

---

## 11. Куда смотреть дальше

- **[API Reference](../api/README.md)** - каждый public-тип, параметр и enum в виде markdown в `docs/api`, сгенерировано из XML-доков утилитой `tools/Flare.ApiDocGen`; browsable-версия - https://jrfrigat.github.io/Flare/api.
- **[Начало работы](getting-started.md)** - та же настройка подробнее.
- **[Архитектура](architecture.md)** - модули, токены, сервисы, движок темизации.
- **Gallery** - живые интерактивные примеры по всей библиотеке компонентов (в `samples/Flare.Gallery`).
