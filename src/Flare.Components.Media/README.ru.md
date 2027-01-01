# Flare.Components.Media

Медиа-компоненты для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare) на Blazor:
`FlareVideoPlayer` и `FlareSignaturePad`. Дополнительный пакет, расширяющий `Flare.Components`.

Загрузка файлов живет в `Flare.Components` с версии 0.8.0 - она принимает любой файл, поэтому
медиа-компонентом никогда не была; ради нее этот пакет больше не нужен.

Оформление - токены с дефолтами из базовых токенов темы: приложение переопределяет их через
`MediaTokens` и `CssVarMap.FlattenTokens`, поэтому любая тема перекрашивает плеер и канвас
подписи без правок компонента.

```sh
dotnet add package Flare.Components.Media
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`
(базовая настройка - в readme пакета `Flare.Components`). Подключите стили пакета после основного; они
импортируют стили видеоплеера и канваса подписи:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Media/css/flare-media.css" />
```

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
