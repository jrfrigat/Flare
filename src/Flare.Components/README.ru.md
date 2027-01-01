# Flare.Components

180+ готовых к production UI-компонентов Blazor - поля ввода, кнопки, раскладка, навигация,
отображение данных, обратная связь и оверлеи - с переключением темы в рантайме и без единой
зависимости от сторонних CSS-фреймворков.

## Установка

`Flare.Components` содержит UI-компоненты; точка входа DI `AddFlare` живет в umbrella-пакете
`Flare.Blazor`, который ссылается на этот пакет. Установите umbrella и тему:

```sh
dotnet add package Flare.Blazor
dotnet add package Flare.Theme.MaterialDesign3Expressive   # тема обязательна
```

Если вы подключаете `Flare.Components` напрямую, добавьте также `Flare.Blazor`, чтобы был доступен `AddFlare`.

## Использование

```csharp
// Program.cs
builder.Services.AddFlare(opts => opts.DefaultTheme = new MaterialDesign3ExpressiveTheme());
```
```html
<!-- в <head> хост-страницы -->
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
```
```razor
<FlareThemeProvider>
    <FlareButton Variant="ButtonVariant.Filled">Нажми меня</FlareButton>
</FlareThemeProvider>
```

Дополнительные пакеты добавляют новые компоненты: `Flare.Components.Barcode`, `.Canvas`, `.Carousel`,
`.Gantt`, `.IDE`, `.Kanban`, `.LikeC4`, `.Media`, `.QrCode`, `.Query`, `.RichTextEditor`, `.Scheduler`,
`.Scheduler.Ical`, `.Transfer`.

Репозиторий и документация: https://github.com/jrfrigat/Flare  -  лицензия MIT.
