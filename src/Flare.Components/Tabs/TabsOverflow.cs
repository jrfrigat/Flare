namespace Flare.Components;

/// <summary>How a <see cref="FlareTabs"/> bar handles the tabs that do not fit its width.</summary>
public enum TabsOverflow
{
    /// <summary>The bar scrolls and shows previous/next arrows when the tabs overflow. Default.</summary>
    Scroll,

    /// <summary>The bar never scrolls: overflowing tabs fold into a trailing overflow menu, and the
    /// visible window keeps the active tab on screen.</summary>
    Fold,

    /// <summary>The bar never scrolls and has no overflow menu: the tabs share the width, their labels
    /// ellipsize, and a tab that has a leading icon shows the icon alone once its share is too narrow
    /// for text. The accessible name stays on the tab in every state.</summary>
    Fit,
}
