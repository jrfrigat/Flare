# Flare - Руководство по созданию тем

> [English version ->](../en/theme-creation-guide.md) - [README](https://github.com/jrfrigat/Flare/blob/main/README.ru.md) - [Архитектура](architecture.md)

## Обзор

Отрисованная тема в Flare - это композиция трех независимо переключаемых осей:
1. **Дизайн-система** (`ITheme`, нецветовые токены): типографика, форма, движение, состояния, тени, токены компонентов
2. **Цветовая палитра** (`Palette`, цветовые токены): ~60 семантических цветовых ролей, со светлым + темным (и опциональным high-contrast) вариантами
3. **Режим** (`ThemeMode`): Light / Dark / Auto - выбирает, какая `ColorScheme` палитры применяется

Это руководство покрывает создание первых двух: темы дают дизайн-токены, палитры дают цвета, и
вы можете сочетать любую тему с любой палитрой. Режим - это рантайм-выбор, его не нужно создавать.

## Быстрый старт

### Через FlareThemeBuilder (рекомендуется)

```csharp
using Flare.Theming;

var myTheme = new FlareThemeBuilder("my-theme", "My Custom Theme")
    .WithTypography(new TypographyTokens
    {
        BodyLarge = new TypeStyle
        {
            FontFamily = "Inter",
            FontWeight = "400",
            FontSize = "1rem",
            LineHeight = "1.5rem",
            LetterSpacing = "0em"
        },
        // ... остальные type styles
    })
    .WithShape(new ShapeTokens
    {
        None = "0px",
        ExtraSmall = "4px",
        Small = "8px",
        Medium = "12px",
        Large = "16px",
        ExtraLarge = "28px",
        Full = "9999px"
    })
    .WithStyleAsset("_content/MyApp/css/my-theme.css")
    .WithDefaultPalette("my-brand")
    .Build();
```

### Деривация от встроенной темы

Чтобы взять встроенную тему (MD3, Fluent UI 2, Aero, ...) и переопределить лишь несколько параметров,
используйте `Derive` - это композиция, а не наследование (классы тем намеренно `sealed`, что сохраняет
предсказуемой модель переопределения через `with`):

```csharp
using Flare.Theming;
using Flare.Theme.FluentUI2;

var myFluent = new FluentUI2Theme().Derive(
    id: "my-fluent",                 // обязательно: отдельный id
    displayName: "My Fluent",
    design: d => d with { Shape = d.Shape with { Medium = "6px" } });

services.AddFlareTheme(myFluent);
```

`Derive` форвардит все члены базовой темы (палитры, палитра по умолчанию, генератор палитр, dark-оверрайды),
кроме переданных; в `design` приходит базовый `DesignTokens`, так что через `with` вы меняете только
нужное. Переданные style- и script-ассеты добавляются к ассетам базы (см.
[Тема поверх другой темы](#тема-поверх-другой-темы)).

База линейки берется из ее reference-пакета токенов - `MaterialDesign3Tokens` или `FluentUI2Tokens`, -
чтобы своя тема могла взять значения, не завися от пакета темы. У конкретной темы без отдельного
пакета публичный доступ дает ее собственный reference-класс (`Aero`, `LiquidGlass`, `VisualStudio`):

```csharp
public DesignTokens Design => FluentUI2Tokens.Design with { /* оверрайды */ };
// цвета палитры:  FluentUI2Tokens.LightColors with { Primary = "#0F6CBD" }
```

### Прямая реализация ITheme

Core Flare (`Flare.Abstractions`) **не несет литеральных значений токенов** - каждая группа в
`DesignTokens` и каждый литеральный член записи `*Tokens` объявлены `required`, поэтому core не содержит
"зашитого" дизайн-мнения (охраняется `ThemeIndependenceTests`). Компонентный токен, выражаемый через
базовые, по умолчанию берет ссылку на базовый токен (например, `var(--flare-color-surface)`): тема его
не задает, но может переопределить. Голый `new DesignTokens { ... }`
поэтому обязан задать *все* токены, что непрактично. Вместо этого **производите от опубликованного
reference-пакета** и `with`-переопределяйте только отличия - именно так сделаны встроенные темы:

- `Flare.Theme.MaterialDesign3.Tokens` -> `MaterialDesign3Tokens.Design` (база линейки Material 3)
- `Flare.Theme.FluentUI2.Tokens` -> `FluentUI2Tokens.Design` (база линейки Fluent)

> **База - это дизайн-язык, а не стартовый набор.** Каждая несет мнения своей линейки - тональные
> цветовые роли, капсульные формы и возвышение заливкой у Material 3, свой набор у Fluent, - и любой
> токен, который вы не переопределили, приезжает вместе с ними. Наследуйте от той базы, на языке
> которой говорите. Тема из другого языка должна задавать свои токены сама - так поступает
> поставляемая тема Material 2; гард (`ThemeIndependenceTests`) держит кольца ядра свободными от
> пакетов тем, но унаследовать чужой язык теме ничто не мешает.

```csharp
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Theme.MaterialDesign3.Tokens;   // или Flare.Theme.FluentUI2.Tokens

public sealed class MyTheme : ITheme
{
    public string Id => "my-theme";
    public string DisplayName => "My Custom Theme";

    // Стартуем от полностью заполненного reference; переопределяем только нужные токены.
    public DesignTokens Design => MaterialDesign3Tokens.Design with
    {
        FocusRing = "2px solid var(--flare-color-primary)",
        Shape = MaterialDesign3Tokens.Design.Shape with { Medium = "6px" },
        Button = MaterialDesign3Tokens.Design.Button with { HeightMd = "2.5rem" },
        // ... только токены, отличающиеся от базы
    };

    public string DefaultPaletteId => "my-brand";
    public IReadOnlyList<string> StyleAssets => [
        "_content/MyApp/css/my-theme.css"
    ];
}
```

Если вам действительно нужна дизайн-система с нуля, без наследования от Material/Fluent, соберите
полный `DesignTokens` сами (задав каждую `required`-группу) - компилятор (CS9035) перечислит все
пропущенные токены.

### Тема поверх другой темы

Стили темы ограничены классом, который дает ее собственный id (`.flare-theme-md3-expressive`), поэтому
тема, построенная поверх другой, обязана продолжать отзываться на классы своих предков. Перечислять их
не нужно: тема называет родителя в `ITheme.Base`, а цепочку проходит Flare. Корневой элемент несет по
классу на каждое поколение, класс самой темы - первым:

```csharp
var md3e   = new MaterialDesign3ExpressiveTheme();
var better = md3e.Derive("md3e-better", styleAssets: ["_content/Acme/css/better.css"]);
var gold   = better.Derive("md3e-better-gold", styleAssets: ["_content/Acme/css/gold.css"]);

// <div class="flare-root flare-theme-md3e-better-gold flare-theme-md3e-better flare-theme-md3-expressive ...">
```

`Derive` ставит `Base` сам. `styleAssets` и `scriptAssets` **добавляются** после ассетов базы, поэтому
`gold` подключает стили Expressive, затем `better.css`, затем `gold.css`. Свои правила каждая тема
ограничивает своим id (`@scope (.flare-theme-md3e-better-gold) to (.flare-root:not(.flare-theme-md3e-better-gold))`).
Все классы стоят на одном элементе, и каждое правило выбирает один из них, поэтому специфичность
одинакова и решает порядок подключения: правило потомка побеждает правило предка для того же свойства.

Чтобы отказаться от стилей базы - например, раздавать со своего сервера шрифт, который база берет с
CDN, - передайте `inheritStyleAssets: false`: переданный список тогда заменяет их, а корень по-прежнему
несет класс базовой темы:

```csharp
var selfHosted = md3e.Derive("md3e-self-hosted",
    styleAssets: ["_content/Acme/css/roboto.css", "_content/Flare.Theme.MaterialDesign3Expressive/css/components.css"],
    inheritStyleAssets: false);
```

`FlareThemeBuilder.WithBase(parent)` делает то же для собранной темы, а тема, написанная классом,
реализует `Base` сама и ставит `StyleAssets` родителя перед своими:

```csharp
public sealed class GoldTheme : ITheme
{
    private static readonly ITheme Parent = new MaterialDesign3ExpressiveTheme();
    public ITheme? Base => Parent;
    public IReadOnlyList<string> StyleAssets => [.. Parent.StyleAssets, "_content/Acme/css/gold.css"];
    // Id, DisplayName, Design, DefaultPaletteId ...
}
```

`ThemeLineage.Ids(theme)` и `ThemeLineage.RootClasses(theme)` возвращают цепочку и ее классы; они
считаются один раз на экземпляр темы.

### JavaScript, которым владеет тема

`ScriptAssets` перечисляет модули, которые тема загружает один раз при активации, в том числе когда
она активна только для поддерева `FlareThemeScope`:

```csharp
public IReadOnlyList<string> ScriptAssets => ["_content/MyApp/js/my-renderer.js"];
```

Беритесь за него, только если CSS действительно не выражает нужный эффект - ни одной встроенной теме
он не понадобился. Модуль обязан опираться на свои публичные CSS-классы, а не на id темы, иначе он не
будет обслуживать производные от вашей темы; и он должен переносить загрузку в момент, когда его тема
не активна, потому что модули никогда не выгружаются.

## Регистрация темы

```csharp
// В Program.cs или Startup.cs
services.AddFlare(options =>
{
    options.DefaultTheme = new MyTheme();
    options.DefaultPalette = myBrandPalette;
});

// Или регистрация в рантайме
public void ConfigureThemeService(IThemeService themeService)
{
    themeService.RegisterTheme(new MyTheme());
    themeService.RegisterPalette(myBrandPalette);
}
```

## Создание палитры

### Из seed-цветов

```csharp
var palette = PaletteFactory.FromColors(
    id: "my-brand",
    name: "My Brand Colors",
    main: "#6750A4",      // цвет бренда
    background: "#FFFBFE" // опциональный фоновый оттенок
);
```

### Ручная палитра

```csharp
var palette = new Palette
{
    Id = "my-brand",
    Name = "My Brand",
    Source = "Custom",
    Light = new ColorScheme
    {
        Primary = "#6750A4",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#EADDFF",
        OnPrimaryContainer = "#21005D",
        // ... все 60+ цветовых ролей
    },
    Dark = new ColorScheme
    {
        Primary = "#D0BCFF",
        OnPrimary = "#381E72",
        PrimaryContainer = "#4F378B",
        OnPrimaryContainer = "#EADDFF",
        // ... все 60+ цветовых ролей
    }
};
```

### Цвета темы и палитры: приватные токены

Дизайн-язык иногда использует цвет, которого нет среди универсальных ролей `ColorScheme` (например,
`colorNeutralBackground1` у Fluent). Тема может завести собственный CSS-токен, но по правилу Flare он
обязан иметь **ролевое значение по умолчанию**, а точное значение темы живет в ее палитрах:

```csharp
// Тема: приватный токен по умолчанию ссылается на роль палитры.
["--flare-acme-panel"] = "var(--flare-color-surface-container-high)",
```

```csharp
// Встроенная палитра темы: точное значение дизайн-языка.
Tokens = new Dictionary<string, string>
{
    ["--flare-acme-panel"] = "#FFFFFF",
},
DarkTokens = new Dictionary<string, string>
{
    ["--flare-acme-panel"] = "#292929",
},
```

- Тема со своей палитрой сохраняет точный вид.
- Любая другая палитра, которая не знает этот ключ, получает ролевой default и автоматически
  следует своим нейтралям и статусам.
- `Tokens`, `DarkTokens` и `HighContrastTokens` - необязательные карты `Palette`. Ключи начинаются с
  `--flare-`; роли (`--flare-color-*`) задаются в `ColorScheme`, а не в карте.
- `HighContrastTokens` применяется только при собственной схеме `HighContrast`; иначе high contrast
  использует `DarkTokens`.
- Порядок CSS: темы пишутся раньше палитр, поэтому карта палитры побеждает. Внешний
  `Palette.StyleAsset` подключайте после стилей темы.
- Компонент не знает о палитре: он читает свой токен, тема дает роли, палитра переопределяет
  значения.

### Динамический цвет (палитра из акцента ОС)

Flare умеет в рантайме строить полную светлую + темную палитру из **акцентного цвета ОС/браузера** -
акцента Windows/macOS или Android Material You - читая его через CSS-системный цвет `AccentColor`.
Палитра генерируется генератором **активной темы** (MD3 tonal, Fluent ramp, ...), поэтому
подстраивается под выбранную тему и пересоздается при ее смене.

Включается один раз в `AddFlare`:

```csharp
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme = new MaterialDesign3ExpressiveTheme();
    opts.UseDynamicPalette = true;                  // регистрирует палитру "dynamic"
    opts.DynamicFallbackPalette = Md3Palettes.Violet; // готовая палитра, если акцент ОС недоступен
});
```

Если другая палитра по умолчанию не задана, динамическая становится палитрой по умолчанию. Иначе ее
можно выбрать в рантайме как обычную палитру (например, из переключателя палитр):

```csharp
await ThemeService.SetPaletteAsync(Palette.DynamicId);   // "dynamic"
```

`FlareThemeProvider` читает акцент при старте, перечитывает его при возврате фокуса в окно и при смене
light/dark в ОС, и пересоздает палитру новым генератором при смене темы - ничего дополнительно
подключать не нужно.

> **Важно - Chromium не отдает реальный акцент ОС.** Акцент берется из CSS-системного цвета
> `AccentColor`. Ради защиты от фингерпринтинга **Chrome и Edge возвращают фиксированный плейсхолдер**
> (`#0075FF`, одинаковый у всех пользователей в светлой и темной теме, даже в установленных PWA) вместо
> настоящего акцента Windows/macOS. Только **Firefox** (и движки, отдающие подлинный акцент) отражает
> реальный цвет ОС; в Android Chrome акцент отражает Material You. Flare считает этот плейсхолдер
> Chromium «акцент недоступен» и использует fallback ниже, поэтому динамическая палитра не показывает
> произвольный синий, одинаковый для всех. Более глубокого API «палитры из обоев» в вебе нет.

**Запасная палитра (fallback).** Когда акцент ОС недоступен (Chrome/Edge или старые движки без
`AccentColor`), задайте `DynamicFallbackPalette` - готовую палитру, чьи точные цвета примет
динамическая палитра вместо приближения. Это рекомендуемый вариант. Если нужен генерируемый fallback,
задайте вместо нее `DynamicPaletteFallbackSeed` (seed-цвет) - палитра построится из него по правилам
активной темы. Подлинный акцент (Firefox) все равно перекрывает любой fallback.

**Из своего seed.** Чтобы построить динамическую палитру из любого цвета (например, извлеченного из
изображения через `IFlareColorExtractor`), примените seed напрямую - он сгенерируется по правилам
активной темы:

```csharp
await ThemeService.ApplyDynamicPaletteAsync(new PaletteSeed("#3F51B5"));
```

## Система токенов

### Доступные token-записи

| Токен | Что задает |
|-------|------------|
| `ColorScheme` | Цветовые роли одного режима, включая surface-bright/dim и fixed-роли акцентов |
| `TypographyTokens` | Шрифт, размер, насыщенность, межстрочный интервал и трекинг каждого стиля текста |
| `ShapeTokens` | Шкала радиусов скругления |
| `ElevationTokens` | Шкала теней |
| `MotionTokens` | Длительности и кривые по ролям, появление и уход каждого семейства поверхностей |
| `StateTokens` | Слои hover, focus, pressed, dragged и disabled |
| `ButtonTokens` | Геометрия кнопки, подписи, фокус, выбранное состояние, гашение или перекраска в disabled |
| `ButtonGroupTokens` | Обе модели группы, по размерам |
| `ToggleButtonTokens` | Только сегментированный контейнер |
| `InputTokens` | Геометрия поля, поле темы по умолчанию, явные варианты filled и outlined, фокус и ошибка |
| `DialogTokens` | Поверхность, текст, тень, скругление, отступы и промежутки секций диалога, отступ кнопки закрытия и область действий |
| `DrawerTokens` | Навигационный drawer |
| `SnackbarTokens` | Поверхность, текст, действие, тень и геометрия снэкбара, поверхности error/success/warning/info |
| `MenuTokens` | Панель меню, пункты и группы |
| `TooltipTokens` | Поверхности, текст, тени и отступы обычной и расширенной подсказки |
| `PopoverTokens` | Поверхность, текст, тень и скругление поповера (его же использует панель выбора цвета) |
| `PickerTokens` | Поверхность панели выбора даты и времени, геометрия календаря |
| `DataGridTokens` | Таблицы данных |
| `CardTokens` | Варианты карточки, подъем при наведении и кольцо фокуса |
| `AvatarTokens` | Аватары |
| `ProgressTokens` | Индикаторы прогресса |
| `SwitchTokens` | Переключатели |
| `NavTokens` | Элемент навигации + индикатор |
| `RatingTokens` | Рейтинг (звезды) |
| `PaginationTokens` | Пагинация |
| `TimelineTokens` | Точка + коннектор таймлайна |
| `StepperTokens` | Круг + коннектор степпера |
| `TreeTokens` | Строки дерева |
| `CalendarTokens` | Сетка месяца/дней календаря |

Это репрезентативная выборка; полный набор записей токенов компонентов лежит в
`Flare.Abstractions/Tokens/Components/`. Литеральные члены записей объявлены `required`, поэтому
компилятор перечислит все пропущенные, если вы собираете `DesignTokens` с нуля. Члены со значением по
умолчанию из базовых токенов задавать не нужно.

### Семейство кнопки: на что обязана ответить ваша тема (0.16.0)

Кнопка несет больше решений, чем любой другой компонент, и три из них легко упустить, потому что они
проявляются только в состояниях, о которых можно не подумать заранее. Если вы наследуетесь от готовой
темы через `with { }`, рабочие ответы на все три достаются вам даром; если собираете `ButtonTokens` с
нуля - компилятор назовет каждый.

**1. Выбранная кнопка - это смена формы, а не только цвета.** Toggle-кнопка представляет собой
`FlareButton` с классом `flare-btn--selected` - тот же элемент, те же токены, - поэтому выбор описан в
`ButtonTokens`:

```csharp
// Material формулирует это как ОБМЕН: круглая становится квадратной, квадратная - круглой.
SelectedRadiusXs = "0.75rem",   // что берет круглая кнопка при выборе, по размерам
SelectedRadiusSm = "0.75rem",
SelectedRadiusMd = "1rem",
SelectedRadiusLg = "1.75rem",
SelectedRadiusXl = "1.75rem",
// ...и обратное направление - для кнопки, чья форма покоя является явным квадратом.
// Язык, который НЕ меняет форму при выборе, направляет это обратно на свой же квадратный радиус:
SelectedRadiusSquare = "var(--flare-shape-none)",
```

**2. У выбора есть цвет на каждый вариант, и один вариант отличается еще до всякого выбора.** Material
держит для переключателей отдельную цветовую таблицу - «the default and toggle buttons use different
colors», - поэтому каждый вариант называет, куда он попадает:

```csharp
ElevatedSelectedBg = "var(--flare-color-primary)",
ElevatedSelectedColor = "var(--flare-color-on-primary)",
FilledSelectedBg = "var(--flare-color-primary)",
FilledSelectedColor = "var(--flare-color-on-primary)",
TonalSelectedBg = "var(--flare-color-secondary)",
TonalSelectedColor = "var(--flare-color-on-secondary)",
OutlinedSelectedBg = "var(--flare-color-inverse-surface)",
OutlinedSelectedColor = "var(--flare-color-inverse-on-surface)",
// Filled - тот самый вариант, что отличается в НЕвыбранном состоянии: filled-переключатель в покое
// является нейтральным контейнером, а не акцентной заливкой, какой является filled-КНОПКА, иначе ряд
// вариантов читается как уже выбранный.
FilledUnselectedBg = "var(--flare-color-surface-container)",
FilledUnselectedColor = "var(--flare-color-on-surface-variant)",
// Запасная пара - для варианта без собственной записи (в таблице Material это только Text).
SelectedBg = "var(--flare-color-secondary-container)",
SelectedColor = "var(--flare-color-on-secondary-container)",
```

> **Ловушка, которую стоит назвать.** Направить все четыре варианта в один цвет безопасно только если
> ни один вариант в нем уже не покоится. Tonal-кнопка покоится на `secondary-container`, поэтому тема,
> отвечающая `secondary-container` на все варианты, делает выбранную tonal-кнопку неотличимой от
> невыбранной. Сверяйте цвет покоя каждого варианта с цветом, который вы выбрали для его выбранного
> состояния.

**3. Толщина обводки растет вместе с размером.** Штрих, читающийся волоском рядом с маленькой подписью,
рядом с крупной выглядит ниткой. Он резервируется у всех вариантов, а не только у outlined, поэтому
смена варианта никогда ничего не сдвигает:

```csharp
OutlineWidthXs = "1px", OutlineWidthSm = "1px", OutlineWidthMd = "1px",
OutlineWidthLg = "2px", OutlineWidthXl = "3px",
```

`ButtonGroupTokens` устроен по той же идее и описывает **две модели**. Стандартная группа - это
отдельные кнопки, стоящие рядом: она добавляет только зазор, потому что углы остаются собственными
углами кнопок. Связанная группа - это единый контрол со швами, и ей нужен весь словарь швов. Какие
семейства идут по размерам, следует из того, может ли ответить высота: капсула - это половина
собственной высоты сегмента, поэтому внешний и выбранный радиусы - по одному токену, а внутренние углы,
нажатые углы и стандартные зазоры - шкалы, которые язык дизайна выбирает свободно:

```csharp
StandardGapXs = "1.125rem", StandardGapSm = "0.75rem", StandardGapMd = "0.5rem",
StandardGapLg  = "0.5rem",  StandardGapXl = "0.5rem",
ConnectedGap = "0.125rem",              // одно значение на всех размерах
ConnectedOverlap = "0",                 // отрицательное стягивает сегменты на общую границу
ConnectedOuterRadius = "calc(var(--_flare-btn-height, var(--flare-btn-height-md)) / 2)",
ConnectedSelectedRadius = "calc(var(--_flare-btn-height, var(--flare-btn-height-md)) / 2)",
ConnectedInnerRadiusXs = "0.5rem",  /* ...Sm, Md, Lg, Xl */
ConnectedPressedRadiusXs = "0.25rem", /* ...Sm, Md, Lg, Xl */
ZActive = "1",
```

`--_flare-btn-height` - это локальная переменная, которую задает собственный размерный класс кнопки,
поэтому токен, ссылающийся на нее, разрешается по размеру, хотя написан один раз.

Наконец, `ToggleButtonTokens` теперь описывает **только** контейнер сегментированной
`FlareToggleGroup` - его рамку, два радиуса и линию между сегментами. Кнопки внутри являются кнопками и
читают все остальное из семейства кнопки, поэтому при переносе темы с версий до 0.16.0 высоты, отступы,
gap, радиусы, цвета покоя и прозрачность disabled, которые раньше жили там, удалены, а не перемещены:
ответы на них уже дает ваш `ButtonTokens`.

### Движение иконок: четыре токена и одна ловушка (0.18.0)

`IconTokens` - новая запись, и она `required`, поэтому тема, собранная с нуля, не скомпилируется, пока
не ответит на нее. Она описывает, что происходит при СМЕНЕ иконки (`FlareIconView.Morph` и
`FlareMorphIcon`), и не делает ничего, пока приложение не попросит переход, - так что тема без мнения
на этот счет может ее припарковать и идти дальше.

```csharp
internal static readonly IconTokens Icon = new()
{
    MorphDuration = "var(--flare-motion-duration-spring-fast)",
    MorphEasing = "var(--flare-motion-easing-spring-fast)",
    MorphScale = "0.6",     // насколько глиф уезжает в режиме Scale
    MorphRotate = "90deg",  // на какой угол он проворачивается в режиме Rotate
};
```

**Ловушка - это `MorphEasing`: он задает тайминг только ДВИЖЕНИЯ, но не затухания.** Разделение
существует потому, что сюда обычно ставят пружину, а пружина проскакивает цель: сглаженная доля больше
1 прогоняет прозрачность за ее конечную точку, затухание заканчивается примерно на трети пути, и
передача эстафеты между двумя глифами читается как хлопок, а не как переход. Затухание вместо этого
едет по `--flare-motion-easing-standard`, на который ваша тема уже ответила.

Два способа сказать «нет»:

```csharp
MorphDuration = "0s",    // смена иконок везде мгновенная, что бы ни просило приложение
MorphScale = "1",        // Scale и Rotate становятся чистым кроссфейдом: режимы остаются
MorphRotate = "0deg",    // доступны, но не навязывают движение, которого нет в вашем языке
```

Fluent UI 2 делает ровно второе - короткое затухание с замедлением и обе геометрические оси
припаркованы, потому что в этом языке у иконок нет проскока. Темы, производные от Material через
`with { }`, наследуют его значения, а поскольку те ссылаются на шкалу движения, а не на литералы,
каждая тема разрешает их через свои собственные пружины.

### Использование токенов в CSS

```css
/* Используйте var()-ссылки на токены */
.my-component {
    background: var(--flare-color-primary);
    color: var(--flare-color-on-primary);
    border-radius: var(--flare-shape-medium);
    padding: var(--flare-input-padding-md);
    font-family: var(--flare-typescale-body-large-font);
    transition: all var(--flare-motion-duration-state-change) var(--flare-motion-easing-standard);
}
```

## Валидация темы

```csharp
var validator = new ThemeValidator();
var errors = validator.Validate(myTheme);

if (errors.Count > 0)
{
    foreach (var error in errors)
        Console.WriteLine(error);
}
```

## Импорт/экспорт темы

```csharp
// Экспорт в JSON
string json = ThemeJsonSerializer.ExportTheme(myTheme);

// Импорт из JSON. Тема, экспортированная с родителем, собирается заново поверх темы с этим id из
// переданного списка; неизвестный родитель - ошибка, а не тема без своего CSS.
ITheme importedTheme = ThemeJsonSerializer.ImportTheme(json, themeService.Themes);

// Экспорт палитры
string paletteJson = ThemeJsonSerializer.ExportPalette(myPalette);

// Импорт палитры
Palette importedPalette = ThemeJsonSerializer.ImportPalette(paletteJson);
```

## Архитектура CSS

### Структура файлов

```
MyTheme/
+-- css/
|   +-- my-theme-base.css      # Базовый reset, импорты типографики
|   +-- components/
|       +-- button.css          # Доводки кнопки
|       +-- input.css           # Доводки полей ввода
|       +-- dialog.css          # Доводки диалога
|       +-- ...                 # Доводки прочих компонентов
```

Файлов может быть сколько угодно, но поставляйте их одним файлом стилей и указывайте в `StyleAssets`
только его. Каждая запись - это отдельный запрос, а приложению, которое пишет ссылки темы в свой head,
придется повторить каждую. Склеивать части через `@import` тоже не стоит: браузер узнает об импорте,
только когда уже загрузил файл, который его называет. Встроенные темы держат части в `wwwroot/css`,
перечисляют их в манифесте `components.imports.css` рядом с файлом проекта, а сборка склеивает их в
`wwwroot/css/components.css`.

### Базовый CSS

```css
/* my-theme-base.css */
@import url('https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600;700&display=swap');

/* Доводки конкретной темы */
.flare-theme-my-theme {
    --flare-typescale-body-large-font: 'Inter', sans-serif;
}
```

### Доводки компонентов

```css
/* components/button.css */
.flare-theme-my-theme .flare-btn {
    border-radius: var(--flare-shape-medium);
    font-family: var(--flare-typescale-label-large-font);
}
```

## Режим высокой контрастности

```csharp
var palette = new Palette
{
    Id = "my-brand",
    Name = "My Brand",
    Light = lightScheme,
    Dark = darkScheme,
    HighContrast = lightScheme with
    {
        // Цвета высокой контрастности (WCAG AAA): выводятся из полной схемы,
        // затем каждая роль поднимается до контраста >= 7:1
        Primary = "#000000",
        OnPrimary = "#FFFFFF",
    }
};
```

## Лучшие практики

1. **Используйте токены, а не зашитые значения** - все цвета, размеры и отступы должны ссылаться на CSS-переменные
2. **Следуйте BEM-нэймингу** - `flare-{component}__{element}--{modifier}`
3. **Тестируйте оба режима** - и светлый, и темный должны выглядеть хорошо
4. **Тестируйте RTL** - верстка должна работать в языках с письмом справа налево
5. **Валидируйте тему** - используйте `ThemeValidator` перед регистрацией
6. **Держите темы минимальными** - переопределяйте только нужное; остальное наследуйте из дефолтов
7. **Документируйте токены** - добавляйте XML-доки к кастомным token-записям
