using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Theming;
using Flare.Components.Resources;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Icons;

namespace Flare.Components;

// Panel render tree for FlareColorPickerPanel.
public partial class FlareColorPickerPanel
{
    private RenderFragment RenderSurface() => __builder =>
    {
        // HSL gradient canvas area
        __builder.OpenElement(0, "div");
        __builder.AddAttribute(1, "class", Css.Classes.Colorpicker.CanvasWrap);
        __builder.AddElementReferenceCapture(2, r => _canvasContainer = r);

            __builder.OpenElement(3, "canvas");
            __builder.AddAttribute(4, "class", Css.Classes.Colorpicker.Canvas);
            __builder.AddAttribute(5, "width", "240");
            __builder.AddAttribute(6, "height", "160");
            __builder.AddElementReferenceCapture(7, r => _canvas = r);
            __builder.CloseElement();

            // Crosshair overlay handled by JS
        __builder.CloseElement();

        // Hue slider
        __builder.OpenElement(10, "div");
        __builder.AddAttribute(11, "class", Css.Classes.Colorpicker.Sliders);

            __builder.OpenElement(12, "div");
            __builder.AddAttribute(13, "class", Css.Classes.Colorpicker.SliderRow);
                __builder.OpenElement(14, "div");
                __builder.AddAttribute(15, "class", Css.Classes.Colorpicker.SliderHue);
                    __builder.OpenElement(16, "input");
                    __builder.AddAttribute(17, "type", "range");
                    __builder.AddAttribute(18, "class", $"{Css.Classes.Colorpicker.Slider} {Css.Classes.Colorpicker.SliderHueMod}");
                    __builder.AddAttribute(19, "min", "0");
                    __builder.AddAttribute(20, "max", "360");
                    __builder.AddAttribute(21, "step", "1");
                    __builder.AddAttribute(22, "value", ((int)_hue).ToString());
                    __builder.AddAttribute(23, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, HandleHueInput));
                    __builder.CloseElement();
                __builder.CloseElement();
                __builder.OpenElement(24, "div");
                __builder.AddAttribute(25, "class", Css.Classes.Colorpicker.Preview);
                __builder.AddAttribute(26, "style", _safeSwatchStyle);
                __builder.CloseElement();
            __builder.CloseElement();

