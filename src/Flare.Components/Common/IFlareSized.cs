namespace Flare.Components;

/// <summary>
/// A control that takes one step of the shared <see cref="FlareSize"/> scale. Implemented by every
/// component whose size is a <see cref="FlareSize"/> parameter, so the base component can tell whether
/// a caller supplied the parameter without reflecting over the component type.
/// </summary>
public interface IFlareSized
{
    /// <summary>Size step of the control.</summary>
    FlareSize Size { get; set; }
}
