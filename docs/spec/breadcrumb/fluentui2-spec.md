# Breadcrumb (Fluent UI 2)

Спека собрана по исходникам `@fluentui/react-breadcrumb` v9 (`useBreadcrumbStyles.styles.ts`,
`useBreadcrumbItemStyles.styles.ts`, `useBreadcrumbDividerStyles.styles.ts`) и `@fluentui/tokens`
(webLightTheme / webDarkTheme) - той же версии пакета, что и остальные Fluent-спеки в
`docs/spec`. В колонке `Token Name` - реальный Fluent alias-токен, в колонке `Value` - его
разрешенное значение (палитра - `docs/spec/_pallete/fluentui2-spec.md`).

Собственной surface, фона или рамки у Breadcrumb нет: это навигационная строка текста без
контейнера.

# Breadcrumb - Root и список

| Display Name | Token Name | Value |
|--------------|------------|-------|
| Breadcrumb root display | (literal) | flex |
| Breadcrumb root align items | (literal) | center |
| Breadcrumb list padding | (literal) | 0 |
| Breadcrumb list margin | (literal) | 0 |

# Breadcrumb - Item (контекст: Default, Light / Dark)

| Display Name | Token Name | Value (Light) | Value (Dark) |
|--------------|------------|---------------|--------------|
| Item display | (literal) | flex | flex |
| Item color (ссылка и текущая страница до overrides) | `colorNeutralForeground2` | #424242 | #d6d6d6 |
| Item hovered color | `colorNeutralForeground2Hover` | #242424 | #ffffff |
| Item pressed color | `colorNeutralForeground2Pressed` | #242424 | #ffffff |
| Current item color | `colorNeutralForeground1` | #242424 | #ffffff |
| Current item background | `colorTransparentBackground` | transparent | transparent |

Текущая страница - это тот же элемент строки без ссылки: текст `colorNeutralForeground1`,
фон прозрачный, `aria-current="page"`.

# Breadcrumb - Divider (контекст: Default, Light / Dark)

Разделитель - шеврон `ChevronRight`; размер глифа задается размером Breadcrumb, medium -
значение по умолчанию.

| Display Name | Token Name | Value (Small) | Value (Medium) | Value (Large) |
|--------------|------------|---------------|----------------|---------------|
| Divider glyph size | (literal) | 12px | 16px | 20px |
| Divider display | (literal) | inline-flex | inline-flex | inline-flex |
| Divider color | `colorNeutralForeground4` | #707070 | #707070 | #707070 |

В темной моде `colorNeutralForeground4` = #999999.

# Breadcrumb - Typography (size)

Текст элемента наследует типографику Button того же размера (BreadcrumbButton - это Button с
прозрачным фоном): `fontSizeBase200` / `fontSizeBase300` (default) / `fontSizeBase400`,
то есть 12 / 14 / 16px.

| Display Name | Token Name | Value (Small) | Value (Medium) | Value (Large) |
|--------------|------------|---------------|----------------|---------------|
| Item text size | `fontSizeBase200` / `fontSizeBase300` / `fontSizeBase400` | 12px | 14px | 16px |
