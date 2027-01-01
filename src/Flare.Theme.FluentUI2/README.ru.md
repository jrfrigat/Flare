# Flare.Theme.FluentUI2

Тема Fluent UI 2, светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor.

```sh
dotnet add package Flare.Theme.FluentUI2
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts => opts.DefaultTheme = new FluentUI2Theme());
// ...или зарегистрировать и переключать во время работы:
builder.Services.AddFlareTheme(new FluentUI2Theme());
// await ThemeService.SetThemeAsync("fluent2");
```

## Цвета и палитры

Точные значения спеки Fluent для приватных токенов поверхностей, статусов и нейтралей живут в
палитрах этой темы (`Fluent2Palettes.Blue.Tokens`/`DarkTokens`, заданы на каждой встроенной палитре Fluent). Значения по умолчанию в теме ссылаются
на роли палитры, поэтому незнакомая Fluent палитра все равно перекрашивает эти поверхности;
производной теме больше не нужен override `ComponentColors` для них. Focus-кольца, disabled-палитра,
тени и прозрачность скрима остаются языком темы.

## Fluent UI 2 -> Flare

Fluent называет часть элементов иначе, чем Material, и в двух местах разделяет то, что Material
считает одним компонентом. В колонке Flare - сам компонент, в третьей - то, что заставляет его читаться
как Fluent, а не как Material.

| Fluent UI 2 | Flare | Чем выбирается |
| :-- | :-- | :-- |
| Button (primary, secondary, outline, subtle, transparent) | `FlareButton` | `Variant="ButtonVariant.Filled\|Tonal\|Outlined\|Text"` - «primary» это `Filled`, «subtle» это `Text` |
| Compound button | `FlareButton` | вторая строка содержимого внутри `ChildContent` |
| Toggle button | `FlareToggleButton` | `Variant`: `Default` = secondary, `Filled` = primary, `Outlined` = outline, `Text` = subtle; `Tonal` - расширение Flare |
| Сегментированный выбор | `FlareToggleGroup` | В Fluent v9 нет ButtonGroup: группировка - это `Toolbar`, а сегментированный выбор - радиогруппа toggle-кнопок панели; общая рамка - расширение Flare |
| Split button | `FlareSplitButton` | |
| Menu button | `FlareButton` + `FlareMenu` | |
| Card | `FlareCard` | |
| Badge / Counter badge / Presence badge | `FlareBadge`, `FlareAvatar` | присутствие - это точка статуса у `FlareAvatar` |
| Avatar / Avatar group | `FlareAvatar`, `FlareAvatarGroup` | |
| Checkbox / Radio group / Switch | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Slider | `FlareSlider` | |
| Input / Textarea | `FlareField`, `FlareTextArea` | |
| Combobox / Dropdown | `FlareCombobox`, `FlareSelect` | Combobox у Fluent редактируемый, Dropdown - нет |
| SpinButton | `FlareNumericField` | |
| Field (подпись, подсказка и валидация вокруг контрола) | `FlareField` | обвязка встроена, а не является отдельной оберткой |
| Menu / MenuItem | `FlareMenu`, `FlareMenuItem` | |
| Toolbar | `FlareToolbar` | |
| Dialog / Drawer | `FlareDialog`, `FlareLayoutDrawer` | |
| Popover / Tooltip | `FlarePopover`, `FlareTooltip` | |
| Toast | `ISnackbarService` | внедряется через DI, разметки нет |
| MessageBar | `FlareAlert` | |
| ProgressBar / Spinner | `FlareProgressLinear`, `FlareProgressCircular` | |
| TabList | `FlareTabs` | |
| Breadcrumb | `FlareBreadcrumb` | |
| Accordion | `FlareAccordion` | |
| DataGrid / Table | `FlareDataGrid`, `FlareTable` | |
| Tree | `FlareTreeView` | |
| Link | `FlareLink` | |
| Divider | `FlareDivider` | |
| Rating | `FlareRating` | |
| Persona | `FlareAvatar` + `FlareText` | отдельного компонента нет, собирается из этих |

