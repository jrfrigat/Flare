# Flare.Theme.Aero

Тема Aero (глянцевая, полупрозрачная), светлая и темная, для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor.

```sh
dotnet add package Flare.Theme.Aero
```

```csharp
// как тема по умолчанию...
builder.Services.AddFlare(opts => opts.DefaultTheme = new AeroTheme());
// ...или зарегистрировать и переключать во время работы:
builder.Services.AddFlareTheme(new AeroTheme());
// await ThemeService.SetThemeAsync("aero");
```

## Windows Aero -> Flare

Aero - это визуальный стиль Windows, а не опубликованная библиотека компонентов, поэтому таблица ниже
сопоставляет общие элементы управления Win32, которые он одевал, с компонентами Flare, играющими их
роль. Если вы переносите «настольного» вида приложение - интерфейс в духе 1С или Office 2010 - читать
надо эту колонку.

| Aero / Win32 | Flare | Примечания |
| :-- | :-- | :-- |
| Командная кнопка | `FlareButton` | `Variant="ButtonVariant.Tonal"` - та самая серая командная кнопка |
| Кнопка по умолчанию (акцентная) | `FlareButton` | `Variant="ButtonVariant.Filled"` |
| Link label | `FlareLink` | |
| Поле ввода / поле с маской | `FlareField`, `FlareMaskedField` | |
| Счетчик (up-down) | `FlareNumericField` | |
| Combo box (редактируемый / список) | `FlareCombobox`, `FlareSelect` | редактируемый против только-список |
| Флажок / переключатель | `FlareCheckbox`, `FlareRadioGroup` | |
| Trackbar | `FlareSlider` | |
| Индикатор выполнения | `FlareProgressLinear` | |
| Group box | `FlareCard` | `Variant="CardVariant.Outlined"` |
| Tab control | `FlareTabs` | |
| List view (таблица) | `FlareTable`, `FlareDataGrid` | |
| Tree view | `FlareTreeView` | |
| Панель инструментов / Rebar | `FlareToolbar` | |
| Строка состояния | `FlareStatusBar` | |
| Главное и контекстное меню | `FlareMenuBar`, `FlareMenu` | |
| Balloon tip | `FlareTooltip` | |
| Task dialog | `FlareDialog`, `IMessageBoxService` | |
| Выбор даты/времени, календарь | `FlareDatePicker`, `FlareCalendar` | |
| Разделитель панелей | `FlareSplitter` | |

## Что тема меняет помимо цвета

- **Глянцевые вертикальные градиенты** на каждой приподнятой поверхности, с внутренним бликом сверху
  и рамкой в 1px.
- **Смена градиента И ЕСТЬ наведение** - тема ставит свои токены слоя состояния в `transparent`, а не
  позволяет полупрозрачной пленке лечь поверх глянца.
- **Голубоватое свечение при наведении** и утопленная вдавленность при нажатии - обе из хрома той эпохи.
- **FAB - глянцевый шар.** Своего floating action button у Aero нет, поэтому FAB Flare - расширение:
  приподнятый глянец темы со вставным бликом 1px, постоянные углы 3/3/4px и лестница Material 3
  40/56/96dp с extended на 56dp.
- **Иконочная кнопка - это кнопка панели инструментов.** Она держит компактную шкалу Win7/Office:
  контейнеры 22/24/28/36/44px с глифами 14/16/16/18/20px и углами темы 3px; вариант Text по
  умолчанию - плоский вид панели, глянец остается приподнятым поверхностям.
- **Переключатель - расширение Flare.** Своего toggle у Aero нет, поэтому переключатель Flare носит
  оформление семейства кнопок: варианты tonal, outlined и elevated при выборе получают акцентную
  заливку с контентом on-accent, filled-toggle в покое стоит на нейтральном surface-container, а углы
  не переезжают: состояние здесь выражает глянец, а не форма. `Tonal` (значение Flare по умолчанию) -
  классическая серая командная кнопка.
- **Split button - классическая двухчастная команда.** Шов 1px соединяет основное действие и
  меню-кнопку 20px с прямыми внутренними стыками и внешними углами темы 3px; chevron 12px
  соответствует меню-кнопке.
- Все это построено на токенах темы, разрешаемых через `color-mix`, поэтому глянец следует за палитрой
  и работает в темной теме, а не является фиксированным набором синих.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