            // Alpha slider
            __builder.OpenElement(30, "div");
            __builder.AddAttribute(31, "class", Css.Classes.Colorpicker.SliderRow);
                __builder.OpenElement(32, "div");
                __builder.AddAttribute(33, "class", Css.Classes.Colorpicker.SliderAlpha);
                __builder.AddAttribute(34, "style", $"--_alpha-color:{HslSolid()}");
                    __builder.OpenElement(35, "input");
                    __builder.AddAttribute(36, "type", "range");
                    __builder.AddAttribute(37, "class", $"{Css.Classes.Colorpicker.Slider} {Css.Classes.Colorpicker.SliderAlphaMod}");
                    __builder.AddAttribute(38, "min", "0");
                    __builder.AddAttribute(39, "max", "1");
                    __builder.AddAttribute(40, "step", "0.01");
                    __builder.AddAttribute(41, "value", _alpha.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));
                    __builder.AddAttribute(42, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this, HandleAlphaInput));
                    __builder.CloseElement();
                __builder.CloseElement();
            __builder.CloseElement();

        __builder.CloseElement(); // sliders

        // Text inputs (tabbed)
        __builder.OpenElement(50, "div");
        __builder.AddAttribute(51, "class", Css.Classes.Colorpicker.Inputs);

            // Tab strip: the shared FlareTabs item contract, so a theme styles the format switch
            // with the same item as every other tab.
            __builder.OpenElement(52, "div");
            __builder.AddAttribute(53, "class", $"{Css.Classes.Tabs.Root} {Css.Classes.Tabs.BarOnly}");
                __builder.OpenElement(54, "div");
                __builder.AddAttribute(55, "class", Css.Classes.Tabs.BarWrap);
                    __builder.OpenElement(56, "div");
                    __builder.AddAttribute(57, "class", Css.Classes.Tabs.Strip);
                        __builder.OpenElement(58, "div");
                        __builder.AddAttribute(59, "class", Css.Classes.Tabs.Bar);
                        __builder.AddAttribute(60, "role", "tablist");
                        __builder.AddAttribute(61, "aria-label", CoreText["ColorPicker_FormatTabs"]);
                        __builder.AddAttribute(62, "onkeydown", EventCallback.Factory.Create<KeyboardEventArgs>(this, HandleFormatTabKeyDown));
                        for (var i = 0; i < FormatTabs.Length; i++)
                        {
                            var index = i;
                            var t = FormatTabs[index];
                            var active = _activeTab == t;
                            __builder.OpenElement(63, "div");
                            __builder.AddAttribute(64, "class", Css.Classes.Tabs.Item);
                            __builder.AddAttribute(65, "role", "presentation");
                                __builder.OpenElement(66, "button");
                                __builder.AddAttribute(67, "type", "button");
                                __builder.AddAttribute(68, "class", $"{Css.Classes.Tabs.TabButton}{(active ? " " + Css.Classes.Tabs.TabActive : "")}");
                                __builder.AddAttribute(69, "role", "tab");
                                __builder.AddAttribute(70, "id", FormatTabId(t));
                                __builder.AddAttribute(71, "aria-selected", active ? "true" : "false");
                                __builder.AddAttribute(72, "aria-controls", FormatPanelId);
                                __builder.AddAttribute(73, "tabindex", active ? 0 : -1);
                                __builder.AddAttribute(74, "onclick", EventCallback.Factory.Create(this, () => { _activeTab = t; }));
                                __builder.AddElementReferenceCapture(75, r => _formatTabRefs[index] = r);
                                    __builder.OpenElement(76, "span");
                                    __builder.AddAttribute(77, "class", Css.Classes.Tabs.Label);
                                    __builder.AddContent(78, t.ToUpper());
                                    __builder.CloseElement();
                                __builder.CloseElement();
                            __builder.CloseElement();
                        }
                    __builder.CloseElement();
                __builder.CloseElement();
            __builder.CloseElement();
            __builder.CloseElement();

            __builder.OpenElement(80, "div");
            __builder.AddAttribute(81, "role", "tabpanel");
            __builder.AddAttribute(82, "id", FormatPanelId);
            __builder.AddAttribute(83, "aria-labelledby", FormatTabId(_activeTab));

            // HEX input
            if (_activeTab == "hex")
            {
                __builder.OpenElement(60, "div");
                __builder.AddAttribute(61, "class", Css.Classes.Colorpicker.InputRow);
                    __builder.OpenElement(62, "input");
                    __builder.AddAttribute(63, "type", "text");
                    __builder.AddAttribute(64, "class", Css.Classes.Colorpicker.Input);
                    __builder.AddAttribute(65, "value", _hexInput);
                    __builder.AddAttribute(66, "placeholder", "#000000");
                    __builder.AddAttribute(67, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, HandleHexInput));
                    __builder.CloseElement();
                __builder.CloseElement();
            }

            // RGB inputs
            if (_activeTab == "rgb")
            {
                __builder.OpenElement(70, "div");
                __builder.AddAttribute(71, "class", Css.Classes.Colorpicker.InputRow);
                foreach (var (label, field, setter) in new (string, string, Action<string>)[]
                {
                    ("R", _rInput, v => _rInput = v),
                    ("G", _gInput, v => _gInput = v),
                    ("B", _bInput, v => _bInput = v),
                })
                {
                    var s = setter;
                    __builder.OpenElement(72, "label");
                    __builder.AddAttribute(73, "class", Css.Classes.Colorpicker.InputGroup);
                        __builder.OpenElement(74, "input");
                        __builder.AddAttribute(75, "type", "number");
                        __builder.AddAttribute(76, "class", Css.Classes.Colorpicker.Input);
                        __builder.AddAttribute(77, "min", "0");
                        __builder.AddAttribute(78, "max", "255");
                        __builder.AddAttribute(79, "value", field);
                        __builder.AddAttribute(80, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                            async e => { s(e.Value?.ToString() ?? ""); await HandleRgbInput(); }));
                        __builder.CloseElement();
                        __builder.OpenElement(81, "span");
                        __builder.AddAttribute(82, "class", Css.Classes.Colorpicker.InputLabel);
                        __builder.AddContent(83, label);
                        __builder.CloseElement();
                    __builder.CloseElement();
                }
                __builder.CloseElement();
            }

            // HSL inputs
            if (_activeTab == "hsl")
            {
                __builder.OpenElement(90, "div");
                __builder.AddAttribute(91, "class", Css.Classes.Colorpicker.InputRow);
                foreach (var (label, field, max, setter) in new (string, string, int, Action<string>)[]
                {
                    ("H", _hInput, 360, v => _hInput = v),
                    ("S", _sInput, 100, v => _sInput = v),
                    ("L", _lInput, 100, v => _lInput = v),
                })
                {
                    var s = setter; var mx = max;
                    __builder.OpenElement(92, "label");
                    __builder.AddAttribute(93, "class", Css.Classes.Colorpicker.InputGroup);
                        __builder.OpenElement(94, "input");
                        __builder.AddAttribute(95, "type", "number");
                        __builder.AddAttribute(96, "class", Css.Classes.Colorpicker.Input);
                        __builder.AddAttribute(97, "min", "0");
                        __builder.AddAttribute(98, "max", mx.ToString());
                        __builder.AddAttribute(99, "value", field);
                        __builder.AddAttribute(100, "oninput", EventCallback.Factory.Create<ChangeEventArgs>(this,
                            async e => { s(e.Value?.ToString() ?? ""); await HandleHslInput(); }));
                        __builder.CloseElement();
                        __builder.OpenElement(101, "span");
                        __builder.AddAttribute(102, "class", Css.Classes.Colorpicker.InputLabel);
                        __builder.AddContent(103, label);
                        __builder.CloseElement();
                    __builder.CloseElement();
                }
                __builder.CloseElement();
            }

            __builder.CloseElement(); // tabpanel

        __builder.CloseElement(); // inputs

        // Preset swatches
        if (Presets?.Any() == true)
        {
            __builder.OpenElement(110, "div");
            __builder.AddAttribute(111, "class", Css.Classes.Colorpicker.Presets);
            foreach (var preset in Presets)
            {
                var p = preset;
                __builder.OpenElement(112, "button");
                __builder.AddAttribute(113, "type", "button");
                __builder.AddAttribute(114, "class", Css.Classes.Colorpicker.Preset);
                __builder.AddAttribute(115, "style", _safePresetStyle(p));
                __builder.AddAttribute(116, "title", p);
                __builder.AddAttribute(117, "onclick", EventCallback.Factory.Create(this, () => SelectPreset(p)));
                __builder.CloseElement();
            }
            __builder.CloseElement();
        }

        // EyeDropper button - the shared Text button: its look is not colour-specific.
        if (ShowEyeDropper)
        {
            __builder.OpenElement(120, "div");
            __builder.AddAttribute(121, "class", Css.Classes.Colorpicker.EyedropperRow);
                __builder.OpenComponent<FlareButton>(122);
                __builder.AddAttribute(123, nameof(FlareButton.Variant), ButtonVariant.Text);
                __builder.AddAttribute(124, nameof(FlareButton.Size), EffectiveSize);
                __builder.AddAttribute(125, nameof(FlareButton.Class), Css.Classes.Colorpicker.EyedropperBtn);
                __builder.AddAttribute(126, nameof(FlareButton.Tooltip), CoreText["ColorPicker_EyeDropperTitle"].Value);
                __builder.AddAttribute(127, nameof(FlareButton.OnClick),
                    EventCallback.Factory.Create<MouseEventArgs>(this, _ => OpenEyeDropperAsync()));
                __builder.AddAttribute(128, nameof(FlareButton.LeadingIcon), EyedropperIcon);
                __builder.AddAttribute(129, nameof(FlareButton.ChildContent), EyedropperLabel);
                __builder.CloseComponent();
            __builder.CloseElement();
        }
    };
}