## Что тема меняет помимо цвета

- **Дискретные заливки состояний, а не полупрозрачная пленка.** Там, где Material рисует наложение
  `currentColor` на прозрачности состояния, Fluent назначает плоскую заливку на каждое состояние через
  те же токены `--flare-state-*-layer`.
- **Disabled перекрашивается, а не гаснет.** Почти у каждого компонента здесь `DisabledOpacity` равна `1`,
  а работу делает плоская disabled-палитра, - Material же гасит весь элемент до 38%. Исключения
  сохраняют измеренную прозрачность: общий токен disabled-состояния равен `0.4`, а у пикера
  `DisabledOpacity` равна `0.3`.
- **Фокус - это обводка, сосуществующая с наведением**, поэтому тема ставит
  `--flare-state-focus-hover-layer` в свою hover-заливку, а не в focus-заливку.
- **Более прямые углы** и более плотная типографическая шкала, чем у обоих поколений Material.
- **Поля - это outline appearance из v9.** Рамка двухцветная: нейтральный боковой штрих 1px и более
  темный accessible-штрих по нижнему краю, углы 4px; на hover каждая половина переходит на свою
  ступень, а фокус рисует 2px brand-полосу под полем. Ошибочное поле красит всю рамку красным, но
  brand-полоса фокуса остается брендовой, а disabled-рамка использует единый disabled-штрих со всех
  сторон. Высоты - small/medium/large из v9 24/32/40px (Xs и Xl - расширения сетки Flare), текст
  следует caption1/body1/body2 (12/14/16px), а подпись стоит над полем, как в Field из Fluent;
  `FloatingLabel` - расширение Flare. Иконку поля Flare рисует одним размером 20px (medium redline),
  а не 16/20/24 по шагам.
