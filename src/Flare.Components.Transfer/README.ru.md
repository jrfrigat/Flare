# Flare.Components.Transfer

Компонент переноса элементов между двумя списками (dual list box) для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor. Дополнительный пакет, расширяющий `Flare.Components`.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет их через
`TransferTokens` и `CssVarMap.FlattenTokens`, поэтому панели, шапки, строки и отступы фокуса
следуют любой теме без правок компонента.

```sh
dotnet add package Flare.Components.Transfer
```

Требует `Flare.Components` и пакет `Flare.Theme.*`. Используйте `<FlareTransfer>`, когда Flare уже настроен
(см. readme пакета `Flare.Components`).

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
