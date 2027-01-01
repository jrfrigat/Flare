# Flare.Theme.LiquidGlass

Тема Liquid Glass (матовое стекло, слои глубины), светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor.

```sh
dotnet add package Flare.Theme.LiquidGlass
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts => opts.DefaultTheme = new LiquidGlassTheme());
// ...или зарегистрировать и переключать во время работы:
builder.Services.AddFlareTheme(new LiquidGlassTheme());
// await ThemeService.SetThemeAsync("liquid-glass");
```

## Цвета и палитры

Точные значения матовых заливок и свечения Liquid Glass живут в палитрах темы
(`LiquidGlassPalettes.Blue.Tokens`/`DarkTokens`, заданы на каждой встроенной палитре Liquid Glass). Значения по умолчанию в теме - смеси surface и primary
активной палитры, поэтому незнакомая палитра все равно перекрашивает стекло. Rim, sheen и плавающая
тень - это материал, они остаются точными.

## Liquid Glass -> Flare

Liquid Glass - это эстетика, а не каталог компонентов: полупрозрачные поверхности со слоями глубины и
бликом, в традиции платформ Apple. Отдельного словаря компонентов у нее нет, поэтому таблица ниже -
словарь элементов управления той платформы, которой принадлежит этот вид.

| Элемент платформы Apple | Flare | Примечания |
| :-- | :-- | :-- |
| Button (prominent, bordered, plain) | `FlareButton` | `Variant="ButtonVariant.Filled\|Outlined\|Text"` |
| Toggle (переключатель) | `FlareSwitch` | |
| Segmented control | `FlareButtonGroup` из `FlareToggleButton` | `Connected="true"` |
| Stepper | `FlareNumericField` | |
| Slider | `FlareSlider` | |
| Picker / Menu | `FlareSelect`, `FlareMenu` | |
| Search field | `FlareCombobox` | |
| Text field / Text editor | `FlareField`, `FlareTextArea` | |
| Sheet / Alert | `FlareDialog`, `IMessageBoxService` | |
| Popover | `FlarePopover` | |
| Toolbar | `FlareToolbar` | |
| Tab bar | `FlareBottomNav` | |
| Sidebar (NavigationSplitView) | `FlareLayoutDrawer` + `FlareNavMenu` | |
| List / Section | `FlareList`, `FlareCard` | |
| Disclosure group | `FlareAccordion`, `FlareCollapse` | |
| Progress view / Gauge | `FlareProgressLinear`, `FlareProgressCircular`, `FlareMeter` | |
| Badge | `FlareBadge` | |
| Date picker | `FlareDatePicker` | |

## Что тема меняет помимо цвета

- **Полупрозрачные капсулы с преломляющей кромкой** - световой градиентный блик поверх
  полупрозрачной заливки, плюс внутренний блик и мягкая цветная тень.
- **Никакого backdrop blur.** Это осознанно и ради производительности: глубина читается из слоев и
  блика, а не из `backdrop-filter`, который стоит одного прохода композитора на каждую поверхность.
- **Блик И ЕСТЬ обратная связь** - тема ставит токены слоя состояния в `transparent` и выражает
  наведение и нажатие насыщенностью и яркостью, а не наложением.
- **Жидкое сжатие при нажатии** (`scale(0.96)`) у всех вариантов кнопки.
- **Поля - translucent-well без рамки.** Мягкая внутренняя тень и скругленный радиус темы лежат на
  iOS-заливке (12% свет / 24% тьма), а фокус отвечает 1px акцентной рамкой и широким синим liquid
  glow. Hover не добавляет ни линии, ни заливки - отклик дает сама заливка; disabled-поле сохраняет
  ту же translucent-заливку без подчеркивания. Высоты - сетка Flare (28/36/44/52/60; Md - это
  44px iOS tap target), текст следует ей; подпись стоит над well, если не задан
  `FloatingLabel="true"`. Явные filled и outlined варианты сохраняют свои рамки как расширения Flare.
- **Панели выбора - это меню Liquid Glass.** Триггеры Select, MultiSelect и Combobox - это
  borderless-well темы, а открытый список - поверхность меню: панель 6px на стеклянном content-tint
  со строками 48px. Выбранная строка берет акцентный тон и акцентную подпись, а высоты триггеров
  остаются на сетке
  28/36/44/52/60.
- **Карточки - один стеклянный материал, и взаимодействие его не меняет.** Карточка - более
  прозрачное стекло: заливка, блик, кромка 1px и тень из преломляющего ободка сверху и снизу плюс
  float. Тень - это собственный elevation-токен карточки, поэтому покой, hover и нажатие рисуют один
  материал, а состояние читается через блик и акцентный wash. Исключение - text-карточка: без
  контейнера, кромки и тени. Карточки берут большой радиус стекла и padding 16px. `FlareLayout` и
  ручки splitter - расширения Flare: панель оболочки на плоскости surface, drawer на
  surface-container-low, плавающий drawer затемняет страницу scrim темы (32%), а splitter рисует
  gutter 8dp с grip 2x28dp. Разделители используют линию темы 1px outline-variant с inset 16px.
