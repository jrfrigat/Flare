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
- **Disabled перекрашивается, а не гаснет.** У каждого компонента здесь `DisabledOpacity` равна `1`, а
  работу делает плоская disabled-палитра, - Material же гасит весь элемент до 38%.
- **Фокус - это обводка, сосуществующая с наведением**, поэтому тема ставит
  `--flare-state-focus-hover-layer` в свою hover-заливку, а не в focus-заливку.
- **Более прямые углы** и более плотная типографическая шкала, чем у обоих поколений Material.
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
  высотах 24/32/40px, что и кнопки; chevron 12px соответствует меню-кнопке.
- **FAB - расширение Flare.** В Fluent v9 нет floating action button (действия живут в Toolbar
  или CommandBar), поэтому FAB Flare берет размеры иконок языка (20/20/24px), его углы 4/6/8px и
  шкалу elevation, а заливкой служит primary-container темы. Высоты 36/52/80px - это иконка плюс
  отступы, выбор Flare, а не redline Fluent.

Требуется `Flare.Components`. Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
