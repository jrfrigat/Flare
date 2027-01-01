using System.Globalization;

namespace Flare.Components;

// Pure color parsing, formatting and RGB/HSL conversion shared by FlareColorPickerPanel and
// FlareColorPicker. Keeping the math here means the trigger and the editing surface cannot disagree
// on what a value parses to or how it is displayed.
internal static class ColorPickerFormat
{
    internal const string DefaultHex = "#ff0000";

    internal static bool TryParseHex(string hex, out int r, out int g, out int b, out double a)
    {
        r = g = b = 0; a = 1.0;
        hex = hex.TrimStart('#').Trim();
        if (hex.Length == 3)
            hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
        if (hex.Length == 6)
        {
            if (!int.TryParse(hex, NumberStyles.HexNumber, null, out var rgb)) return false;
            r = (rgb >> 16) & 0xFF; g = (rgb >> 8) & 0xFF; b = rgb & 0xFF;
            return true;
        }
        if (hex.Length == 8)
        {
            if (!long.TryParse(hex, NumberStyles.HexNumber, null, out var rgba)) return false;
            r = (int)((rgba >> 24) & 0xFF); g = (int)((rgba >> 16) & 0xFF);
            b = (int)((rgba >> 8) & 0xFF); a = (rgba & 0xFF) / 255.0;
            return true;
        }
        return false;
    }

    // Accepts a #hex (3/6/8), a CSS rgb()/rgba() or hsl()/hsla() string. Channels may be 0-255 or
    // a percentage; alpha is 0-1 (or a percentage). Returns RGB + alpha.
    internal static bool TryParseColor(string? value, out int r, out int g, out int b, out double a)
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
            .Split([',', '/'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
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

    internal static bool TryParseHsl(string? value, out double h, out double s, out double l, out double a)
    {
        h = 0; s = 100; l = 50; a = 1.0;
        if (!TryParseColor(value, out var r, out var g, out var b, out a)) return false;
        RgbToHsl(r, g, b, out h, out s, out l);
        return true;
    }

    private static bool TryNumber(string s, out double v) =>
        double.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out v);

    private static bool TryPercent(string s, out double v)
    {
        s = s.Trim().TrimEnd('%');
        return TryNumber(s, out v);
    }

    private static bool TryChannel(string s, out int v)
    {
        v = 0;
        s = s.Trim();
        if (s.EndsWith('%') && TryNumber(s[..^1], out var pct)) { v = (int)Math.Round(Math.Clamp(pct, 0, 100) / 100 * 255); return true; }
        if (TryNumber(s, out var n)) { v = (int)Math.Round(Math.Clamp(n, 0, 255)); return true; }
        return false;
    }

    private static bool TryAlpha(string s, out double a)
    {
        a = 1.0;
        s = s.Trim();
        if (s.EndsWith('%') && TryNumber(s[..^1], out var pct)) { a = Math.Clamp(pct / 100, 0, 1); return true; }
        if (TryNumber(s, out var n)) { a = Math.Clamp(n, 0, 1); return true; }
        return false;
    }

    internal static string AlphaToHex(double h, double s, double l, double a)
    {
        HslToRgb(h, s, l, out var r, out var g, out var b);
        if (a >= 1.0)
            return $"#{r:X2}{g:X2}{b:X2}";
        var alpha = (int)Math.Round(a * 255);
        return $"#{r:X2}{g:X2}{b:X2}{alpha:X2}";
    }

    internal static string FormatColor(double h, double s, double l, double a, ColorFormat format) => format switch
    {
        ColorFormat.Rgb => RgbString(h, s, l, a),
        ColorFormat.Hsl => HslString(h, s, l, a),
        _ => AlphaToHex(h, s, l, a),
    };

    internal static string RgbString(double h, double s, double l, double a)
    {
        HslToRgb(h, s, l, out var r, out var g, out var b);
        return a >= 1.0
            ? $"rgb({r}, {g}, {b})"
            : $"rgba({r}, {g}, {b}, {a.ToString("0.###", CultureInfo.InvariantCulture)})";
    }

    internal static string HslString(double h, double s, double l, double a)
    {
        var hi = (int)Math.Round(h);
        var si = (int)Math.Round(s);
        var li = (int)Math.Round(l);
        return a >= 1.0
            ? $"hsl({hi}, {si}%, {li}%)"
            : $"hsla({hi}, {si}%, {li}%, {a.ToString("0.###", CultureInfo.InvariantCulture)})";
    }

    // Formats any accepted color expression in the requested output format; unparseable input falls
    // back to the default red exactly as the picker state does.
    internal static string FormatValue(string? value, ColorFormat format)
    {
        if (!TryParseHsl(value, out var h, out var s, out var l, out var a))
            TryParseHsl(DefaultHex, out h, out s, out l, out a);
        return FormatColor(h, s, l, a, format);
    }

    // The opaque/alpha hex for inline swatches, or null when the value is not a color.
    internal static string? HexValue(string? value) =>
        TryParseHsl(value, out var h, out var s, out var l, out var a) ? AlphaToHex(h, s, l, a) : null;

    internal static string SwatchStyle(string? value)
    {
        var hex = HexValue(value);
        return hex is null ? string.Empty : $"background:{hex}";
    }

    internal static void RgbToHsl(int r, int g, int b, out double h, out double s, out double l)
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

    internal static void HslToRgb(double h, double s, double l, out int r, out int g, out int b)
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