- **Навигация - стеклянный хром.** Панель приложения и нижняя tab bar - одна и та же
  полупрозрачная плоскость: surface 90% со sheen, рантом и float, без backdrop blur - глубина
  берется слоями, а не фильтром. Вкладки - iOS segmented control: матовая дорожка, выбранный
  сегмент - плавающая стеклянная pill на акцентном тинте, без подчеркивания. Sidebar сохраняет
  pill-индикатор, radius medium и акцентный тинт выделения. Tab bar - 64px, выбранный пункт
  окрашен акцентом, Material pill нет; safe area резервируется под полосой. Breadcrumb и
  пагинация - расширения Flare: кнопки страниц идут по лестнице темы (28/36/44/52/60, Md - это
  44px tap target) на стеклянных плитках, а hover breadcrumb берет акцент.
- **Представление - стеклянный список.** Шапки таблицы и грида - матовые полосы, строки
  получают акцентный тинт через общие стеклянные слои, а выбранная строка - полупрозрачный
  selected-слой под primary-подписью. Дерево (контролы 24/20px), timeline, stepper и родные для
  Flare графики берут палитру и радиусы темы; метки графиков остаются базовыми.
- **Карусель - расширение Flare.** В Liquid Glass карусели нет, поэтому карусель Flare несет
  стеклянную поверхность темы: карточный радиус 20px на плоскости surface, кнопки-стрелки на
  полупрозрачной подложке surface. Тема рисует стекло градиентами и рантами, а не через
  compositor-pass, поэтому стрелки держат ноль backdrop blur; выбранная точка берет акцент.
