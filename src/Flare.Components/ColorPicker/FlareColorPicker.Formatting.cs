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

// Color parsing, formatting and RGB/HSL conversion helpers for FlareColorPicker.
public partial class FlareColorPicker
{
    private void ParseColorToState(string value)
    {
        if (TryParseColor(value, out var r, out var g, out var b, out var a))
        {
            RgbToHsl(r, g, b, out var h, out var sat, out var l);
            _hue = h; _saturation = sat; _lightness = l; _alpha = a;
            SyncInputsFromHsl();
        }
    }

    private void SyncInputsFromHsl()
    {
        var hex = AlphaToHex();
        _hexInput = hex;
        _currentHex = hex;
        _currentHexSafe = HexColor.IsValid(hex);
        _currentFormatted = FormatColor();
        HslToRgb(_hue, _saturation, _lightness, out var r, out var g, out var b);
        _rInput = r.ToString();
        _gInput = g.ToString();
        _bInput = b.ToString();
        _hInput = ((int)Math.Round(_hue)).ToString();
        _sInput = ((int)Math.Round(_saturation)).ToString();
        _lInput = ((int)Math.Round(_lightness)).ToString();
    }

    private string AlphaToHex()
    {
        HslToRgb(_hue, _saturation, _lightness, out var r, out var g, out var b);
        if (_alpha >= 1.0)
            return $"#{r:X2}{g:X2}{b:X2}";
        var a = (int)Math.Round(_alpha * 255);
        return $"#{r:X2}{g:X2}{b:X2}{a:X2}";
    }

    private static bool TryParseHex(string hex, out int r, out int g, out int b, out double a)
    {
        r = g = b = 0; a = 1.0;
        hex = hex.TrimStart('#').Trim();
        if (hex.Length == 3)
            hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
        if (hex.Length == 6)
        {
            if (!int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out var rgb)) return false;
            r = (rgb >> 16) & 0xFF; g = (rgb >> 8) & 0xFF; b = rgb & 0xFF;
            return true;
        }
        if (hex.Length == 8)
        {
            if (!long.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out var rgba)) return false;
            r = (int)((rgba >> 24) & 0xFF); g = (int)((rgba >> 16) & 0xFF);
            b = (int)((rgba >> 8) & 0xFF); a = ((rgba & 0xFF) / 255.0);
            return true;
        }
        return false;
    }

    // Accepts a #hex (3/6/8), a CSS rgb()/rgba() or hsl()/hsla() string. Channels may be 0-255 or
    // a percentage; alpha is 0-1 (or a percentage). Returns RGB + alpha.
    private static bool TryParseColor(string value, out int r, out int g, out int b, out double a)
    {
        r = g = b = 0; a = 1.0;
        if (string.IsNullOrWhiteSpace(value)) return false;
        var s = value.Trim();
        if (s.StartsWith('#')) return TryParseHex(s, out r, out g, out b, out a);

        var isHsl = s.StartsWith("hsl", StringComparison.OrdinalIgnoreCase);
        if (!isHsl && !s.StartsWith("rgb", StringComparison.OrdinalIgnoreCase)) return false;

        var open = s.IndexOf('(');
        var close = s.IndexOf(')');
        if (open < 0 || close <= open) return false;
        var parts = s[(open + 1)..close]
            .Split(new[] { ',', '/' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3) return false;

        if (parts.Length >= 4 && !TryAlpha(parts[3], out a)) return false;

        if (isHsl)
        {
            if (!TryNumber(parts[0], out var h) || !TryPercent(parts[1], out var sat) || !TryPercent(parts[2], out var l))
                return false;
            HslToRgb(((h % 360) + 360) % 360, Math.Clamp(sat, 0, 100), Math.Clamp(l, 0, 100), out r, out g, out b);
            return true;
        }

        return TryChannel(parts[0], out r) && TryChannel(parts[1], out g) && TryChannel(parts[2], out b);
    }

    private static bool TryNumber(string s, out double v) =>
        double.TryParse(s.Trim(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out v);

    private static bool TryPercent(string s, out double v)
    {
        s = s.Trim().TrimEnd('%');
        return TryNumber(s, out v);
    }

    // An rgb() channel: 0-255 integer or a 0-100% value.
    private static bool TryChannel(string s, out int v)
    {
        v = 0;
        s = s.Trim();
        if (s.EndsWith('%') && TryNumber(s[..^1], out var pct)) { v = (int)Math.Round(Math.Clamp(pct, 0, 100) / 100 * 255); return true; }
        if (TryNumber(s, out var n)) { v = (int)Math.Round(Math.Clamp(n, 0, 255)); return true; }
        return false;
    }

    // Alpha: 0-1 number or a 0-100% value.
    private static bool TryAlpha(string s, out double a)
    {
        a = 1.0;
        s = s.Trim();
        if (s.EndsWith('%') && TryNumber(s[..^1], out var pct)) { a = Math.Clamp(pct / 100, 0, 1); return true; }
        if (TryNumber(s, out var n)) { a = Math.Clamp(n, 0, 1); return true; }
        return false;
    }

    // Serializes the current color in the requested output Format.
    private string FormatColor() => Format switch
    {
        ColorFormat.Rgb => RgbString(),
        ColorFormat.Hsl => HslString(),
        _ => AlphaToHex(),
    };

    private string RgbString()
    {
        HslToRgb(_hue, _saturation, _lightness, out var r, out var g, out var b);
        return _alpha >= 1.0
            ? $"rgb({r}, {g}, {b})"
            : $"rgba({r}, {g}, {b}, {_alpha.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})";
    }

    private string HslString()
    {
        var h = (int)Math.Round(_hue);
        var s = (int)Math.Round(_saturation);
        var l = (int)Math.Round(_lightness);
        return _alpha >= 1.0
            ? $"hsl({h}, {s}%, {l}%)"
            : $"hsla({h}, {s}%, {l}%, {_alpha.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture)})";
    }

    private static void RgbToHsl(int r, int g, int b, out double h, out double s, out double l)
    {
        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double max = Math.Max(rf, Math.Max(gf, bf));
        double min = Math.Min(rf, Math.Min(gf, bf));
        double delta = max - min;
        l = (max + min) / 2.0;
        if (delta == 0) { h = 0; s = 0; l *= 100; return; }
        s = delta / (1 - Math.Abs(2 * l - 1));
        if (max == rf)      h = 60 * (((gf - bf) / delta) % 6);
        else if (max == gf) h = 60 * ((bf - rf) / delta + 2);
        else                h = 60 * ((rf - gf) / delta + 4);
        if (h < 0) h += 360;
        s *= 100; l *= 100;
    }

    private static void HslToRgb(double h, double s, double l, out int r, out int g, out int b)
    {
        s /= 100; l /= 100;
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        double m = l - c / 2;
        double rf, gf, bf;
        if      (h < 60)  { rf = c; gf = x; bf = 0; }
        else if (h < 120) { rf = x; gf = c; bf = 0; }
        else if (h < 180) { rf = 0; gf = c; bf = x; }
        else if (h < 240) { rf = 0; gf = x; bf = c; }
        else if (h < 300) { rf = x; gf = 0; bf = c; }
        else              { rf = c; gf = 0; bf = x; }
        r = (int)Math.Round((rf + m) * 255);
        g = (int)Math.Round((gf + m) * 255);
        b = (int)Math.Round((bf + m) * 255);
    }
}
