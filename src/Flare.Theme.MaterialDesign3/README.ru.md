# Flare.Theme.MaterialDesign3

Тема Material Design 3 (базовая), светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor, вместе со встроенными палитрами MD3.

```sh
dotnet add package Flare.Theme.MaterialDesign3
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3Theme();
    opts.DefaultPalette = Md3Palettes.Violet;
});
// ...или зарегистрировать рядом с другими и переключать во время работы:
builder.Services.AddFlareTheme(new MaterialDesign3Theme());
// await ThemeService.SetThemeAsync("md3");
```

## Material 3 -> Flare

| Material 3 | Flare | Чем выбирается |
| :-- | :-- | :-- |
| Обычные кнопки (elevated, filled, tonal, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Elevated\|Filled\|Tonal\|Outlined\|Text"` |
| Toggle-кнопка | `FlareToggleButton` | `@bind-Toggled` |
| Группы кнопок (button groups) | `FlareButtonGroup` | по умолчанию standard; `Connected="true"` для connected-модели |
| FAB, малый и большой FAB | `FlareFloatingActionButton` | `Size="FabSize.Sm\|Md\|Lg"` |
| Extended FAB | `FlareFloatingActionButton` | FAB с подписью И ЕСТЬ расширенный: задайте `Label` |
| Иконочные кнопки | `FlareIconButton` | `Variant` повторяет варианты кнопки |
| Карточки (elevated, filled, outlined) | `FlareCard` | `Variant="CardVariant.Elevated\|Filled\|Outlined"` |
| Чипы (assist, filter, input, suggestion) | `FlareChip` | `Variant`, плюс `@bind-Selected` для filter и `Closable` для input |
| Checkbox / Radio / Switch | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Слайдеры | `FlareSlider` | `Range="true"` для двух ползунков |
| Текстовые поля (filled, outlined) | `FlareField` и типизированные поля | `Variant` |
| Меню | `FlareMenu` + `FlareMenuItem` | |
| Списки | `FlareList` + `FlareListItem` | |
| Диалоги (обычный, полноэкранный) | `FlareDialog` | `Size="DialogSize.FullScreen"` |
| Snackbar | `ISnackbarService` | внедряется через DI, разметки нет |
| Подсказки (plain, rich) | `FlareTooltip` | |
| Значки | `FlareBadge` | `Standalone` для голой пилюли |
| Индикаторы прогресса (линейный, круговой) | `FlareProgressLinear`, `FlareProgressCircular` | |
| Нижняя панель навигации | `FlareBottomNav` | |
| Навигационный рельс | `FlareNavMenu` | `Mode="NavMenuMode.Rail"` |
| Навигационная панель (standard, modal) | `FlareLayoutDrawer` | `Variant="DrawerVariant.Persistent\|Temporary\|Responsive"` |
| Верхняя панель приложения | `FlareLayoutAppBar` | |
| Вкладки (primary, secondary) | `FlareTabs` | `Variant="TabsVariant.Primary\|Underline"` |
| Поиск | `FlareCombobox` | |
| Выбор даты и времени | `FlareDatePicker`, `FlareDateRangePicker`, `FlareTimePicker` | |
| Разделитель | `FlareDivider` | |
| Карусель | `FlareCarousel` | пакет `Flare.Components.Carousel` |

## Базовая, а не Expressive

Этот пакет - M3 в том виде, в каком он был описан до обновления Expressive, и разница намеренная:

- **Один размер кнопки.** В собственной таблице Material «M3 против Expressive» указана единственная
  кнопка 40dp; ступени XS/M/L/XL приходят вместе с Expressive. Параметр `Size` работает и здесь -
  просто шаги мягче.
- **FAB - это базовый набор.** Small, baseline и large - 40/56/96dp с иконками 24/24/36dp и углами
  12/16/28dp; extended-FAB - это 56dp с отступом 16dp слева, 20dp справа и зазором иконка-подпись 12dp. Средняя
  ступень Expressive 80dp и крупные extended-размеры принадлежат теме Expressive.
- **Поля используют ту же сетку.** Решением Flare (2026-11-22) все элементы управления используют одну
  лестницу высот Xs..Xl: поля - 32/36/40/48/56, ровно как кнопки, поэтому кнопка и поле одного `Size`
  совпадают. Спека Material определяет одно поле 56dp, так что это сознательное отклонение Flare;
  шкала текста - часть того же расширения: на шаге Md по умолчанию действует BodyLarge, а более
  крупные шаги увеличивают текст вместе с высотой. У outlined-варианта сохранена таблица состояний
  спеки: hover и error-hover перекрашивают всю рамку, а disabled-рамка рисует on-surface с 12%, а не
  индикатор filled-поля 38%. Подпись по умолчанию стоит над well; `FloatingLabel="true"`
  воспроизводит плавающую подпись Material.
- **Панели выбора - это baseline-меню.** Триггеры Select, MultiSelect и Combobox - это поля темы, а
  открытый список - меню baseline M3: панель surface-container с углом 4dp, строки 48dp с прямыми
  углами, подписи LabelLarge и elevation 2. Выбранная строка берет пару selected из списка темы
  (secondary-container/on-secondary-container), а высоты триггеров остаются на общей сетке Xs..Xl.
- **Плоскости layout следуют ролям M3.** Карточки сохраняют роли контейнеров M3, радиус 12dp и
  elevation покоя, наведения и нажатия, а интерактивная карточка рисует hover-слой 8% и pressed-слой
  10%. `FlareLayout` - оболочка Flare без аналога в M3: ее панель 64dp на surface, drawer на
  surface-container-low без разделителя, а плавающий drawer затемняет страницу scrim темы (32%).
  Ширины оболочки - drawer 260px, рейл 56px, dense-панель 48px - уже, чем 360dp drawer и 80dp rail
  в M3, и задаются у экземпляра. Разделители получают inset 16dp, как inset divider в M3. У карточки
  нет собственных dragged и disabled состояний и нет слота иконки: drag принадлежит перетаскиваемому
  содержимому, disabled - контролам внутри, иконка - header-action или avatar. Ручки splitter и
  resizable - расширения Flare на геометрии M3 drag handle (gutter 24dp, grip 4x48dp, 12x52dp при
  нажатии).
- **Навигация - базовый набор M3.** Верхняя панель - small 64px с elevation 0 в покое (хост
  поднимает ее до 3, когда контент уходит под нее); плотная панель 48px - расширение Flare, а
  средняя 112px и большая 152px не моделируются. Drawer - 360px со строками 56px, нижняя
  навигация - 80px с индикатором 64x32, а рейл - свернутый drawer Flare, а не 80dp rail из M3.
  Вкладки - 48px с индикатором 3px у primary и 2px у secondary, а подпись неактивной вкладки под
  указателем поднимается до on-surface. Квадраты пагинации идут по той же лестнице Xs..Xl, что
  кнопки и поля (32/36/40/48/56px), а хлебные крошки - расширение Flare.
- **Представление следует ролям списка и таблицы M3.** Списки - базовые строки M3: 56px в одну
  линию, 72px в две, 48px dense, квадратные контейнеры и ведущая иконка 24px. DataGrid, таблица,
  дерево, timeline и stepper - расширения Flare на цветовых ролях M3 с собственной геометрией
  (глифы сортировки 18px, рейка resize 4px, рейка фильтра 3px; круг stepper 32px над коннектором
  2px; точка timeline 20px в колонке 32px; контролы дерева 24/20px). Графики - родные для Flare и
  берут базовый набор меток: линия 2, точки 2.5, торцы столбцов и ячейки 2, точка легенды
  0.625rem; Expressive-обработка живет в Expressive-теме.
- **Карусель - это M3-item во всю страницу.** Карусель Flare показывает один слайд на страницу,
  поэтому `surface`-контейнер M3 carousel item и угол 28dp ложатся на внешний viewport; focus
  ring - primary-кольцо темы 3px (спека item называет secondary-индикатор), а стрелки, точки и
  автопрокрутка - расширения Flare: карусель Material листается свайпом и не имеет ряда точек.
  State layers, обводки и pressed-elevation item относятся к интерактивным carousel item, которые
  одностраничная карусель Flare не моделирует.
- **Kanban-доска - расширение Flare.** В Material kanban нет, поэтому доска Flare берет карту
  ролей M3: колонки на surface-container-low с углом 12px, шапки на surface-container, карточки
  на surface с углом 8px и рамкой outline-variant, счетчик на outline-variant, теги на паре
  secondary-container. Карточка поднимается на elevation 2 под указателем; форма доски статична.
- **Gantt-диаграмма - расширение Flare.** В Material Gantt-вида нет, поэтому диаграмма Flare
  берет роли M3: ось и боковая панель на surface, шапки и клетки на surface-container-low, сетка
  и линии строк на outline-variant, рабочие полосы на primary/on-primary с углом 8px, summary -
  on-surface-variant на угле 4px, критический путь и маркеры - error/on-error, suggested и
  drop-подсветки - primary, кольцо выбора - tertiary. Каждое Gantt-переопределение падает на эти
  роли в точке использования; теме Gantt-значения не нужны.
- **Планировщик - расширение Flare.** В Material планировщика нет, поэтому календарь Flare
  проецирует роли M3: доска на surface с углом 12px, шапки и ресурсные колонки на
  surface-container-low, полоса all-day и фон выходных/неприемных часов на surface-container,
  события на primary-container с углом 8px и текстом on-primary-container, hover -
  secondary-container, today - secondary-container, линия now - error, сетка - outline-variant и
  outline.
- **Видеоплеер и подпись - расширения Flare.** В Material медиа-компонентов нет, поэтому плеер
  Flare носит инверсную пару: корень на inverse-surface (#322F35 в светлой теме) с углом 12px,
  текст и иконки inverse-on-surface, прогресс и его акцент в primary, select скорости на
  surface-container с рамкой outline-variant, время и скорость - body-small. Канвас подписи -
  поверхность surface в рамке outline с углом 8px и штрихом on-surface. Иконки контролов и
  слайдер громкости - пакетные токены с fallback на шкалу отступов.
- **Штрихкод - расширение Flare.** В Material линейного штрихкода нет, поэтому Flare рисует его
  scan-safe: полосы и подпись черным на белом фоне при любой теме, потому что перекрашенный
  символ может перестать сканироваться. Invalid-заглушка - тихая поверхность Material:
  surface-container с углом 8px и текстом on-surface-variant body-small, подпись - label-medium
  с расширенным трекингом штрихкода. Пара bar/ground - пакетный токен, приложение может его
  переопределить, но дефолт намеренно литеральный.
- **QR-код - расширение Flare.** В Material QR-генератора нет, поэтому символ Flare берет пару
  on-surface и surface темы через параметры `ForeColor` и `BackColor`: темные модули на светлом
  фоне в светлой теме и инверсная пара в темной - приложение, которому нужен строгий
  dark-on-light, задает пару явно. Fallback-надпись держит ту же пару размером body-small, а
  плашка иконки - surface со своим радиусом; оба размера - пакетные токены.
- **Редактор форматированного текста - расширение Flare.** В Material WYSIWYG-редактора нет,
  поэтому редактор Flare берет роли M3: рамка на surface с границей outline-variant 1px и углом
  12px, при фокусе - рамка primary с focus-ring; тулбар на surface-container-low с разделителями
  outline-variant и тулами на on-surface, которые на hover дают 12%, а активные - 16% primary с
  иконкой primary; контент - body-large на on-surface с placeholder on-surface-variant; input
  ссылки - body-small на surface в рамке outline, при фокусе - primary. Коробки тулов и подписи
  заголовков - пакетные токены на шкалах формы и типографики.
- **Transfer - расширение Flare.** В Material dual list box нет, поэтому transfer Flare берет роли
  M3: обе панели на surface с границей outline-variant 1px и углом 12px, шапки на
  surface-container-low под разделителем outline-variant, строки - body-medium на on-surface,
  которые на hover дают 8%, а выбранные - 16% primary с текстом primary; клавиатурный курсор и
  кольца фокуса - primary. Кнопки перемещения - outlined small кнопки темы, высоты списков и
  отступы фокуса - пакетные токены.
- **IDE-хром - расширение Flare.** В Material IDE нет, поэтому лента, tool panels, докинг,
  breadcrumb bar, formula bar, property grid, status bar и backstage берут роли M3: поверхности
  на surface и surface-variant, текст на on-surface и on-surface-variant, выбор и активные
  элементы на primary/on-primary, границы на outline-variant, угол extra-small 4px,
  типографика body-small/body-medium/label-small. Тема не называет ни одной переменной
  `--flare-ide-*`: геометрия хрома - per-instance слой с собственными живыми дефолтами.
- **Нет морфинга формы.** Нажатая кнопка не становится квадратнее, выбранная toggle-кнопка не меняет форму.
- **Иконочная кнопка - это кнопка 40dp из спеки.** Ступень Md по умолчанию - контейнер Material:
  круг 40dp с глифом 24dp. Остальные ступени - та же сетка Xs..Xl, что у всех элементов, узкие и
  широкие контентные боксы - фича Expressive, а selected-состояния следуют таблице красок Material
  (standard-переключатель делает глиф primary и не рисует контейнер).
- **Split button - расширение Flare.** В базовой M3 его нет, поэтому Flare строит пару из двух
  Material-кнопок: шов 2dp, собственные высоты и пилюльные радиусы темы, квадратный триггер по
  размеру caret и внутренние углы 4/4/4/8/12dp. Морф шва на hover/press - поведение Expressive и
  живет в той теме.
- **Toggle-кнопка - расширение Flare.** В базовой M3 нет отдельного тоггла; ближайшая спека -
  segmented buttons. Toggle Flare сохраняет форму кнопки при выборе (без обмена круг<->квадрат)
  и красит по таблице тогглов Material: tonal selected на secondary, unselected на тональном
  контейнере, filled selected на primary, unselected на surface-container.
- **Группа переключателей - это таблица segmented buttons.** Сегментированный контрол - капсула с
  рамкой 1px outline и разделителями, подписью `LabelLarge`, и его сегмент на Md равен 40dp -
  ровно высота segmented-кнопки из спеки. Выбранный сегмент - `secondary-container` с подписью
  `on-secondary-container`; невыбранный остается с прозрачным контейнером и нейтральной подписью
  `on-surface`, поэтому тональный цвет контента варианта не протекает на поверхность, на которой
  он не сидит.
- **Обратная связь - оверлейная семья M3.** Диалог - панель surface-container-high с углом 28dp и
  тенью уровня 3, заголовком headline-small, текстом body-medium и разделителем outline;
  полноэкранный пресет остается "почти на весь viewport" диалогом Flare, а не edge-to-edge
  контейнером M3. Snackbar - полоса inverse-surface с углом 4dp, действием inverse-primary и
  типографикой body-medium/label-large; severity-варианты, как и alert, берут статусные
  контейнеры - alert в M3 не существует и является расширением Flare. Прогресс идет по шкале M3
  4dp/40dp с baseline-таймингами; skeleton - заглушка на surface-variant с волной 12%, empty
  state - расширение Flare.
- **Нет волнистого прогресса** и пружинной анимации.

Если все это нужно - берите `Flare.Theme.MaterialDesign3Expressive`; палитры и цветовые роли общие,
поэтому переключение между ними меняет геометрию и движение, но не цвет.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
