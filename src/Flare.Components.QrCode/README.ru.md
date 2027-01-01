# Flare.Components.QrCode

Компонент QR-кода: рисует полностью сканируемый SVG из строки. Для библиотеки компонентов
[Flare](https://github.com/jrfrigat/Flare) на Blazor. Дополнительный пакет, расширяющий `Flare.Components`.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет размер
fallback-надписи и радиус плашки иконки через `QrCodeTokens` и `CssVarMap.FlattenTokens`. Цвета
символа - параметры (`ForeColor`/`BackColor`), называющие роли on-surface и surface темы; в
темной теме пара инвертируется, поэтому приложение, которому нужен строгий dark-on-light, задает
пару явно.

```sh
dotnet add package Flare.Components.QrCode
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`.
Используйте `<FlareQrCode Value="..." />`, когда Flare уже настроен (см. readme пакета `Flare.Components`),
и подключите стили пакета после основного:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.QrCode/css/qrcode.css" />
```

Кодирует в байтовом режиме с побайтовым отображением Latin-1, версии с 1 по 40 ISO/IEC 18004, выбирая
наименьший подходящий символ: до 2953 байт на уровне коррекции ошибок L и до 1273 на уровне H.
Символы вне U+0000..U+00FF кодируются как `?`, поэтому для нелатинского текста нужен другой энкодер.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
