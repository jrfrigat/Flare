# Flare.Components.RichTextEditor

Компонент редактора форматированного текста (WYSIWYG) для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor. Дополнительный пакет, расширяющий `Flare.Components`.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет их через
`RichTextEditorTokens` и `CssVarMap.FlattenTokens`, поэтому рамка, тулбар, тип контента и
подписи заголовков следуют любой теме без правок компонента.

```sh
dotnet add package Flare.Components.RichTextEditor
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`.
Используйте `<FlareRichTextEditor>`, когда Flare уже настроен (см. readme пакета `Flare.Components`), и
подключите стили пакета после основного:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.RichTextEditor/css/richtexteditor.css" />
```

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
