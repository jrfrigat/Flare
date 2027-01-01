# Flare.Theme.MaterialDesign2

Тема Material Design 2, светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor, вместе со встроенными палитрами MD2.

```sh
dotnet add package Flare.Theme.MaterialDesign2
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign2Theme();
    opts.DefaultPalette = Md2Palettes.Purple;
});
// ...или зарегистрировать рядом с другими и переключать во время работы:
builder.Services.AddFlareTheme(new MaterialDesign2Theme());
// await ThemeService.SetThemeAsync("md2");
```

## Material 2 -> Flare

Словарь M2 меньше, чем у M3, поэтому в нескольких строках один компонент M2 ложится на компонент
Flare, который обслуживает и понятие из M3. Там, где M2 и M3 расходятся в названии, указано название M2.

| Material 2 | Flare | Чем выбирается |
| :-- | :-- | :-- |
| Кнопки (contained, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Filled\|Outlined\|Text"` - «contained» это `Filled` |
| Toggle-кнопки | `FlareToggleButton`, `FlareButtonGroup` | `Variant="ButtonVariant.Outlined"` - это toggle из M2; остальные варианты - расширения Flare |
| Floating action button (обычный, mini, extended) | `FlareFloatingActionButton` | `Size`; для расширенного задайте `Label` |
| Иконочные кнопки | `FlareIconButton` | |
| Карточки | `FlareCard` | M2 рисует одну карточку; `Variant` все равно предлагает три из M3 |
| Чипы (input, choice, filter, action) | `FlareChip` | `@bind-Selected`, `Closable` |
| Checkbox / Radio / Switch | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Слайдеры (непрерывный, дискретный, диапазон) | `FlareSlider` | `Step` для дискретного, `Range="true"` для двух ползунков |
| Текстовые поля (filled, outlined) | `FlareField` и типизированные поля | `Variant` |
| Меню | `FlareMenu` + `FlareMenuItem` | |
| Списки | `FlareList` + `FlareListItem` | |
| Диалоги | `FlareDialog` | |
| Snackbars | `ISnackbarService` | внедряется через DI, разметки нет |
| Подсказки | `FlareTooltip` | |
| Значки | `FlareBadge` | |
| Индикаторы прогресса (линейный, круговой) | `FlareProgressLinear`, `FlareProgressCircular` | |
| Нижняя навигация | `FlareBottomNav` | |
| Навигационная панель (standard, modal, bottom) | `FlareLayoutDrawer` | `Variant` |
| Верхняя панель приложения | `FlareLayoutAppBar` | |
| Вкладки (фиксированные, прокручиваемые) | `FlareTabs` | прокрутка включается сама, когда полоса не помещается |
| Banners | `FlareAlert` | `Variant="AlertVariant.Filled\|Outlined\|Text"` |
| Таблицы данных | `FlareTable`, `FlareDataGrid` | таблица данных добавляет сортировку, страницы, группировку и правку |
| Backdrop | `FlareOverlay` | |
| Image lists | `FlareGrid` из `FlareImage` | |
| Выбор даты и времени | `FlareDatePicker`, `FlareTimePicker` | |
| Разделители | `FlareDivider` | |

## Что тема меняет помимо цвета

- **Площе и прямоугольнее.** Шкала формы M2 заканчивается заметно ниже, чем у M3, и кнопка-пилюля не
  является значением по умолчанию: кнопки - прямоугольники со скруглением 4dp.
- **Иерархию несет тень**, а не тональный цвет поверхности: M2 опирается на тени там, где M3 опирается
  на тональные подмешивания в surface.
- **Подписи кнопок в верхнем регистре**, от чего M3 отказался.
- **Иконочный переключатель - 24dp-глиф в акцентном цвете.** В M2 он один: глиф 24dp, который
  во включенном состоянии становится акцентным (primary), без контейнера. FlareIconButton по
  умолчанию использует вариант Text, поэтому selected ложится туда; filled/tonal/outlined
  варианты иконки - расширения Flare. Иконочные кнопки идут по собственной лестнице
  32/40/48/56/64dp, поэтому контроль M2 48dp точно попадает на Md, а кнопки с подписью и поля делят
  сетку 28/32/36/44/52px из решения 2026-11-22.
- **Переключатель - это checkable outlined-кнопка.** M2 рисует его как outlined-кнопку: прозрачный
  контейнер с рамкой 1dp outline-variant и подписью on-surface-variant в покое. При выборе контейнер
  получает заливку primary 8%, а подпись и рамка становятся primary, как в checked-селекторах MDC.
  Это вариант `Outlined`; `Tonal` (значение Flare по умолчанию) и остальные варианты - расширения
  Flare. Redline 48dp относится к иконочному переключателю (12 + 24 + 12), поэтому текстовый
  переключатель сохраняет высоту кнопки.
- **Группа переключателей - это MaterialButtonToggleGroup.** Сегменты делят рамку 1px on-surface
  12% и разделители, внешние углы 4px, внутренние стыки прямые; выбранный сегмент - та же заливка
  primary 8% с primary-подписью и primary-долей рамки. Redline 48dp относится к иконочному
  переключателю, поэтому текстовый сегмент тоже сохраняет высоту кнопки (Md = 36px).
- **Поля используют заливку и линию Material 2.** Filled-поле - это 4% on-surface поверх surface из
  спеки с линией 42%, которая на hover становится 87%, а на фокусе - линией primary 2dp.
  Outlined-поле - рамка 38% on-surface с теми же hover и фокусом, а в disabled - 6%. Отключенное
  filled-поле уходит в заливку 2% и индикатор 37%. Высоты следуют той же сетке 28/32/36/44/52, что
  у кнопок, а не единственному полю 56dp из спеки; текст на Md по умолчанию - 16sp из спеки, а
  подпись стоит над well, если не задан `FloatingLabel="true"`.
- **Панели выбора - это меню Material 2.** Триггеры Select, MultiSelect и Combobox - это поля темы,
  а открытый список - меню M2: панель с углом 4dp, elevation и строками 48dp. Выбранная строка
  рисует пару selected из MDC: 12% on-surface wash и primary-подпись. Высоты триггеров остаются на
  общей сетке Xs..Xl.
- **Плоскости layout - из M2.** Поднятая карточка стоит в покое на 1dp и поднимается до 4dp на
  hover - шаг 8dp принадлежит поднятой (перетаскиваемой) карточке, которую Flare не моделирует, -
  и сохраняет угол 4dp и padding 16dp; outlined-карточка лежит на 0dp с линией 1px 12% on-surface.
  `FlareLayout` - оболочка Flare без аналога в M2: панель 64px несет тень 4dp верхнего app bar M2,
  drawer 256px совпадает с шириной navigation drawer M2, toggle - иконочная кнопка 48dp, а
  плавающий drawer затемняет страницу scrim темы (32%). Dense-панель 48px - это M2 dense app bar;
  мобильная панель 56dp и рейл 56px - расширения Flare. Разделители рисуют линию M2 1dp 12%;
  их inset 16px - расширение Flare, потому что страница M2 не дает измерения. Ручки splitter и
  resizable - расширения Flare (в M2 ручки панелей нет): gutter 8dp и grip 2x28dp.
- **Навигация - набор M2.** Верхняя панель - десктопная 64px (мобильная 56px из M2 не
  моделируется) и берет elevation 4 через `Elevation` от хоста; плотная панель 48px - расширение
  Flare. Drawer - 256px со строками 40px, нижняя навигация - панель M2 56px, активный пункт
  которой окрашивается в primary без пилюли, а рейл и хлебные крошки - расширения Flare. Вкладки
  сохраняют redline M2 - высота 48px, минимум 90px и боковые отступы 24px при индикаторе 2px.
  Квадраты пагинации идут по той же лестнице Xs..Xl, что кнопки и поля (28/32/36/44/52px).
- **Представление - набор списков и таблиц M2.** Списки - строки M2: 48px в одну линию, 64px в
  две, 40/60 dense - с графикой 24px, квадратными контейнерами и 12% on-surface выбранной
  заливкой под primary-подписью; двухстрочная строка с графикой не получает отдельной ступени
  72dp. DataGrid, таблица, дерево, timeline и stepper - расширения Flare на цветовых ролях и
  типографике M2; грид использует токенизированные высоты строки и шапки 52/56px (36px dense) с
  глифами сортировки 18px, рейкой resize 4px и рейкой фильтра 3px. Графики - родные для Flare с
  базовым набором меток.
- **Обратная связь - набор M2.** Диалог - панель на surface с углом 4dp и тенью 24dp, при
  минимальной ширине 280px и максимальной 560px из спеки, с заголовком headline6; полноэкранный
  пресет остается "почти на весь viewport" диалогом Flare, а не edge-to-edge вариантом M2.
  Snackbar - серая полоса mix(on-surface 80%, surface) с углом 4dp и тенью 6dp, шириной от 344
  до 672px, с подписью в тоне surface и действием в роли inverse-primary по умолчанию;
  severity-варианты, как и alert, берут статусные контейнеры - M2 рисует banner, а не alert,
  поэтому alert - расширение Flare. Прогресс идет по
  шкале M2 4dp/40dp, skeleton - заглушка на surface-variant, empty state - расширение Flare.
- **Карусель - расширение Flare.** В M2 карусели нет, поэтому Flare строит ее на ролях M2:
  viewport стоит на `surface` с углом темы 4px, выбранная точка берет primary-акцент, а стрелки
  держат плоский хром M2 без backdrop blur.
- **Kanban-доска - расширение Flare.** В M2 kanban нет, поэтому доска Flare берет роли M2:
  колонки на surface-container-low (#FAFAFA) с углом 4px, шапки на surface-container (#F5F5F5),
  карточки на surface (#FFFFFF) с рамкой 1px outline-variant (#E0E0E0), счетчик на
  outline-variant, теги на паре secondaryVariant (#018786 с белым текстом). Карточка поднимается
  на тень level-2 темы под указателем.
- **Gantt-диаграмма - расширение Flare.** В M2 Gantt-вида нет, поэтому диаграмма Flare берет роли
  M2: ось и боковая панель на surface (#FFFFFF), шапки и клетки на surface-container-low
  (#FAFAFA), сетка и линии строк на outline-variant (#E0E0E0), рабочие полосы на primary/
  on-primary (#6200EE) с углом 4px, summary - on-surface-variant (#616161) на surface,
  критический путь и маркеры - error (#B00020), suggested и drop - primary, кольцо выбора -
  tertiary (#018786), тон secondaryVariant M2, а не акцент. Приложение, которому нужен выбор в
  акценте, мапит `GanttTokens`.
- **Планировщик - расширение Flare.** В M2 планировщика нет, поэтому календарь Flare берет роли
  M2: доска на surface (#FFFFFF) с углом 4px, шапки на surface-container-low (#FAFAFA), полоса
  all-day и фон выходных на surface-container (#F5F5F5), события на primary-container (#3700B3)
  с текстом on-primary-container и hover secondary-container (#018786), today -
  secondary-container, линия now - error (#B00020), сетка - outline-variant (#E0E0E0) и outline.
  Hover в тоне secondaryVariant окрашивает событие в бирюзу под указателем; приложение, которому
  нужен нейтральный hover, мапит токены планировщика.
- **Видеоплеер и подпись - расширения Flare.** В M2 медиа-компонентов нет, поэтому плеер Flare
  берет роли M2: корень на inverse-surface (#323232 в светлой теме) с углом 4px, текст и иконки
  inverse-on-surface, прогресс и его акцент в primary (#6200EE), select скорости на
  surface-container (#F5F5F5) с рамкой outline-variant, время и скорость - body-small. Канвас
  подписи - поверхность surface в рамке outline с углом 4px и штрихом on-surface. Иконки
  контролов и слайдер громкости - пакетные токены с fallback на шкалу отступов.
- **Штрихкод - расширение Flare.** В M2 линейного штрихкода нет, поэтому Flare рисует его
  scan-safe: полосы и подпись черным на белом фоне при любой теме, потому что перекрашенный
  символ может перестать сканироваться. Invalid-заглушка - плоская поверхность M2:
  surface-container (#F5F5F5) с углом 4px и текстом on-surface-variant (#616161) body-small,
  подпись - label-medium с расширенным трекингом штрихкода. Пара bar/ground - пакетный токен,
  приложение может его переопределить, но дефолт намеренно литеральный.
- **QR-код - расширение Flare.** В M2 QR-генератора нет, поэтому символ Flare берет пару
  on-surface и surface из M2 через параметры `ForeColor` и `BackColor`: темные модули на белом
  фоне в светлой теме и инверсная пара в темной - приложение, которому нужен строгий
  dark-on-light, задает пару явно. Fallback-надпись держит ту же пару размером body-small, а
  плашка иконки - surface со своим радиусом; оба размера - пакетные токены.
- **Редактор форматированного текста - расширение Flare.** В M2 WYSIWYG-редактора нет, поэтому
  редактор Flare берет роли M2: рамка на surface с границей outline-variant 1px и углом 4px, при
  фокусе - рамка primary с focus-ring; тулбар на surface-container-low с разделителями
  outline-variant и тулами на on-surface, которые на hover дают 12%, а активные - 16% primary с
  иконкой primary; контент - body-large на on-surface с placeholder on-surface-variant; input
  ссылки - body-small на surface в рамке outline, при фокусе - primary. Коробки тулов и подписи
  заголовков - пакетные токены на шкалах формы и типографики.
- **Transfer - расширение Flare.** В M2 dual list box нет, поэтому transfer Flare берет роли M2:
  обе панели на surface с границей outline-variant 1px и углом 4px, шапки на
  surface-container-low под разделителем outline-variant, строки - body-medium на on-surface,
  которые на hover дают 8%, а выбранные - 16% primary с текстом primary; клавиатурный курсор и
  кольца фокуса - primary. Кнопки перемещения - small кнопки темы, высоты списков и отступы
  фокуса - пакетные токены.
- **IDE-хром - расширение Flare.** В M2 IDE нет, поэтому лента, tool panels, докинг, breadcrumb
  bar, formula bar, property grid, status bar и backstage берут роли M2: поверхности на surface
  и surface-variant, текст на on-surface и on-surface-variant, выбор и активные элементы на
  primary/on-primary, границы на outline-variant, угол extra-small 4px, типографика
  body-small/body-medium/label-small. Тема не называет ни одной переменной `--flare-ide-*`:
  геометрия хрома - per-instance слой с собственными живыми дефолтами.
- **Split button - расширение Flare.** В M2 его нет, поэтому Flare соединяет две Material-кнопки
  швом 2dp: угол темы 4px на внешних краях и на шве, квадратный триггер по размеру caret и
  собственный inline padding кнопки.
- **FAB - это FAB из M2**: иконка 24dp на круглом контейнере 40dp (mini) или 56dp (regular),
  extended-FAB высотой 48dp с боковыми отступами 20dp и зазором иконка-подпись 12dp, все в
  акцентном цвете темы с высотами 6/8/12dp. Ступень 80dp `Size="FabSize.Lg"` - расширение Flare;
  большой FAB в M2 не определен.
- **Кнопка 36dp из спеки - значение по умолчанию; лестница XS-XL - расширение Flare.** Каждая ступень
  сохраняет минимальную ширину 64dp и скругление 4dp из redline M2.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
