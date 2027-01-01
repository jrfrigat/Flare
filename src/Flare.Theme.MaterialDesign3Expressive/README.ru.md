# Flare.Theme.MaterialDesign3Expressive

Тема Material Design 3 (Expressive), светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor, вместе со встроенными палитрами MD3.

```sh
dotnet add package Flare.Theme.MaterialDesign3Expressive
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3ExpressiveTheme();
    opts.DefaultPalette = Md3Palettes.Violet;
});
// ...или зарегистрировать рядом с другими и переключать во время работы:
builder.Services.AddFlareTheme(new MaterialDesign3ExpressiveTheme());
// await ThemeService.SetThemeAsync("md3-expressive");
```

## Material 3 Expressive -> Flare

Expressive - это не отдельный набор компонентов, а тот же M3 с более широкой осью размеров, формой,
реагирующей на взаимодействие, и более пружинистой анимацией. Поэтому таблица ниже - это таблица M3,
а раздел после нее говорит, что эта тема делает сверх базовой.

| Material 3 | Flare | Чем выбирается |
| :-- | :-- | :-- |
| Обычные кнопки (elevated, filled, tonal, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Elevated\|Filled\|Tonal\|Outlined\|Text"` |
| Размеры кнопок (XS-XL) | `FlareButton` | `Size` - все пять ступеней принадлежат Expressive; в базовом M3 кнопка одна |
| Toggle-кнопка | `FlareToggleButton` | `@bind-Toggled`; выбор меняет форму круглая<->квадратная |
| Группы кнопок (standard, connected) | `FlareButtonGroup` | `Connected`, `Vertical` |
| Segmented buttons | `FlareButtonGroup` из `FlareToggleButton` | `Connected="true"` |
| FAB, малый и большой FAB | `FlareFloatingActionButton` | `Size="FabSize.Sm\|Md\|Lg"` |
| Extended FAB | `FlareFloatingActionButton` | FAB с подписью И ЕСТЬ расширенный: задайте `Label` |
| FAB-меню | `FlareFloatingActionMenu` + `FlareFloatingActionMenuItem` | |
| Иконочные кнопки | `FlareIconButton` | `Variant` повторяет варианты кнопки |
| Split button | `FlareSplitButton` | |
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
| Индикаторы прогресса (линейный, круговой) | `FlareProgressLinear`, `FlareProgressCircular` | для Expressive-волны добавьте `Class="@Flare.Css.Classes.Md3e.Progress.Wavy"` |
| Нижняя панель навигации | `FlareBottomNav` | |
| Навигационный рельс | `FlareNavMenu` | `Mode="NavMenuMode.Rail"` |
| Навигационная панель (standard, modal) | `FlareLayoutDrawer` | `Variant="DrawerVariant.Persistent\|Temporary\|Responsive"` |
| Верхняя панель приложения | `FlareLayoutAppBar` | |
| Вкладки (primary, secondary) | `FlareTabs` | `Variant="TabsVariant.Primary\|Underline"` |
| Поиск | `FlareCombobox` | |
| Выбор даты | `FlareDatePicker`, `FlareDateRangePicker` | |
| Выбор времени | `FlareTimePicker` | |
| Карусель | `FlareCarousel` | пакет `Flare.Components.Carousel` |
| Разделитель | `FlareDivider` | |
| Bottom sheet / side sheet | `FlareDialog` | `Size="DialogSize.FullWidth"` плюс размещение |
| Панель команд | `FlareToolbar` | |

Из перечисленного не пропущено ничего, но Flare добавляет многое, чего M3 не описывает (таблица
данных, дерево, kanban, ribbon, конструктор запросов). Они берут цвет и форму из тех же токенов -
просто сравнивать их с Material не с чем.

## Что тема меняет помимо цвета

- **Шкала размеров - как в спецификации**: 32/40/56/96/136dp для кнопок, а не пять мягких ступеней.
- **Лестница FAB - это шкала спеки small/baseline/large** (40/56/96dp, иконки 24/24/36dp), и
  extended-FAB растет вместе с ней: small рисует подпись 16dp/500 с зазором 8dp и отступами 16dp
  по бокам; baseline сохраняет label-large 14dp/500 с зазором 12dp, 16dp слева и 20dp справа; на
  шаге 96dp отступы по бокам 28dp, зазор 16dp и подпись headline-small 24dp/400. Новая средняя
  ступень Expressive 80dp - единственный размер, который не выставляет `FabSize`: три ступени
  появились раньше, а Material Web тоже предлагает только small/medium/large.
- **Меню FAB использует pill-действия в primary-container.** Каждое действие - pill высотой 56dp
  с иконкой 24dp, подписью 16dp/500, отступами 24dp слева и справа и зазором 4dp между
  действиями; открытый триггер становится primary-кнопкой закрытия 56dp с иконкой 20dp.
- **Поля следуют той же шкале.** Высоты полей Xs..Xl равны высотам кнопок Expressive
  (32/40/56/96/136), а не единственному полю 56dp из спеки Material; это сознательное отклонение
  Flare (2026-11-22), чтобы кнопка и поле одного `Size` не прыгали. Шаг Md - это поле 56dp из
  спеки, поэтому он сохраняет текст BodyLarge и горизонтальный inset 16dp. Подпись поля по
  умолчанию стоит над well; `FloatingLabel="true"` воспроизводит плавающую подпись Material, которая
  поднимается при фокусе. У явного outlined-варианта hover и disabled перекрашивают всю рамку, как
  в спеке.
- **Форма реагирует на взаимодействие**: нажатая кнопка становится квадратнее, выбранная toggle-кнопка
  меняет форму на противоположную, и обе - на пружине, а не на линейном easing.
- **Toggle-кнопка использует таблицу тогглов Material.** Selected - это не краска самой кнопки:
  filled и elevated дают primary, tonal - secondary, outlined инвертируется, а standard делает
  глиф primary; unselected filled сидит на surface-container, unselected tonal сохраняет
  тональный контейнер.
- **Группа переключателей остается segmented control из baseline.** Expressive заменил segmented
  buttons на connected button group, и Flare реализует эту геометрию через `FlareButtonGroup` из
  `FlareToggleButton` (`Connected="true"`). `FlareToggleGroup` остается segmented control, который
  Flare выпускает с самого начала: капсула с рамкой 1px outline и разделителями, выбранный сегмент
  залит `secondary-container`, - без зазора 2dp connected-группы, ее внутренних углов 8dp в покое и
  pill-формы выбранного сегмента. Высоты следуют той же лестнице кнопок Xs..Xl (Md = 56px), а не
  отдельному размеру segmented-кнопки.
- **Явная `Shape="Square"` - скругленный квадрат** (12/12/16/28/28dp по размерам), квадратная форма
  контейнера из спеки; острые углы остаются другим темам. Иконочные кнопки также дают узкий и широкий
  контентные боксы спеки через `FlareIconButton.Width`.
- **Группа кнопок обменивается шириной при нажатии**: нажатый сегмент растет, соседние отдают ровно
  столько же, поэтому ширина самой группы не меняется.
- **Панели выбора - поверхность меню.** Триггеры Select, MultiSelect и Combobox - это поля темы, а
  открытый список - меню Expressive: панель 16dp, строки 44px с углом 4px и ролевой подписью меню,
  так что dropdown читается как меню. Выбранная строка рисуется парой selected из списка темы
  (secondary-container/on-secondary-container), а высоты триггеров остаются на общей сетке Xs..Xl
  кнопок и полей.
- **Плоскости layout следуют ролям M3.** Карточки сохраняют роли контейнеров M3, радиус 12dp и
  elevation покоя и наведения, а интерактивная карточка теперь рисует и pressed-слой Material и
  возвращает тень покоя, пока нажата. `FlareLayout` - оболочка Flare без аналога в M3: ее панель -
  surface-панель высотой 64dp, drawer - плоскость surface-container-low без разделителя, а
  плавающий drawer затемняет страницу scrim темы (32%). Ширины оболочки - drawer 260px, рейл 56px,
  dense-панель 48px - сознательно уже, чем 360dp drawer и 80dp rail в M3, и задаются у экземпляра.
  Разделители получают inset 16dp, как inset divider в M3. У карточки нет собственных dragged и
  disabled состояний и нет слота иконки: drag принадлежит перетаскиваемому содержимому, disabled -
  контролам внутри, иконка - header-action или avatar. Ручки splitter и resizable - расширения
  Flare на геометрии M3 drag handle (gutter 24dp, grip 4x48dp, 12x52dp при нажатии).
- **Навигация следует поверхностям M3.** Верхняя панель в покое стоит на elevation 0 - M3
  поднимает ее до 3, когда контент уходит под нее, и это задает хост через `Elevation`; ее
  плотная панель 48px - расширение Flare, а средняя 112px и большая 152px не моделируются.
  Нижняя навигация - панель Expressive 64px с индикатором 56px, drawer - 360px со строками
  56px, а рейл - свернутый drawer Flare, а не 80dp rail из M3. Вкладки - 48px с индикатором 3px
  у primary и 2px у secondary; вкладка с иконкой и подписью сохраняет inline-раскладку Flare на
  48px вместо стековой 64px из M3. Квадраты пагинации идут по той же лестнице Xs..Xl, что
  кнопки и поля (32/40/56/96/136px), а хлебные крошки - расширение Flare.
- **Представление следует ролям списка и таблицы, а несущие поверхности - собственные Flare.**
  Списки - это строки M3: 56px в одну линию, 72px в две, 48px dense - с ведущей иконкой 24px;
  строка Expressive в покое стоит на угле 4px, под указателем округляется до 12px, а при фокусе,
  нажатии и выборе - до 16px. DataGrid, таблица, дерево, timeline и stepper - расширения Flare: они
  берут цветовые роли M3, углы и типографику темы и задают собственную геометрию (глифы
  сортировки 18px, рейка resize 4px, рейка фильтра 3px; круг stepper 32px над коннектором 2px;
  точка timeline 20px в колонке 32px; контролы дерева 24/20px). Графики - родные для Flare и
  несут Expressive-обработку: линия 3, точки 3.5, торцы столбцов 6, ячейки 4 и точка легенды
  0.75rem.
- **Карусель - это M3-item во всю страницу.** Карусель Flare показывает один слайд на страницу,
  поэтому `surface`-контейнер item и угол 28dp ложатся на внешний viewport; переход слайда идет
  на Expressive-токенах движения, а стрелки, точки и автопрокрутка - расширения Flare: карусель
  Material листается свайпом и не имеет ряда точек. Focus ring - primary-кольцо темы 3px (спека
  item называет secondary-индикатор), а state layers, обводки и pressed-elevation item относятся
  к интерактивным item, которые одностраничная карусель Flare не моделирует.
- **Kanban-доска - расширение Flare.** В Material kanban нет, поэтому доска Flare берет карту
  ролей темы: колонки стоят на surface-container-low с углом 12px, шапки - на surface-container,
  карточки - на surface с углом 8px и рамкой outline-variant, счетчик - на outline-variant,
  теги - на паре secondary-container. Карточка поднимается на elevation 2 под указателем; доска
  сохраняет форму во всех состояниях, в отличие от Expressive-контролов с морфингом.
- **Gantt-диаграмма - расширение Flare.** В Material Gantt-вида нет, поэтому диаграмма Flare
  берет роли темы: ось и боковая панель на surface, шапки и клетки на surface-container-low,
  сетка и линии строк на outline-variant, рабочие полосы на primary/on-primary с углом 8px,
  summary - on-surface-variant на угле 4px, критический путь и маркеры - error/on-error,
  suggested и drop-подсветки - primary, кольцо выбора - tertiary (#7D5260). Каждое
  Gantt-переопределение падает на эти роли в точке использования; теме Gantt-значения не нужны.
- **Планировщик - расширение Flare.** В Material планировщика нет, поэтому календарь Flare
  проецирует роли темы: доска на surface с углом 12px, шапки и ресурсные колонки на
  surface-container-low, полоса all-day и фон выходных/неприемных часов на surface-container,
  события на primary-container с углом 8px и текстом on-primary-container, hover -
  secondary-container, today - secondary-container, линия now - error, сетка - outline-variant и
  outline. Виды month, agenda, time-grid и ресурсный timeline используют одну карту.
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
  поэтому редактор Flare берет роли темы: рамка на surface с границей outline-variant 1px и углом
  12px, при фокусе - рамка primary с focus-ring; тулбар на surface-container-low с разделителями
  outline-variant и тулами на on-surface, которые на hover дают 12%, а активные - 16% primary с
  иконкой primary; контент - body-large на on-surface с placeholder on-surface-variant; input
  ссылки - body-small на surface в рамке outline, при фокусе - primary. Коробки тулов и подписи
  заголовков - пакетные токены на шкалах формы и типографики.
- **Transfer - расширение Flare.** В Material dual list box нет, поэтому transfer Flare берет роли
  темы: обе панели на surface с границей outline-variant 1px и углом 12px, шапки на
  surface-container-low под разделителем outline-variant, строки - body-medium на on-surface,
  которые на hover дают 8%, а выбранные - 16% primary с текстом primary; клавиатурный курсор и
  кольца фокуса - primary. Кнопки перемещения - outlined small кнопки темы, высоты списков и
  отступы фокуса - пакетные токены.
- **IDE-хром - расширение Flare.** В Material IDE нет, поэтому лента, tool panels, докинг,
  breadcrumb bar, formula bar, property grid, status bar и backstage берут роли темы:
  поверхности на surface и surface-variant, текст на on-surface и on-surface-variant, выбор и
  активные элементы на primary/on-primary, границы на outline-variant, угол extra-small 4px,
  типографика body-small/body-medium/label-small. Тема не называет ни одной переменной
  `--flare-ide-*`: геометрия хрома - per-instance слой с собственными живыми дефолтами.
- **Углы шва split-кнопки следуют шкале спеки.** Половинки стоят через 2dp; углы шва в покое
  4/4/4/8/12dp, на hover и press растут до 8/12/12/20/20dp, а внешний край остается круглым;
  открытый триггер становится полным кругом. Внутренний отступ основной кнопки подрезан на двух
  младших ступенях (12/10 и 16/12).
- **Обратная связь - оверлейная семья M3 и статусные поверхности Flare.** Диалог - панель
  surface-container-high с углом 28dp и тенью уровня 3, заголовком headline-small, текстом
  body-medium и разделителем outline; полноэкранный пресет остается "почти на весь viewport"
  диалогом Flare, а не edge-to-edge full-screen контейнером M3. Snackbar - полоса inverse-surface
  с углом 4dp, действием inverse-primary и типографикой body-medium/label-large; severity-варианты,
  как и alert, берут статусные контейнеры - alert в M3 не существует и является расширением
  Flare. Прогресс идет по шкале M3 4dp/40dp, а Expressive-волна - собственный индикатор темы
  поверх нее; skeleton - заглушка на surface-variant с волной 12%, empty state - расширение Flare.
  Пружинные примитивы анимации (`MotionTokens.EasingSpring*`) относятся к тому же
  Expressive-слою.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
