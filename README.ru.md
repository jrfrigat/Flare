<p align="center">
  <a href="https://jrfrigat.github.io/Flare/">
    <img src="assets/banner.png" alt="Flare - не зависящая от тем библиотека компонентов Blazor для .NET 8-11 на основе системы семантических токенов" width="860">
  </a>
</p>

# Flare - Библиотека компонентов Blazor

<p align="center">🌐 <a href="README.md">English</a> · <b>Русский</b></p>

[![CI](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml/badge.svg)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Flare.Blazor.svg)](https://www.nuget.org/packages/Flare.Blazor/)
[![Downloads](https://img.shields.io/nuget/dt/Flare.Blazor.svg)](https://www.nuget.org/packages/Flare.Blazor/)
[![.NET](https://img.shields.io/badge/.NET-8%20%7C%209%20%7C%2010%20%7C%2011-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Live demo](https://img.shields.io/badge/live%20demo-gallery-7c3aed)](https://jrfrigat.github.io/Flare/)

[![components tests](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/tests-components.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![core tests](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/tests-core.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![guards tests](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/tests-guards.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![packages tests](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/tests-packages.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)

[![components coverage](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/coverage-components.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![core coverage](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/coverage-core.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![guards coverage](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/coverage-guards.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)
[![packages coverage](https://img.shields.io/endpoint?url=https://raw.githubusercontent.com/jrfrigat/Flare/badges/coverage-packages.json)](https://github.com/jrfrigat/Flare/actions/workflows/ci.yml)

Производственная, **не зависящая от тем** библиотека компонентов Blazor для **.NET 11** с поддержкой **.NET 8, .NET 9 и .NET 10** с **нулевым встроенным стилем**. Создавайте собственную дизайн-систему на семантических токенах или начните мгновенно с одной из семи готовых preset-тем (Material Design 3 Expressive, Material Design 3, Material Design 2, Fluent UI 2, Aero, Liquid Glass, Visual Studio 2026) - все поставляются как независимые, необязательные пакеты. Переключение тем во время выполнения без перезагрузки страницы и без мигания.

**Библиотека backend-разработчиков для backend-разработчиков.** Чтобы собрать на Flare любой экран -
дашборд, административный грид, мастер, редактор с разделителем, - знать HTML и CSS не требуется: все
собирается из компонентов и их параметров, без собственной таблицы стилей и без DevTools. При этом
ничего не заперто: любой визуальный аспект - семантический токен, который перекрашивает тема, а каждый
компонент пробрасывает `Class`, `Style` и произвольные HTML-атрибуты. Обе половины, на каждом
компоненте: первая - обещание, вторая - то, что не дает ему стать клеткой. Все, где первая половина не
выполняется, - дефект и заводится как дефект.

**[Живое демо / галерея компонентов ->](https://jrfrigat.github.io/Flare/)**

**230+ компонентов - своя тема на семантических токенах - 7 необязательных preset-дизайн-систем x 30+ палитр (+ Dynamic Color) x светлая/темная/авто - нет зависимостей от сторонних CSS-фреймворков**

---

## Принципы

- **Движок дизайн-системы, а не набор тем.** Компоненты не несут встроенного вида; семь preset-тем -
  необязательные пакеты, umbrella не содержит своей темы.
- **Backend-first.** Любой экран собирается из компонентов и параметров, без своего CSS; экран,
  который так не собирается, считается дефектом. Кастомизация остается через токены, `Class`,
  `Style` и атрибуты.
- **Токены - единственный язык визуального.** Базовые токены задает тема, компонентные по умолчанию
  берутся из базовых; литералы запрещены.
- **Производительность first-class.** Минимум JS, никаких сторонних CSS-фреймворков; на горячих путях
  не должно быть лишних аллокаций, zero allocation - ориентир.
- **Строгое превосходство.** Цель - быть лучше, а не просто не хуже: по функциональности, удобству
  API и производительности.
- **Одна ответственность.** Композиция вместо новых параметров; никаких супер-компонентов.
- **Контракт важнее количества.** Продуманные умолчания, именованные пресеты, escape hatches;
  документация, Gallery и тесты - часть контракта.

---

## Возможности

- **230+ готовых к production компонентов** - ввод данных, макет, навигация, отображение данных, обратная связь, утилиты и IDE
- **Три независимые оси темы** - отдельно переключаются дизайн-система (MD3 Expressive / MD3 / MD2 / Fluent UI 2 / Aero / Liquid Glass / Visual Studio 2026), палитра и режим светлая/темная/авто, во время выполнения
- **Семь дизайн-систем отдельными пакетами** - подключаете только нужные темы; umbrella-пакет `Flare.Blazor` не содержит собственных тем
- **Доставка class-toggle** - переключение это смена классов на `<html>` (без переинъекции CSS-переменных на каждом переключении); есть запасной `ThemeDelivery.Inject`
- **Переиспользуемые палитры и генераторы** - встроенные наборы Material/Office/Aero/Liquid Glass/Visual Studio (30+ палитр) + `PaletteFactory.FromColors(id, name, main)` для вывода полной палитры light+dark генератором по умолчанию или `IThemeService.GeneratePalette(id, name, new PaletteSeed(...))` генератором активной темы
- **Динамический цвет (Dynamic Color)** - опциональная палитра, выводимая во время выполнения из акцентного цвета ОС/браузера (акцент Windows/macOS, Android Material You через CSS-системный цвет `AccentColor`) генератором активной темы; откат на готовую `DynamicFallbackPalette` там, где реальный акцент недоступен - в частности Chrome/Edge, которые отдают фиксированный плейсхолдер, а не подлинный акцент (`opts.UseDynamicPalette = true`)
- **Автоматический темный режим** - `ThemeMode.Auto` следует за `prefers-color-scheme`; одностроковый бутстрап-скрипт убирает FOUC до первого кадра
- **Единый API цвета** - один параметр `Color` (`FlareColor`) у каждого компонента с цветом: семантическая роль (`FlareColor.Primary`) дает кэшируемый класс темы, либо любой произвольный цвет (`FlareColor.Custom("#E91E63")`) через инлайн-токены
- **Expressive-слайдер** - MD3 Expressive + Fluent в одном компоненте: размеры XS-XL, режим диапазона (два бегунка), вертикальная ориентация, индикаторы шагов, пузырек значения, иконки начала/конца, якорь заполнения (`Init`)
- **SVG-графики** - линейный, столбчатый, круговой и кольцевой с цветами темы, подсказками при наведении и легендой (без сторонних зависимостей)
- **Вложенная навигация** - группы навигации можно вкладывать, и они авто-раскрывают всю цепочку при активной дочерней ссылке
- **XML IntelliSense** - каждый `[Parameter]` каждого компонента имеет `/// <summary>` doc-комментарий
- **Полная интеграция EditContext** - валидация форм с `DataAnnotationsValidator` из коробки
- **Расширенный DataGrid** - множественная сортировка, изменение размера столбцов, выбор строк, редактирование в ячейке, экспорт CSV, группировка, виртуализация
- **Blazor Server - WASM - SSR** - JS-вызовы защищены от предварительного рендера
- **Без Bootstrap / без сторонних CSS-фреймворков** - стили компонентов строятся на токенах `var(--flare-*)` и цветовых ролях `--fc-*`; темы MD2, MD3 и MD3 Expressive подключают веб-шрифт Roboto из Google Fonts как `StyleAsset`

---

## Быстрый старт

```sh
dotnet add package Flare.Blazor
```

Flare не содержит собственных тем - каждая дизайн-система это отдельный пакет
`Flare.Theme.*`. Подключите нужные и зарегистрируйте их:

```sh
dotnet add package Flare.Theme.MaterialDesign3Expressive
dotnet add package Flare.Theme.FluentUI2   # добавьте любые другие пакеты тем
```

**`Program.cs`:**
```csharp
using Flare.Extensions;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign3.Tokens;   // Md3Palettes
using Flare.Theme.FluentUI2;

builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme = new MaterialDesign3ExpressiveTheme();  // дизайн-система (тема = дизайн-токены)
    opts.DefaultPalette = Md3Palettes.Violet;                  // цвета (палитра несет light + dark)
    opts.DefaultMode = ThemeMode.Auto;                         // Light / Dark / Auto
});

// Зарегистрируйте каждую тему, которую хотите выбирать в рантайме.
// Одна ссылка на пакет тему не регистрирует.
// Каждая тема приносит свои палитры через ITheme.Palettes.
builder.Services.AddFlareTheme(new FluentUI2Theme());
```

**`index.html` / `App.razor` `<head>`:**
```html
<!-- Одна строка: классы темы до первой отрисовки + событие "flare:ready" (сплэш рисует ваше приложение).
     Ставьте после <base>, перед всеми таблицами стилей; скрипт должен быть синхронным (без async/defer).
     data-default-* задает тему, которую рисуем до старта .NET, - ту же, что регистрируете в Program.cs. -->
<script src="_content/Flare.Components/js/flare-bootstrap.js"
        data-default-theme="md3-expressive" data-default-palette="md3-violet"></script>
<!-- Стили компонентов -->
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
```

> Иконки - это inline-SVG, поэтому **иконочный шрифт подключать не нужно** - встроенный набор `FlareIcons`
> рисует дефолтный хром из коробки. Про опциональные пакеты провайдеров см. [Иконки](#иконки).

**Оберните ваше приложение:**
```razor
<FlareThemeProvider>
    <Routes />
</FlareThemeProvider>
```

---

## Переключение тем во время выполнения

Три независимые оси, переключаемые в рантайме:

```razor
@inject IThemeService ThemeService

await ThemeService.SetThemeAsync("fluent2");        // дизайн-система
await ThemeService.SetPaletteAsync("fluent-blue");  // цвета
await ThemeService.SetModeAsync(ThemeMode.Dark);    // Light / Dark / Auto

// чтение текущего выбора
var theme = ThemeService.CurrentTheme;
var palette = ThemeService.CurrentPalette;
var isDark = ThemeService.IsDark;
```

**Автоматический темный режим** встроен: при `ThemeMode.Auto` `FlareThemeProvider` следит за
системным `prefers-color-scheme`, а бутстрап-скрипт применяет его до первого кадра.

---

## API цвета

Каждый компонент с цветом принимает один параметр `Color` типа `FlareColor`:

```razor
@* Семантическая роль -> общий кэшируемый класс темы (учитывает тему, доступность) *@
<FlareButton Color="FlareColor.Primary">Primary</FlareButton>
<FlareProgressLinear Color="FlareColor.Success" Value="70" />

@* Произвольный цвет -> инлайн CSS-токены (с санитизацией) *@
<FlareSlider Color="FlareColor.Custom("#E91E63")" @bind-Value="_v" />
```

Работает и неявное преобразование из `string` (`Color="@Colors.Primary"`). Роли разворачиваются
в токены `--fc-main / --fc-on / --fc-container / --fc-on-container`; компонент читает только нужное
подмножество, поэтому MD3 и Fluent остаются согласованными автоматически.

---

## Иконки

Иконки - это **inline-SVG по умолчанию**: без иконочного шрифта, без сетевого запроса, без FOUT.
Встроенный набор `FlareIcons` (110+ иконок, пакет `Flare.Icons`) рисует дефолтный хром компонентов, а
каталоги провайдеров (Material Design 3, Material Design 2, Fluent UI 2, Font Awesome - SVG или
веб-шрифт) идут опциональными пакетами; SVG-пакеты помечены `IsTrimmable`, поэтому trimmed-публикация
Blazor WebAssembly приносит только те иконки, на которые вы ссылаетесь.

Полный гайд - [docs/ru/icons.md](docs/ru/icons.md).

---

## Компоненты

| Категория | Основные компоненты |
|-----------|---------------------|
| **Ввод данных** | `FlareButton`, `FlareButtonGroup`, `FlareTextInput`, `FlareTextArea`, `FlarePasswordField`, `FlareCheckbox`, `FlareSwitch`, `FlareRadio`, `FlareSelect`, `FlareCombobox`, `FlareMultiSelect`, `FlareDatePicker`, `FlareDateRangePicker`, `FlareTimePicker`, `FlareDateTimePicker`, `FlareNumericField`, `FlareSlider`, `FlareRating`, `FlareColorPicker`, `FlareFileUploadZone`, `FlareFileUploadButton`, `FlareTagField`, `FlareMaskedField`, `FlareOtpField`, `FlareFormBuilder` |
| **Макет** | `FlareStack`, `FlareGrid`, `FlareCol`, `FlareContainer`, `FlareHidden`, `FlareLayout`, `FlareLayoutAppBar`, `FlareLayoutDrawer`, `FlareLayoutContent`, `FlareCard`, `FlarePaper`, `FlareDivider`, `FlareSplitter` |
| **Навигация** | `FlareAppBar`, `FlareNavMenu`, `FlareNavGroup`, `FlareNavLink`, `FlareTabs`, `FlareTab`, `FlareAccordion`, `FlareBreadcrumb`, `FlarePagination`, `FlareStepper`, `FlareDrawer`, `FlareBottomNav` |
| **Отображение данных** | `FlareDataGrid`, `FlareColumn`, `FlareTypedColumn`, `FlareColumnBand`, `FlareTable`, `FlareVirtualList`, `FlareInfiniteScroll`, `FlareTreeView`, `FlareDataTree`, `FlareList`, `FlareTimeline`, `FlareChart`, `FlareGauge`, `FlareCalendar`, `FlareDescriptionList`, `FlareKanban`*, `FlareTransfer`*, `FlareCarousel`*, `FlareGantt`*, `FlareScheduler`*, `FlareLikeC4`*, `FlareQueryBuilder`*, `FlareRichTextEditor`* |
| **Обратная связь** | `FlareDialog`, `FlareDialogProvider`, `FlareMessageBoxProvider`, `FlareConfirmDialogProvider`, `FlareAlert`, `FlareSnackbarProvider`, `FlareProgressLinear`, `FlareProgressCircular`, `FlareSkeleton`, `FlareTooltip`, `FlareOverlay`, `FlareBusy` |
| **Дисплей** | `FlareText`, `FlareAvatar`, `FlareBadge`, `FlareChip`, `FlareIconView`, `FlareImage`, `FlareLink`, `FlarePopover`, `FlareScrollTop`, `FlareMarkdown`, `FlareCodeBlock`, `FlareBarcode`*, `FlareQrCode`*, `FlareVideoPlayer`*, `FlareSignaturePad`* |
| **Утилиты** | `FlareMenu`, `FlareMenuItem`, `FlareFloatingActionButton`, `FlareFloatingActionMenu`, `FlareFloatingActionMenuItem`, `FlareClipboard`, `FlareDropZone`, `FlareStyles`, `FlareThemeProvider`, `FlareLazy` |
| **IDE** *(отдельный пакет)* | `FlareRibbon`, `FlareDockWorkspace`, `FlareBackstage`, `FlarePropertyGrid`, `FlareToolPanel`, `FlareStatusBar`, `FlareMenuBar`, `FlareToolbar`, `FlareCaptionButton`, `FlareSettings`, `FlareShortcutEditor`, `FlareDiagnosticList` |

\* Поставляется в собственном пакете `Flare.Components.*`. `Flare.Blazor` содержит базовый набор `Flare.Components` (180+ компонентов); всего в библиотеке со всеми пакетами 230+ компонентов.

---

## Архитектура

Onion-кольца, зависимости строго внутрь: `Flare.Abstractions` (порты, модель дизайн-токенов, реестр
имен CSS) <- `Flare.Theming` + `Flare.Infrastructure` (адаптеры) <- `Flare.Components` (только UI)
<- `Flare` (корень композиции, `AddFlare` связывает порты с адаптерами). Темы и опциональные семейства
компонентов идут отдельными пакетами, поэтому приложение подключает только нужное. Все компоненты
наследуют `FlareComponentBase`, который получает тему через каскадный `ThemeSnapshot` и прокидывает
`Class`, `Style` и произвольные HTML-атрибуты.

Карта модулей: [docs/ru/architecture.md](docs/ru/architecture.md)

---

## Галерея

Интерактивная галерея компонентов поставляется как **Blazor WASM PWA** с:
- Переключением языков EN/RU (кнопка в заголовке)
- Сворачиваемыми примерами кода с подсветкой синтаксиса для каждого раздела демонстрации
- Переключателем темы (дизайн-система x палитра x режим) с генерацией палитры из цвета

```sh
cd samples/Flare.Gallery
dotnet run
```

---

## Пользовательские палитры и темы

**Палитра** - это только цвета (light + dark). Переиспользуйте дизайн-систему и поменяйте
лишь цвета, либо сгенерируйте палитру из одного бренд-цвета - не задавая 45 ролей вручную:

```csharp
using Flare.Abstractions.Tokens;
using Flare.Theme.MaterialDesign3.Tokens;

// Переопределить только нужное от reference-схемы:
var ocean = new Palette
{
    Id = "ocean", Name = "Ocean", Source = "Custom",
    Light = MaterialDesign3Tokens.LightColors with { Primary = "#006782", PrimaryContainer = "#BCE9FF" },
    Dark  = MaterialDesign3Tokens.DarkColors  with { Primary = "#5DD5FC", PrimaryContainer = "#004E63" },
};

// ...или вывести полную палитру light+dark из бренд-цвета:
var brand = PaletteFactory.FromColors("brand", "Brand", "#7B1FA2");

builder.Services.AddFlare(opts => opts.DefaultPalette = ocean);   // на старте
themeService.RegisterPalette(brand);                              // ...или в рантайме
await themeService.SetPaletteAsync("brand");
```

**Динамический цвет (Dynamic Color)** - следует за акцентом ОС/браузера (акцент Windows/macOS,
Android Material You). Палитра строится генератором активной темы, поэтому подходит к любой теме:

```csharp
builder.Services.AddFlare(opts =>
{
    opts.UseDynamicPalette = true;                  // регистрирует палитру "dynamic" (и делает ее
    opts.DynamicFallbackPalette = Md3Palettes.Violet; // палитрой по умолчанию, если другая не задана)
});
// переключайтесь как на обычную палитру или задайте свой seed:
await themeService.SetPaletteAsync(Palette.DynamicId);
await themeService.ApplyDynamicPaletteAsync(new PaletteSeed("#3F51B5"));
```

> **Chrome/Edge не отдают реальный акцент ОС** (возвращают фиксированный плейсхолдер ради защиты от
> фингерпринтинга); подлинный акцент отражает только Firefox. В Chromium динамическая палитра
> использует `DynamicFallbackPalette` - задайте готовую палитру, чтобы откат был на реальные цвета, а
> не на произвольный синий.

См. [Создание тем -> Динамический цвет](docs/ru/theme-creation-guide.md#динамический-цвет-палитра-из-акцента-ос).

Переопределить **любой** дизайн-токен через публичные reference-записи:

```csharp
var design = MaterialDesign3Tokens.Design with
{
    Shape = MaterialDesign3Tokens.Design.Shape with { Medium = "10px" },
};
```

Полноценная кастомная **тема** = `DesignTokens` + дефолтная палитра (реализуйте `ITheme`).
Модель системы тем и пошаговое руководство: [docs/ru/theme-creation-guide.md](docs/ru/theme-creation-guide.md).

---

## Сборка и тестирование

```sh
dotnet build
# Один раз на машине и после обновления Microsoft.Playwright:
pwsh tests/Flare.Browser.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
dotnet test         # Включает C# браузерные тесты Playwright
```

Браузерные тесты сами запускают и останавливают локальный Blazor-хост и Chromium без окна.
На Linux используйте `install --with-deps chromium`, чтобы установить и системные зависимости.
Отсутствие Chromium приводит к ошибке, а не пропуску тестов. При падении скриншоты и трассы
Playwright сохраняются в `tests/Flare.Browser.Tests/bin/<configuration>/net10.0/TestResults`.

CI запускается при пушах и pull request в `main`: сборка -> наборы тестов components, core, guards и packages + JavaScript-тесты -> проверка API-документации и валидация упаковки NuGet. Браузерный набор Playwright запускается локально, не в CI.

Процесс для контрибьюторов - ветки, pull request, соглашения: [CONTRIBUTING.md](CONTRIBUTING.md).

---

## Документация

Вся документация - в **[docs/](docs/README.md)** (English + Русский).

| Документ | Языки | Описание |
|----------|-------|----------|
| [README.md](README.md) - [ru](README.ru.md) | EN - RU | README проекта |
| [getting-started](docs/ru/getting-started.md) - [en](docs/en/getting-started.md) | RU - EN | Установка, DI, стили, первый компонент |
| [icons](docs/ru/icons.md) - [en](docs/en/icons.md) | RU - EN | Система FlareIcon, встроенный набор, пакеты провайдеров, тримминг |
| [architecture](docs/ru/architecture.md) - [en](docs/en/architecture.md) | RU - EN | Карта модулей, паттерны компонентов, архитектура тем |
| [localization](docs/ru/localization.md) - [en](docs/en/localization.md) | RU - EN | Смена языка, отдельное форматирование, переводы приложения |
| [theme-creation-guide](docs/ru/theme-creation-guide.md) - [en](docs/en/theme-creation-guide.md) | RU - EN | Создание тем: дизайн-токены, палитры, кастомные темы |
| [component-conventions](docs/ru/component-conventions.md) - [en](docs/en/component-conventions.md) | RU - EN | Конвенции кода компонентов (CSS-токены, единый цвет, XML-доки) |
| [scheduler](docs/ru/scheduler.md) - [en](docs/en/scheduler.md) | RU - EN | Планирование, провайдеры, редактирование, необязательные повторы и токены |
| [Full API Reference](docs/api/README.md) | EN | Сгенерировано автоматически на основе общедоступных сборок и XML-документации. Содержит подробные технические характеристики всех компонентов. |

---

## Лицензия

MIT (c) 2026 FrigaT
