# Flare.Components.Carousel

Компонент карусели / слайдшоу для библиотеки компонентов [Flare](https://github.com/jrfrigat/Flare) на Blazor.
Дополнительный пакет, расширяющий `Flare.Components`.

```sh
dotnet add package Flare.Components.Carousel
```

Требует `Flare.Blazor` (он приносит `Flare.Components` и точку входа DI `AddFlare`) и пакет `Flare.Theme.*`.
Используйте `<FlareCarousel>`, когда Flare уже настроен (см. readme пакета `Flare.Components`), и
подключите стили пакета после основного:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Carousel/css/carousel.css" />
```

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
