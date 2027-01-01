# Flare.Components.Barcode

Компонент линейного (1D) штрихкода: рисует сканируемый SVG из строки. Для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor. Дополнительный пакет, расширяющий `Flare.Components`.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет их через
`BarcodeTokens` и `CssVarMap.FlattenTokens`. Полосы и их фон - осознанное исключение: они остаются
scan-safe черным на белом при любой теме и режиме, потому что перекрашенный штрихкод может перестать
сканироваться; token-запись все же позволяет приложению их переопределить.

```sh
dotnet add package Flare.Components.Barcode
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`.
Используйте `<FlareBarcode Value="..." Symbology="BarcodeSymbology.Code128" />`, когда Flare уже настроен
(см. readme пакета `Flare.Components`), и подключите стили пакета после основного:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Barcode/css/barcode.css" />
```

Семь символик, закодированных управляемым кодом - без JavaScript и без внешнего энкодера: Code 128
(с автоматическим переключением подмножеств A/B/C), EAN-13, EAN-8, UPC-A, Code 39, ITF-14 и Codabar.
Контрольная цифра считается там, где символика ее определяет, а ввод, который символика представить не
может, не рисует полосы: компонент показывает локализованное сообщение об ошибке (`<span role="status">`)
вместо несканируемого символа и один раз вызывает `OnInvalid` для ошибочного значения.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