- **Kanban-доска - расширение Flare.** В Liquid Glass kanban нет, поэтому доска Flare несет
  стеклянную поверхность темы: колонки на surface-container-low (#FBFBFD) с непрерывным углом
  14px и рамкой 1px outline-variant, шапки на surface-container (#F2F2F7), карточки на surface
  (#FFFFFF) с углом 10px, счетчик на outline-variant, теги на нейтральной паре контейнеров
  (#E9E9EB/#1C1C1E). Карточка поднимается на общую тень level-2; слои rim и sheen остаются у
  компонентов, которые их рисуют.
- **Gantt-диаграмма - расширение Flare.** В Liquid Glass Gantt-вида нет, поэтому диаграмма Flare
  несет стеклянную поверхность темы: ось и боковая панель на surface (#FFFFFF), шапки и клетки
  на surface-container-low (#FBFBFD), сетка и линии строк на outline-variant (#E5E5EA), рабочие
  полосы на primary/on-primary (#007AFF) с углом 10px, summary - on-surface-variant (#6C6C70) на
  угле 6px, критический путь - error (#FF3B30), suggested и drop - primary, кольцо выбора -
  tertiary (#AF52DE). Диаграмма - плоское стекло; слои rim и sheen остаются у компонентов,
  которые их рисуют.
- **Планировщик - расширение Flare.** В Liquid Glass планировщика нет, поэтому календарь Flare
  несет стеклянную поверхность темы: доска на surface (#FFFFFF) с непрерывным углом 14px, шапки
  на surface-container-low (#FBFBFD), полоса all-day и фон выходных на surface-container
  (#F2F2F7), события на primary-container (#D6E9FF) с углом 10px и текстом on-primary-container
  (#003E80), hover - secondary-container (#E9E9EB), today - secondary-container, линия now -
  error (#FF3B30), сетка - outline-variant (#E5E5EA) и outline. Календарь - плоское стекло; rim
  и sheen остаются у компонентов, которые их рисуют.
- **Видеоплеер и подпись - расширения Flare.** В Liquid Glass медиа-компонентов нет, поэтому
  плеер Flare несет стеклянную поверхность темы: корень на inverse-surface (#2C2C2E в светлой
  теме) с углом 14px, текст и иконки inverse-on-surface, прогресс и его акцент в primary
  (#007AFF), select скорости на surface-container (#F2F2F7) с рамкой outline-variant, время и
  скорость - body-small. Канвас подписи - поверхность surface в рамке outline с углом 10px и
  штрихом on-surface. Плеер и подпись - плоское стекло; rim и sheen остаются у компонентов,
  которые их рисуют. Иконки контролов и слайдер громкости - пакетные токены с fallback на шкалу
  отступов.
- **Штрихкод - расширение Flare.** В Liquid Glass линейного штрихкода нет, поэтому Flare рисует
  его scan-safe: полосы и подпись черным на белом фоне при любой теме, потому что перекрашенный
  символ может перестать сканироваться. Invalid-заглушка - плоское стекло: surface-container
  (#F2F2F7) с углом 10px и текстом on-surface-variant (#6C6C70) body-small, подпись -
  label-medium с расширенным трекингом штрихкода; rim и sheen остаются у компонентов, которые
  их рисуют. Пара bar/ground - пакетный токен, приложение может его переопределить, но дефолт
  намеренно литеральный.
- **QR-код - расширение Flare.** В Liquid Glass QR-генератора нет, поэтому символ Flare берет
  пару on-surface и surface темы через параметры `ForeColor` и `BackColor`: темные модули на
  белом фоне в светлой теме и инверсная пара в темной - приложение, которому нужен строгий
  dark-on-light, задает пару явно. Fallback-надпись держит ту же пару размером body-small, а
  плашка иконки - surface со своим радиусом; оба размера - пакетные токены. Символ остается
  плоским: rim и sheen остаются у компонентов, которые их рисуют.
- **Редактор форматированного текста - расширение Flare.** В Liquid Glass WYSIWYG-редактора нет,
  поэтому редактор Flare берет роли темы: рамка на surface с границей outline-variant 1px и углом
  14px, при фокусе - рамка primary с focus-ring; тулбар на surface-container-low с разделителями
  outline-variant и тулами на on-surface, которые на hover дают 12%, а активные - 16% primary с
  иконкой primary; контент - body-large на on-surface с placeholder on-surface-variant; input
  ссылки - body-small на surface в рамке outline, при фокусе - primary. Рамка остается плоской:
  rim и sheen остаются у компонентов, которые их рисуют; коробки тулов и подписи заголовков -
  пакетные токены.
- **Transfer - расширение Flare.** В Liquid Glass dual list box нет, поэтому transfer Flare берет
  роли темы: обе панели на surface с границей outline-variant 1px и углом 14px, шапки на
  surface-container-low под разделителем outline-variant, строки - body-medium на on-surface,
  которые на hover дают 8%, а выбранные - 16% primary с текстом primary; клавиатурный курсор и
  кольца фокуса - primary. Панели остаются плоскими: rim и sheen остаются у компонентов, которые
  их рисуют; кнопки перемещения - small кнопки темы, высоты списков и отступы фокуса - пакетные
  токены.
- **IDE-хром - расширение Flare.** В Liquid Glass IDE нет, поэтому лента, tool panels, докинг,
  breadcrumb bar, formula bar, property grid, status bar и backstage берут роли темы: поверхности
  на surface и surface-variant, текст на on-surface и on-surface-variant, выбор и активные
  элементы на primary/on-primary, границы на outline-variant, угол extra-small 6px, типографика
  body-small/body-medium/label-small. Хром остается плоским: rim и sheen остаются у компонентов,
  которые их рисуют; тема не называет ни одной переменной `--flare-ide-*`.
- **Обратная связь - стеклянный оверлей.** Диалог - стеклянная панель на content-tint: тинт,
  sheen, кромка 1px и тень rim-plus-float, крупный угол 28px; snackbar - более темная стеклянная
  капсула с углом 20px и рантом; alert - капсула 20px без рамки с тем же sheen и inset-рантом.
  Полосы прогресса - глянцевые дорожки 6px, кольцо держит штрих 4px с плоским butt-концом.
  Skeleton - заглушка на surface-variant, empty state - расширение Flare; severity-варианты
  snackbar тоже.
- **FAB - полностью круглая стеклянная сфера**: круг на каждой квадратной ступени и капсула в
  extended, с бликом, преломляющей кромкой и сжатием темы при нажатии (единственный шаг, который
  сжимается сильнее - до 0.94).
- **Иконочная кнопка - стеклянный круг.** Она берет радиус-пилюлю кнопки на каждой ступени (круг
  вокруг одиночного глифа), размеры глифов 16/18/20/22/24px и те же блик и сжатие 0.96, что и
  остальные кнопки.
- **Переключатель - стеклянная капсула семейства кнопок.** Своего toggle у Liquid Glass нет:
  переключатель Flare - стеклянная капсула с бликом, ободком и squash 0.96 при нажатии; при выборе
  она остается капсулой. Выбор - акцентная заливка у tonal, outlined и elevated, блик остается
  сверху; filled-toggle в покое стоит на нейтральном surface-container. Connected-группа
  `FlareButtonGroup` из `FlareToggleButton` - это segmented control из таблицы соответствий.
- **Группа переключателей - расширение Flare.** `FlareToggleGroup` - это собственный контрол Flare
  с рамкой, а не connected-группа выше; он держит стеклянную капсулу на обеих осях: и
  горизонтальный, и вертикальный ряд - пилюля с рамкой 1px outline и разделителями, а выбранный
  сегмент берет акцентную пару. Блик принадлежит приподнятым поверхностям кнопок, поэтому сегменты
  остаются плоскими внутри рамки.
- **Split button - две стеклянные половинки.** Шов 2px разделяет основное действие и меню-кнопку
  32px; внутренние стыки прямые, внешние края сохраняют стеклянную пилюлю, chevron 14-16px.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
