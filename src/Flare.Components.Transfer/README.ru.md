# Flare.Components.Transfer

Компонент переноса элементов между двумя списками (dual list box) для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor. Дополнительный пакет, расширяющий `Flare.Components`.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет их через
`TransferTokens` и `CssVarMap.FlattenTokens`, поэтому панели, шапки, строки и отступы фокуса
следуют любой теме без правок компонента.

```sh
dotnet add package Flare.Components.Transfer
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`.
Используйте `<FlareTransfer>`, когда Flare уже настроен (см. readme пакета `Flare.Components`), и
подключите стили пакета после основного:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Transfer/css/transfer.css" />
```

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