- **Панели выбора - поверхность меню v9.** Триггеры Dropdown/Combobox - это input'ы темы, а
  открытый список - меню Fluent: панель 4px на surface-container с плотными нейтральными строками
  и подписями body-large. Выбранная строка берет нейтральную selected-пару Fluent
  (#EBEBEB/#242424 свет, #1F1F1F/#FFFFFF тьма), а высоты триггеров - 24/32/40 с расширениями Xs/Xl.
- **Карточки и разделители - поверхности v9.** Filled-карточка - это background1 (#FFFFFF/#292929) с
  shadow4 в покое и shadow8 на hover и при нажатии; варианты Flare `Elevated` и `Filled` читают
  ее. Tonal - filled-alternative (background2), а outline-appearance вообще не имеет контейнера:
  двигается только рамка (#D1D1D1 -> #C7C7C7 -> #B3B3B3 свет, #666666 -> #757575 -> #6B6B6B тьма).
  Размеры карточки берут радиусы v9 2/4/6px и padding 12px, а hover/pressed-контейнеры рисуются
  слоями Flare (4%/12% черного свет, 9.3% белого/24% черного тьма). `FlareLayout` и ручки splitter -
  расширения Flare: панель оболочки 64px с рамкой 1px, drawer 260px, а плавающий drawer затемняет
  страницу прозрачностью overlay темы (`--flare-fluent-overlay-opacity`: 0.4 свет / 0.5 тьма, с
  запасным 0.32, если переменная отсутствует). Разделители рисуют линию stroke2 1px с inset 12px. Двойное кольцо
  фокуса Fluent становится одной рамкой Flare 2px brand; своих disabled и selected карточек тема не
  рисует (параметр `Disabled` и selected-кольцо - расширения Flare), текст карточки остается в роли
  on-surface.
- **Панель приложения, вкладки и breadcrumb - навигационные поверхности v9.** Панель приложения -
  background1 (#FFFFFF/#292929) с рамкой темы 1px, и полоса приложения в оболочке `FlareLayout`
  лежит на той же плоскости. Подписи вкладок в покое - neutralForeground2 (#424242/#D6D6D6),
  выбранная - foreground1, а брендовую краску (#0F6CBD/#479EF5) несет только индикатор выбора;
  полоса не рисует разделитель, иконки вкладок - 20px. Hovered- и pressed-ступени индикатора в
  Fluent (`colorCompoundBrandStrokeHover`/`Pressed`) не смоделированы: индикатор сохраняет
  брендовую краску во всех состояниях, как в MD3. Кнопки страниц пагинации следуют лестнице кнопок
  24/24/32/40/48. Breadcrumb - собственный компонент Flare: текст элементов Label Large, текущий
  элемент on-surface, ссылки primary, а текстовый параметр `Separator` (по умолчанию `/`) в
  on-surface-variant; Fluent переопределяет только прозрачность hover ссылки (0.8) и разделителя (0.5).
- **Представление - набор списков и таблиц Fluent.** Несущие поверхности строк - это Flare: строки
  списка 56/72px с нейтральной selected-парой (#EBEBEB/#242424 свет, #1F1F1F/#FFFFFF тьма),
  строки дерева и ячейки грида получают state-заливки Fluent через те же токены, а таблица и грид
  держат компактную геометрию Flare (глифы сортировки 18px, рейка resize 4px, рейка фильтра 3px).
  Собственный List во Fluent по дизайну нестилизован, поэтому вид строки - заявление темы поверх
  нейтральной палитры; DataGrid, таблица, дерево, timeline и stepper - расширения Flare, а
  графики - родные для Flare с более тонкими и угловатыми метками на палитре темы.
- **Обратная связь - оверлейный набор Fluent.** Диалог и toast стоят на colorNeutralBackground1
  (#FFFFFF/#292929) - той же нейтральной плоскости, что и панель приложения, - с углом диалога
  8px и shadow64, шириной 600px по умолчанию и заголовком subtitle1, а подложка берет прозрачность
  оболочки (0.4 свет, 0.5 тьма). Toast держит padding 12px, угол 4px и shadow8, а действие красит
  брендом; severity-варианты snackbar, как и alert, - расширения Flare. Alert - это MessageBar:
  каждый intent красит статусный фон, рамку и иконку (info на neutralBackground3, error/warning/
  success на своих statusBackground1), а текст остается foreground1. Спиннеры идут по шкале
  Fluent - 24/28/32/36/44px со штрихами 2/3/4px и medium 32px как Md. Skeleton - заглушка на
  surface-variant, empty state - расширение Flare.
- **Карусель берет дефолтную нейтральную навигацию Fluent.** Точки - neutral foreground1 с
  непрозрачностью 60%, размером 8px, гаснут до 75% под указателем и до полной при нажатии;
  выбранная точка растет до 16px с углом 4px и сохраняет нейтральную заливку - opt-in
  brand-вариант `FlareCarousel` не выставляет. Кнопки-стрелки сидят на нейтральной
  alpha-подложке 50% с глифами foreground2 и без рамки, а корень не рисует контейнер: слайды
  несут background1. Nav-контейнер, которым Fluent оборачивает точки, и ряд точек под
  карточками не моделируются: Flare держит оверлейный ряд точек и стрелки поверх слайда.
- **Kanban-доска - расширение Flare.** В Fluent v9 доски нет, поэтому доска Flare берет
  нейтральные роли темы: колонки на surface-container-low (#F5F5F5) с углом 6px, шапки на
  surface-container (#EBEBEB), карточки на surface с углом 4px и рамкой outline-variant,
  счетчик на outline-variant, теги на нейтральной selected-паре (#EBEBEB/#242424). Тень hover
  карточки - level 2 Flare. Собственные карточки Fluent живут на colorNeutralBackground1
  (темный фон #292929, а не surface #1A1A1A), а token-запись add-on не входит в тему -
  приложение, которому нужна доска на background1, мапит `KanbanTokens`.
- **Gantt-диаграмма - расширение Flare.** В Fluent v9 Gantt-вида нет, поэтому диаграмма Flare
  берет роли темы: ось и боковая панель на surface, шапки и клетки на surface-container-low
  (#F5F5F5), сетка и линии строк на outline-variant (#E0E0E0), рабочие полосы на primary/
  on-primary (#0F6CBD) с углом 4px, summary - on-surface-variant (#616161), критический путь и
  маркеры - error (#B10E1C), suggested и drop - primary, кольцо выбора - tertiary (#8764B8).
  Собственные панели Fluent живут на colorNeutralBackground1 (темный фон #292929, а не surface
  #1A1A1A); token-запись add-on не входит в тему - приложение, которому нужна диаграмма на
  background1, мапит `GanttTokens`.
- **Планировщик - расширение Flare.** В Fluent v9 планировщика нет, поэтому календарь Flare берет
  роли темы: доска на surface с углом 6px, шапки на surface-container-low (#F5F5F5), полоса
  all-day и фон выходных на surface-container (#EBEBEB), события на primary-container (#CFE4F7)
  с углом 4px и текстом on-primary-container (#003966), hover - secondary-container (#EBEBEB),
  today - secondary-container, линия now - error (#B10E1C), сетка - outline-variant и outline.
  Hover нейтрально сереет событие под указателем, а собственные панели Fluent живут на
  colorNeutralBackground1 (#292929 в темной, не surface #1A1A1A); token-запись планировщика не
  входит в тему - приложение мапит `SchedulerTokens`.
- **Видеоплеер и подпись - расширения Flare.** В Fluent v9 медиа-компонентов нет, поэтому плеер
  Flare берет роли темы: корень на inverse-surface (#292929 в светлой теме) с углом 6px, текст и
  иконки inverse-on-surface, прогресс и его акцент в primary (#0F6CBD), select скорости на
  surface-container (#EBEBEB) с рамкой outline-variant, время и скорость - body-small. Канвас
  подписи - поверхность surface в рамке outline с углом 4px и штрихом on-surface. Собственные
  панели Fluent живут на colorNeutralBackground1 (#292929 в темной, не surface #1A1A1A), а
  подпись и селект следуют поверхностной лестнице; приложение, которому нужен тон панели, мапит
  `MediaTokens`. Иконки контролов и слайдер громкости - пакетные токены с fallback на шкалу
  отступов.
- **Штрихкод - расширение Flare.** В Fluent v9 линейного штрихкода нет, поэтому Flare рисует его
  scan-safe: полосы и подпись черным на белом фоне при любой теме, потому что перекрашенный
  символ может перестать сканироваться. Invalid-заглушка - нейтральная поверхность Fluent:
  surface-container (#EBEBEB) с углом 4px и текстом on-surface-variant (#616161) body-small,
  подпись - label-medium с расширенным трекингом штрихкода. Пара bar/ground - пакетный токен,
  приложение может его переопределить, но дефолт намеренно литеральный.
- **QR-код - расширение Flare.** В Fluent v9 QR-генератора нет, поэтому символ Flare берет пару
  on-surface и surface темы через параметры `ForeColor` и `BackColor`: темные модули на белом
  фоне в светлой теме и инверсная пара в темной - приложение, которому нужен строгий
  dark-on-light, задает пару явно. Fallback-надпись держит ту же пару размером body-small, а
  плашка иконки - surface со своим радиусом; оба размера - пакетные токены.
- **Редактор форматированного текста - расширение Flare.** В Fluent v9 WYSIWYG-редактора нет,
  поэтому редактор Flare берет нейтральные роли Fluent: рамка на surface с границей
  outline-variant 1px и углом 6px, при фокусе - рамка brand с focus-ring; тулбар на
  surface-container-low с разделителями outline-variant и тулами на on-surface, которые на hover
  дают 12%, а активные - 16% brand с иконкой brand; контент - body-large на on-surface с
  placeholder on-surface-variant; input ссылки - body-small на surface в рамке outline, при
  фокусе - brand. Коробки тулов и подписи заголовков - пакетные токены на шкалах формы и
  типографики.
- **Transfer - расширение Flare.** В Fluent v9 dual list box нет, поэтому transfer Flare берет
  нейтральные роли Fluent: обе панели на surface с границей outline-variant 1px и углом 6px,
  шапки на surface-container-low под разделителем outline-variant, строки - body-medium на
  on-surface, которые на hover дают 8%, а выбранные - 16% brand с текстом brand; клавиатурный
  курсор и кольца фокуса - brand. Кнопки перемещения - small кнопки темы, высоты списков и
  отступы фокуса - пакетные токены.
- **IDE-хром - расширение Flare.** В Fluent v9 IDE нет, поэтому лента, tool panels, докинг,
  breadcrumb bar, formula bar, property grid, status bar и backstage берут нейтральные роли
  Fluent: поверхности на surface и surface-variant, текст на on-surface и on-surface-variant,
  выбор и активные элементы на brand/on-brand, границы на outline-variant, угол extra-small 2px,
  типографика body-small/body-medium/label-small. Тема не называет ни одной переменной
  `--flare-ide-*`: геометрия хрома - per-instance слой с собственными живыми дефолтами.
- **Иконочная кнопка следует высотам элементов Fluent.** Small/medium/large - 24/32/40px с
  глифами 20/20/24px и углом 4px (официальная лестница icon-only), а сама кнопка - subtle
  appearance (вариант `Text` в Flare). Xs (24px с глифом 16px) и Xl (48px) - расширения Flare.
- **Переключатель отмечает checked-состояние по appearance Fluent.** Выбранный `Default` получает
  нейтральную selected-заливку и сохраняет нейтральную рамку 1px; `Outlined` сохраняет прозрачный
  фон и свою подпись, а рамку утолщает до 3px; текстовый `Text` с подписью получает subtle-selected
  заливку и нейтральную selected-подпись; `Filled` - брендовая заливка. `Tonal` и `Elevated` -
  расширения Flare, причем tonal-checked совпадает с accessible brand checked из Fluent.
  Собственный checked primary во Fluent на одну ступень темнее (`colorBrandBackgroundSelected`);
  Flare сохраняет свою mode-aware брендовую заливку, темная ступень которой - инвертированная рампа.
- **Группа переключателей - расширение Flare.** В Fluent v9 нет `ButtonGroup`: группировка - это
  `Toolbar`, а сегментированный выбор - `ToolbarRadioGroup` из `ToolbarToggleButton`, где каждая
  кнопка несет свою рамку. `FlareToggleGroup` рисует одну общую рамку 1px outline и разделители
  вокруг тех же toggle с углами темы 4px; выбранный сегмент берет краску secondary appearance
  (нейтральная selected-заливка и подпись), невыбранный - нейтральную подпись on-surface, так что
  группа читается как кнопки темы в контейнере, которого у Fluent нет.
- **Split button сохраняет анатомию Fluent из двух кнопок.** Основная кнопка и меню-кнопка 24px
  стоят вплотную с швом 1px, прямыми внутренними стыками и внешними углами 4px, на тех же
  высотах 24/32/40px, что и кнопки; chevron 12px на small и medium и 16px на large, как у меню-кнопки.
- **FAB - расширение Flare.** В Fluent v9 нет floating action button (действия живут в Toolbar
  или CommandBar), поэтому FAB Flare берет размеры иконок языка (20/20/24px), его углы 4/6/8px и
  шкалу elevation, а заливкой служит primary-container темы. Высоты 36/52/80px - это иконка плюс
  отступы, выбор Flare, а не redline Fluent.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
