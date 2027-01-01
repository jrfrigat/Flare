# Flare - Архитектура

> [English version ->](../en/architecture.md) - [README](https://github.com/jrfrigat/Flare/blob/main/README.ru.md)

Как устроен Flare, как работает система тем и на какие контракты опираются компоненты.

---

## 1. Карта модулей

### Граф зависимостей

Flare построен как **чистая / луковичная (порты и адаптеры)** архитектура. Зависимости направлены строго
внутрь; слой UI использует **порты** (интерфейсы) и никогда не ссылается на адаптеры хоста. Корень
композиции (`Flare.Blazor`) - единственный пакет, связывающий порты с их реализациями-адаптерами.

```
            Flare.Abstractions   (Кольцо 0 - контракты)      без внутренних зависимостей
               ^        ^      ^
        Flare.Theming   |   Flare.Infrastructure   (Кольцо 1 движок / Кольцо 2 адаптеры)
        (-> Abstractions)   (-> Abstractions, Theming)
           ^          ^              ^
           |          |              |
    Flare.Icons   Flare.Components --/   (Кольцо 3 - UI; -> Abstractions, Theming, Icons; НЕ Infrastructure)
    (-> Theming)       ^
                       |
        Flare (Flare.Blazor)   (Кольцо 4 - корень композиции; -> Components, Infrastructure)

Reference-пакеты токенов (-> Flare.Abstractions): содержат полностью заполненный базовый
DesignTokens, от которого производится каждая линейка тем (сам core не несет значений по умолчанию):
  Flare.Theme.MaterialDesign3.Tokens (MaterialDesign3Tokens.Design, а также общая для обеих MD3-тем
    цветовая система Material 3 - Md3Palettes и Md3TonalGenerator; поэтому он ссылается и на
    Flare.Theming),
  Flare.Theme.FluentUI2.Tokens (FluentUI2Tokens.Design)

Пакеты тем (каждый -> Flare.Abstractions + Flare.Theming, плюс reference-пакет линейки, если тема
разделяет ее мнения; umbrella не ссылается ни на один): семь поставляемых дизайн-систем -
  Линейка Material 3 (-> MaterialDesign3.Tokens): .MaterialDesign3, .MaterialDesign3Expressive,
    .Aero, .LiquidGlass - каждая берет значения токенов из reference-пакета и переопределяет только
    то, что меняет ее язык. Ни одна тема линейки не ссылается на другую.
  Линейка Fluent (-> FluentUI2.Tokens): .FluentUI2, .VisualStudio
  Самодостаточная: .MaterialDesign2 - она предшествует тональным палитрам, капсульным формам и
    возвышению заливкой, которые несет база Material 3, поэтому задает все свои токены сама

Опциональные пакеты компонентов (каждый -> Flare.Components, если не указано иное):
  Flare.Components.Barcode, .Canvas, .Carousel, .Gantt, .IDE, .Kanban, .LikeC4, .Media, .QrCode,
  .Query, .RichTextEditor, .Transfer; .Scheduler -> .Gantt; .Scheduler.Ical -> .Scheduler

samples/Flare.Gallery        -> Flare (umbrella) + все пакеты тем
tests/*                      -> Abstractions + Theming + Components + Infrastructure
```

> **Flare не содержит собственных тем.** Umbrella-пакет `Flare.Blazor` зависит от
> `Flare.Components` + `Flare.Infrastructure`. Каждая дизайн-система это отдельный пакет
> `Flare.Theme.*`, поэтому приложение подключает только нужные.

### Flare.Abstractions  (Кольцо 0 - контракты)
**Назначение.** Ядро без зависимостей, на котором строятся все остальные пакеты: **порты** плюс модель
дизайн-системы. Без зависимостей от хоста и JS.
- `Abstractions/` - порты: `ITheme`, `IThemeService`, `IPaletteProvider`, `IPaletteGenerator`
  (с входным `PaletteSeed`), `ICssVariableInjector`, `IThemeStorageService`, `IThemeJsService`,
  `IThemeValidator`, `IBrowserStorage`, `ICollisionService`, `ISnackbarService`, `IDialogService`,
  `IMessageBoxService`, `IVersionCheckService`, `IFlareLocalization`, и JS-порты `IFlareClipboard`,
  `IFlareDownload`, `IFlareColorExtractor`, `ISplitterJsService`, `IOverlayJsService`,
  `IBrowserViewportService`, `IDragDropJsService`, `IResizeJsService`, `IScrollService`,
  `IFlareUpload`, `IFlareNotifications`, `IFlareWebPush`, `ITocJsService` и остальные типизированные
  порты в `Notifications/`, `Scroll/`, `Upload/`, `Viewport/`, `WebPush/`.
- `Tokens/` - неизменяемые `record`-типы ЗНАЧЕНИЙ токенов: `DesignTokens`, `ColorScheme`, `Palette`,
  `TypographyTokens`, `ShapeTokens`, `ElevationTokens`, `MotionTokens`, `StateTokens`, `SpacingTokens`,
  `TypeStyle`, `ThemeMode`, `ThemeDelivery`, `ThemeSnapshot` + записи в `Tokens/Components/`.
  `PaletteSeed` живет рядом со своим портом в `Abstractions/IPaletteGenerator.cs`
  (namespace `Flare.Abstractions`).
- `Css/` - реестр ИМЕН CSS-переменных (`Css.Tokens.*`, `Css.Classes.*`, `Vars`) и атрибут `[CssVar]`,
  связывающий свойство-значение токена с именем `--flare-*`, которое оно заполняет.
- `JsInterop/` - `FlareJsModule`, общая база для типизированных JS-interop сервисов.
- `Security/` - чистая утилита `CssValidator` (internal).

**NuGet:** `Flare.Abstractions` - зависит от `Microsoft.AspNetCore.Components.Web` и
`Microsoft.Extensions.Localization.Abstractions` для стандартного контракта localizer.

### Flare.Theming  (Кольцо 1 - движок)
**Назначение.** Движок тем - сервисы приложения, превращающие модель токенов в готовую тему. Зависит
только от `Flare.Abstractions`.
- `Services/` - `ThemeService`, `ScopedThemeService`, `TokensToCss`, `CssVarMap`, `FlareBootstrap`.
- `Palettes/` - `DefaultPaletteGenerator`, `PaletteFactory`. `Color/` - `ColorMath`, `FlareColor`,
  `FlareColorResolver`. `Builders/`, `Serialization/` - `FlareThemeBuilder`, `ThemeJsonSerializer`.
- `Localization/` - scoped `FlareLocalization`: стандартные localizers приложения поверх ресурсов
  пакетов, отдельные культуры UI/форматирования, без JS и глобального состояния пользователя.
  Ядро не знает ключи независимых пакетов. См. [Локализация](localization.md).

**NuGet:** `Flare.Theming` - зависит от `Flare.Abstractions`.

### Flare.Infrastructure  (Кольцо 2 - адаптеры)
**Назначение.** Адаптеры браузера/хоста - конкретные реализации сервисных портов. Infrastructure
владеет host-facing JS-модулями и адаптерами `localStorage`; единственное исключение в ядре -
`FlareThemeProvider`, который внедряет `IJSRuntime` для загрузки стилей/шрифтов и сигнала сплэша, а
несколько опциональных пакетов владеют типизированными JS-сервисами для своих ассетов. Зависит от
`Flare.Abstractions` (+ `Flare.Theming` для сплющивания токенов в инжекторе CSS-переменных).
- `JsInterop/` - `CssVariableInjector`, `CollisionService`, `ThemeJsService`, `SplitterJsService`,
  `OverlayJsService`, `BrowserViewportService`, `ScrollService`, типизированные
  `FlareClipboardService`/`FlareDownloadService`/`FlareColorExtractor`, `FlareNotificationsService`,
  `FlareWebPushService` и остальные типизированные interop-сервисы.
- `Storage/` - `LocalStorageThemeStorage`, `NullThemeStorage`, `BrowserStorage`. `Feedback/` -
  `DialogService`, `SnackbarService`, `MessageBoxService`. `VersionCheck/` - `VersionCheckService`.

**NuGet:** `Flare.Infrastructure` - зависит от `Flare.Abstractions`, `Flare.Theming`.

### Flare.Components  (Кольцо 3 - UI)
**Назначение.** Только UI-компоненты - реализаций сервисов здесь нет. Каждый компонент в своей подпапке;
базовые компоненты в `Base/`. Зависит от `Flare.Abstractions` + `Flare.Theming` + `Flare.Icons` и
использует адаптеры только через их порты (внедряются через DI). **НЕ ссылается на
`Flare.Infrastructure`** - этот инвариант делает хост заменяемым.
- Каждый компонент наследует `FlareComponentBase` (в `Base/`, пространство имен `Flare.Components`).
- CSS поставляется единым бандлом на токенах в `wwwroot/css/` (агрегируется в `flare-components.css`) -
  не scoped CSS. Правила используют токены `var(--flare-*)`, цветовые роли `--fc-*` и выражения
  `color-mix()` над ними; несколько структурных литералов остаются там, где шкалы токена нет.
- Хранит весь статический JS в `wwwroot/js/` (`_content/Flare.Components/js/`); адаптеры Infrastructure
  импортируют его по URL (у статических ассетов нет связи на уровне сборок).
- `Resources/` - локализация EN/RU; `Theme/` - UI-контролы темы (`FlareColorCustomizer`, `FlareColorModeToggle`).
- Каждый `[Parameter]` имеет `/// <summary>` XML doc-комментарий.

**NuGet:** `Flare.Components` - зависит от `Flare.Abstractions`, `Flare.Theming`, `Flare.Icons`.

### Flare.Theme.* (семь дизайн-систем)
Каждый пакет темы предоставляет одну реализацию `ITheme` плюс палитры и статические ассеты:

| Пакет | Класс темы | `Id` | Палитра по умолчанию | Палитр |
|-------|------------|------|----------------------|--------|
| `Flare.Theme.MaterialDesign3Expressive` | `MaterialDesign3ExpressiveTheme` | `md3-expressive` | Violet | 5 |
| `Flare.Theme.MaterialDesign3` | `MaterialDesign3Theme` | `md3` | Violet | (общие с MD3) |
| `Flare.Theme.MaterialDesign2` | `MaterialDesign2Theme` | `md2` | Purple | 6 |
| `Flare.Theme.FluentUI2` | `FluentUI2Theme` | `fluent2` | Blue | 7 |
| `Flare.Theme.Aero` | `AeroTheme` | `aero` | Blue | 5 |
| `Flare.Theme.LiquidGlass` | `LiquidGlassTheme` | `liquid-glass` | Blue | 6 |
| `Flare.Theme.VisualStudio` | `VisualStudioTheme` | `visualstudio` | Blue | 5 |

Также можно включить рантайм-палитру **Dynamic Color** (`Palette.DynamicId = "dynamic"`) через
`FlareOptions.UseDynamicPalette`; она строится из акцента ОС генератором активной темы.

- Тема = дизайн-система (`DesignTokens`) + `DefaultPaletteId` + `StyleAssets`. Светлая/темная это
  **режим**, а не отдельная тема; цвета приходят из **палитры**.
- Каждый пакет экспортирует публичные reference-токены (например `MaterialDesign3Tokens.Design`,
  `MaterialDesign3Tokens.LightColors`, `MaterialDesign3Tokens.DarkColors`), чтобы выводить кастомные темы/палитры через `with`.
- Каждый несет `IPaletteGenerator` по правилам цвета своей дизайн-системы (тональный MD3 / рампа).
- `StyleAssets` перечисляет статический CSS темы (шрифты, базовый сброс, сгенерированный CSS токенов),
  чтобы нужные токены присутствовали до первого кадра (анти-FOUC).
- `ScriptAssets` перечисляет JS-модули, которыми владеет тема; они грузятся один раз, когда тема
  становится активной, в том числе когда она активна только для поддерева `FlareThemeScope`. Список
  необязательный и у всех встроенных тем пустой: собственная отрисовка темы принадлежит ее стилям
  везде, где CSS способен ее выразить. Модуль обязан опираться на свои публичные CSS-классы, а не на
  id темы, иначе он не будет обслуживать производные от нее темы.
- `Base` называет тему, поверх которой построена эта (null у темы, которая стоит сама по себе).
  Стили каждой темы ограничены ее собственным классом, поэтому корень несет по классу
  `flare-theme-{id}` на каждое поколение цепочки (`ThemeLineage.RootClasses`, считается один раз на
  экземпляр темы), и CSS каждого предка продолжает действовать. `Derive` и
  `FlareThemeBuilder.WithBase` ставят его и подключают ассеты предков раньше собственных, поэтому
  правило потомка выигрывает при равенстве за счет порядка подключения.

**NuGet:** каждый пакет темы зависит от `Flare.Abstractions` + `Flare.Theming` + reference-пакета
своей линейки (`Flare.Theme.MaterialDesign3.Tokens` или `Flare.Theme.FluentUI2.Tokens`), от базового
`Design` которого он `with`-производит свои токены. Core остается без значений по умолчанию;
конкретные значения живут только в этих двух reference-пакетах.

### Flare (umbrella / корень композиции)
**Назначение.** Единая цель установки, связывающая DI - единственное кольцо, знающее об адаптерах
Infrastructure.
- `ServiceCollectionExtensions` - `AddFlare(opts)`, `AddFlareTheme(theme)`, `AddFlarePalette(palette)`
  и `FlareOptions`. `AddFlare` связывает каждый порт с его адаптером из `Flare.Infrastructure`.
- Не содержит UI-кода, токенов или собственной темы. Реализации адаптеров (включая
  `LocalStorageThemeStorage`) живут в `Flare.Infrastructure`.

**NuGet:** `Flare.Blazor` - зависит от `Flare.Components` + `Flare.Infrastructure`.

### samples/Flare.Gallery
Blazor WebAssembly PWA. Интерактивная галерея с переключением EN/RU, сворачиваемыми примерами кода с
подсветкой и живым переключателем тем (дизайн-система x палитра x режим, плюс генерация палитры из
цвета). Регистрирует все семь встроенных тем (MD3 Expressive по умолчанию плюс остальные шесть через
`AddFlareTheme`). Docker-готова.

---

## 2. Архитектура компонентов

### Контракт FlareComponentBase

```csharp
// Flare.Components.FlareComponentBase
public abstract class FlareComponentBase : ComponentBase, IAsyncDisposable
{
    [CascadingParameter] protected IThemeService? ThemeService { get; set; } // операции с темой
    protected ThemeSnapshot? Theme => ThemeHolder?.Snapshot;                 // текущее состояние (перерисовка)
    [CascadingParameter] private ThemeState? ThemeHolder { get; set; }       // фиксированный holder от провайдера
    [CascadingParameter(Name = "FlareThemeVersion")] private int ThemeVersion { get; set; }
    [Parameter(CaptureUnmatchedValues = true)] public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }
    [Parameter] public string? Class { get; set; }
    [Parameter] public virtual string? Style { get; set; }

    protected abstract string ComponentCssClass { get; }
    protected string BuildCssClass(params string?[] additionalClasses);
    public virtual ValueTask DisposeAsync();
}
```

Ключевые правила контракта:
- `ComponentCssClass` возвращает BEM-имя блока (например `"flare-btn"`).
- `BuildCssClass(...)` ставит `ComponentCssClass` в начало, добавляет модификаторы, затем пользовательский
  `Class`. Список классов никогда не строится вручную в разметке.
- `AdditionalAttributes` прокидывается через `@attributes`; `Style` - в атрибут `style`.
- Состояние темы приходит **каскадным значением**: `FlareThemeProvider` каскадирует `IThemeService`,
  фиксированный holder `ThemeState`, версию его снимка как именованное число `FlareThemeVersion` и сам
  снимок. Компоненты Flare читают `ThemeHolder.Snapshot`; их перерисовывает только новая версия (реальная
  смена темы), а не каждый рендер родителя провайдера, и без пер-компонентных подписок на события.
- Реализован `IAsyncDisposable` - дочерние классы переопределяют `DisposeAsync` и вызывают
  `await base.DisposeAsync()`.

### CSS-конвенция именования

Все классы следуют BEM-варианту: `flare-[component]__[element]--[modifier]`.

| Контекст | Класс |
|----------|-------|
| Блок | `flare-btn` |
| Вариант Filled | `flare-btn--filled` |
| Слот ведущей иконки | `flare-btn__icon flare-btn__icon--leading` |
| Активная вкладка | `flare-tabs__tab flare-tabs__tab--active` |
| Сортируемый заголовок | `flare-datagrid__th flare-datagrid__th--sortable` |
| Липкий app bar | `flare-appbar flare-appbar--sticky` |

CSS-правила используют токены `var(--flare-*)` и цветовые роли `--fc-*` (включая `color-mix()` над ними);
никаких жестко заданных цветов, размеров шрифтов или тайминга анимаций там, где есть шкала токена.

### Паттерн составного компонента (Cascading Parent)

1. **Родитель регистрирует детей** (`FlareTabs`/`FlareTab`, `FlareDataGrid`/`FlareColumn`,
   `FlareAccordion`/`FlareAccordionPanel`): дети регистрируются при монтировании и снимаются при удалении;
   родитель владеет состоянием и перерисовывается после изменений.
2. **Каскадный callback** (`FlarePopover`/`FlareMenu`): передает `Func<Task>` закрытия вниз, чтобы
   вложенный элемент мог закрыть хост, не зная типа родителя.

---

## 3. Архитектура тем

### Три оси

Отрисованная тема это композиция трех независимо переключаемых осей:

1. **Дизайн-система** (`ITheme`) - типографика, форма, движение, геометрия теней, токены компонентов.
2. **Палитра** (`Palette`) - цвета: несет светлую и темную `ColorScheme` (и опц. high-contrast).
3. **Режим** (`ThemeMode`) - `Light` / `Dark` / `Auto` (Auto следит за `prefers-color-scheme`).

`IThemeService.SetThemeAsync` / `SetPaletteAsync` / `SetModeAsync` переключают каждую ось в рантайме.

### Иерархия токенов

```
ITheme
  +-- Id, DisplayName, DefaultPaletteId
  +-- StyleAssets (IReadOnlyList<string>)        - статический CSS/шрифты (анти-FOUC)
  +-- ScriptAssets (IReadOnlyList<string>)      - JS-модули темы (необязательны, по умолчанию пусто)
  +-- Base (ITheme?)                            - тема, поверх которой построена эта (null - сама по себе)
  +-- Palettes (IReadOnlyList<Palette>)          - цвета, путешествующие с темой
  +-- PaletteGenerator (IPaletteGenerator?)      - правила цвета дизайн-системы (тональный MD3 / рампа)
  +-- ExtendedDarkOverride (dict?)               - редкие нецветовые dark-расширения
  +-- Design (DesignTokens)                       - нецветовая половина (независима от режима)
        +-- FocusRing (string)
        +-- Typography -> набор TypeStyle (FontFamily, FontWeight, FontSize, LineHeight, LetterSpacing)
        +-- Shape, Elevation (геометрия), Motion, State, Spacing
        +-- пер-компонентные записи токенов (Button, Input, Select, Dialog, DataGrid, Card, ...)
        +-- Extended (dict) - специфичные для темы расширения (например var фокус-кольца Fluent)

Palette
  +-- Id, Name, Source
  +-- Light (ColorScheme), Dark (ColorScheme)    - по 63 обязательных цветовых роли каждая
  +-- HighContrast (ColorScheme?)
  +-- StyleAsset (string?)
```

`DesignTokens`, `ColorScheme` и `Palette` это `record`-типы со свойствами `required init` -
конструирование проверяется на этапе компиляции и неизменяемо. Кастомные значения выводятся через
`with` из публичных reference-экземпляров (например `MaterialDesign3Tokens.LightColors with { Primary = "..." }`).

### Доставка темы

`ThemeDelivery` выбирает, как CSS темы попадает в документ:

- **`ClassToggle`** (по умолчанию, быстрее всего) - тема/палитра/режим это набор классов на `<html>`;
  переключение это смена классов на фоне статического заранее сгенерированного CSS. `ThemeService`
  гарантирует наличие нужного class-scoped CSS (`EnsureStaticCssAsync` / `RequireThemeAssetsAsync`).
- **`Inject`** - `ICssVariableInjector` сплющивает активные токены через `CssVarMap` и пишет их в `:root`
  через JS-interop. Безопасно при SSR/prerender (исключения JS-interop проглатываются; статический
  базовый CSS дает начальные значения).

### Бутстрап против FOUC

Одностроковый бутстрап-скрипт (`_content/Flare.Components/js/flare-bootstrap.js`) применяет сохраненные
классы темы/палитры/режима до первого кадра, поэтому пока приложение грузится, тема не мигает. Сам
Flare загрузочный сплэш не рисует - его рисует каждое приложение (фон + анимация), чтобы он совпадал с
брендом приложения.

Подключайте этот синхронный скрипт после `<base>` и перед всеми ссылками на CSS в `<head>`.
Предшествующие стили могут блокировать его выполнение и задерживать запуск Blazor. Не добавляйте
`async` и `defer`: сохраненные классы темы должны примениться до первого кадра.

Вместо этого скрипт дает сигнал готовности: `window.hideFlareSplash()` диспатчит событие `flare:ready`
и плавно убирает собственный элемент сплэша приложения, если тот помечен `id="flare-splash"` /
`[data-flare-splash]`. `FlareThemeProvider` вызывает его автоматически (`ManageSplash`, по умолчанию
`true`): на первом интерактивном рендере он применяет классы темы и статический CSS, дожидается события
`load` каждого стиля темы и веб-шрифтов документа (`document.fonts.ready`), а затем шлет готовность
после первого оформленного кадра. Страховочный таймаут в бутстрапе срабатывает в любом случае, если
провайдера нет или загрузка упала; задайте `ManageSplash="false"`, чтобы слать готовность
(`window.hideFlareSplash()` или событие `flare:ready`) самостоятельно.

### Хранение

`IThemeStorageService` (порт в `Flare.Abstractions`, реализация `LocalStorageThemeStorage` в
`Flare.Infrastructure`) читает/пишет выбор в `localStorage`, с защитой от SSR/prerender. `FlareThemeProvider`
восстанавливает сохраненный выбор при первом интерактивном рендере.

### Как добавить новую тему

1. Создайте Razor-библиотеку (net8.0/net9.0/net10.0/net11.0) со ссылкой на `Flare.Abstractions` + `Flare.Theming`.
2. Реализуйте `ITheme` - задайте `Id`, `DisplayName`, `Design` (`DesignTokens`, обычно выведенный из
   reference-темы через `with`), `DefaultPaletteId`, `Palettes` и `StyleAssets`.
3. Поставьте базовый CSS / CSS токенов, на который ссылается `StyleAssets`, в `wwwroot/`.
4. Зарегистрируйте: `services.AddFlareTheme(new MyTheme());` (вызов `new Theme()` удерживает тип
   в сборке, чего не делает одна ссылка на пакет в trimmed/WASM-приложении).

Полное руководство: [theme-creation-guide.md](theme-creation-guide.md).

---

## 4. Сервисный слой

### IThemeService
Управляет тремя осями и применяет их композицию к документу.
- **Состояние:** `CurrentTheme`, `CurrentPalette`, `Mode`, `IsDark`, `IsHighContrast`, `IsRtl`,
  `Delivery`, `Themes`, `Palettes`.
- **Переключение:** `SetThemeAsync`, `SetPaletteAsync`, `SetModeAsync`, `SetRtlAsync`, `SetSystemDarkAsync`.
- **Регистрация:** `RegisterTheme`, `RegisterPalette`.
- **Генерация:** `GeneratePalette(id, name, seed, source?)` генератором текущей темы.
- **Кастомизация:** `CustomizeColors`, `CustomizeDesign`, `SetCustomToken(s)`,
  `ClearCustomToken`/`ClearAllCustomTokens`, `GetCustomTokens`.
- **События:** `OnThemeChanged` (`event Func<Task>`) - после смены любой оси.
- **Реализация:** `ThemeService` (sealed). **Время жизни DI:** Scoped.

### Модель регистрации
`AddFlare` строит `ThemeService` в DI-фабрике из тем и палитр, явно зарегистрированных через
`AddFlareTheme` / `AddFlarePalette`, и настроенной `DefaultTheme`. Темы/палитры регистрируются прямо в экземпляр
`ThemeService` (не как отдельные DI-сервисы), чтобы корректный выбор был доступен с первого рендера.

> Ссылка на пакет темы не регистрирует его. Используйте `DefaultTheme` или `AddFlareTheme`; экземпляр
> темы, созданный через `new Theme()`, удерживает ее тип в trimmed/WASM-сборке.

### Прочие сервисы, регистрируемые `AddFlare` (все Scoped)

| Сервис | Реализация |
|--------|-----------|
| `ICssVariableInjector` | `CssVariableInjector` |
| `IThemeService` | `ThemeService` (factory) |
| `IThemeStorageService` | `LocalStorageThemeStorage` |
| `ISnackbarService` | `SnackbarService` |
| `IDialogService` | `DialogService` |
| `IMessageBoxService` | `MessageBoxService` |
| `ICollisionService` | `CollisionService` |
| `IThemeJsService` | `ThemeJsService` |
| `IFlareClipboard` / `IFlareDownload` / `IFlareColorExtractor` | типизированные обертки JS-interop |

`AddFlareIde()` (из `Flare.Components.IDE`) регистрирует дополнительные сервисы пакета IDE.

### Различия WASM и Server

Оба хоста используют один путь кода. Сервисы JS-interop загружаются лениво и защищены от prerender
перехватом `InvalidOperationException` / `JSDisconnectedException`; статический базовый CSS дает начальные
значения токенов, пока interop недоступен. Scoped-время жизни - на SignalR-канал (Server) или на сессию
(WASM).
