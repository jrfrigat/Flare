using System.Text;

namespace Flare.Components;

// Matrix placement, masking, format/version info and penalty scoring for the QR encoder.
internal static partial class QrCodeGenerator
{
    private static void PlaceFinder(byte[,] m, bool[,] fn, int row, int col)
    {
        for (int r = -1; r <= 7; r++)
        {
            for (int c = -1; c <= 7; c++)
            {
                int pr = row + r, pc = col + c;
                if (pr < 0 || pc < 0 || pr >= m.GetLength(0) || pc >= m.GetLength(1)) continue;
                fn[pr, pc] = true;
                if (r == -1 || r == 7 || c == -1 || c == 7) { m[pr, pc] = 0; continue; }
                bool dark = (r == 0 || r == 6 || c == 0 || c == 6) ||
                            (r >= 2 && r <= 4 && c >= 2 && c <= 4);
                m[pr, pc] = dark ? (byte)1 : (byte)0;
            }
        }
    }

    private static void PlaceAlignment(byte[,] m, bool[,] fn, int row, int col)
    {
        for (int r = -2; r <= 2; r++)
        {
            for (int c = -2; c <= 2; c++)
            {
                int pr = row + r, pc = col + c;
                // Where an alignment pattern straddles a timing line the modules
                // already carry the identical value, so leaving them is correct.
                if (fn[pr, pc]) continue;
                fn[pr, pc] = true;
                bool dark = r == -2 || r == 2 || c == -2 || c == 2 || (r == 0 && c == 0);
                m[pr, pc] = dark ? (byte)1 : (byte)0;
            }
        }
    }

    private static void PlaceVersionInfo(byte[,] m, bool[,] fn, int size, int version)
    {
        int word = VersionInfoWord(version);
        for (int i = 0; i < 18; i++)
        {
            byte bit = (byte)((word >> i) & 1);
            int a = size - 11 + i % 3;
            int b = i / 3;
            m[a, b] = bit;                 // block below the bottom-left finder
            fn[a, b] = true;
            m[b, a] = bit;                 // block left of the top-right finder
            fn[b, a] = true;
        }
    }

    private static void ReserveFormat(bool[,] fn, int size)
    {
        for (int i = 0; i <= 8; i++) if (!fn[8, i]) fn[8, i] = true;
        for (int i = 0; i <= 7; i++) if (!fn[i, 8]) fn[i, 8] = true;
        for (int i = size - 8; i < size; i++) fn[8, i] = true;
        for (int i = size - 7; i < size; i++) fn[i, 8] = true;
    }

    private static bool[,] ApplyMask(byte[,] m, bool[,] fn, int size, int mask)
    {
        var result = new bool[size, size];
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                bool dark = m[r, c] == 1;
                if (!fn[r, c] && MaskCondition(mask, r, c)) dark = !dark;
                result[r, c] = dark;
            }
        return result;
    }

    private static bool MaskCondition(int mask, int r, int c) => mask switch
    {
        0 => (r + c) % 2 == 0,
        1 => r % 2 == 0,
        2 => c % 3 == 0,
        3 => (r + c) % 3 == 0,
        4 => (r / 2 + c / 3) % 2 == 0,
        5 => (r * c) % 2 + (r * c) % 3 == 0,
        6 => ((r * c) % 2 + (r * c) % 3) % 2 == 0,
        _ => ((r + c) % 2 + (r * c) % 3) % 2 == 0,
    };

    private static void ApplyFormat(bool[,] m, int size, int mask, int levelIdx)
    {
        int fmt = _formatInfo[levelIdx][mask];

        int[] s1HCols = [0, 1, 2, 3, 4, 5, 7, 8];
        for (int i = 0; i < 8; i++)
            m[8, s1HCols[i]] = ((fmt >> (14 - i)) & 1) == 1;

        int[] s1VRows = [7, 5, 4, 3, 2, 1, 0];
        for (int i = 0; i < 7; i++)
            m[s1VRows[i], 8] = ((fmt >> (6 - i)) & 1) == 1;

        for (int i = 0; i < 8; i++)
            m[8, size - 8 + i] = ((fmt >> i) & 1) == 1;

        for (int i = 0; i < 7; i++)
            m[size - 7 + i, 8] = ((fmt >> (14 - i)) & 1) == 1;
    }

    private static int ComputePenalty(bool[,] m, int size)
    {
        int penalty = 0;

        for (int r = 0; r < size; r++)
        {
            int run = 1;
            for (int c = 1; c < size; c++)
            {
                if (m[r, c] == m[r, c - 1]) { run++; if (run == 5) penalty += 3; else if (run > 5) penalty++; }
                else run = 1;
            }
        }
        for (int c = 0; c < size; c++)
        {
            int run = 1;
            for (int r = 1; r < size; r++)
            {
                if (m[r, c] == m[r - 1, c]) { run++; if (run == 5) penalty += 3; else if (run > 5) penalty++; }
                else run = 1;
            }
        }

        for (int r = 0; r < size - 1; r++)
            for (int c = 0; c < size - 1; c++)
                if (m[r, c] == m[r, c + 1] && m[r, c] == m[r + 1, c] && m[r, c] == m[r + 1, c + 1])
                    penalty += 3;

        bool[] pat1 = [true, false, true, true, true, false, true, false, false, false, false];
        bool[] pat2 = [false, false, false, false, true, false, true, true, true, false, true];
        for (int r = 0; r < size; r++)
            for (int c = 0; c <= size - 11; c++)
            {
                if (MatchRow(m, r, c, pat1)) penalty += 40;
                if (MatchRow(m, r, c, pat2)) penalty += 40;
            }
        for (int c = 0; c < size; c++)
            for (int r = 0; r <= size - 11; r++)
            {
                if (MatchCol(m, r, c, pat1)) penalty += 40;
                if (MatchCol(m, r, c, pat2)) penalty += 40;
            }

        int dark = 0;
        for (int r = 0; r < size; r++) for (int c = 0; c < size; c++) if (m[r, c]) dark++;
        int total = size * size;
        int pct = dark * 100 / total;
        int low = pct / 5 * 5, high = low + 5;
        penalty += Math.Min(Math.Abs(low - 50), Math.Abs(high - 50)) * 10;

        return penalty;
    }

    private static bool MatchRow(bool[,] m, int r, int c, bool[] pat)
    {
        for (int i = 0; i < pat.Length; i++) if (m[r, c + i] != pat[i]) return false;
        return true;
    }

    private static bool MatchCol(bool[,] m, int r, int c, bool[] pat)
    {
        for (int i = 0; i < pat.Length; i++) if (m[r + i, c] != pat[i]) return false;
        return true;
    }

    private sealed class BitWriter(int dataCodewords)
    {
        private readonly byte[] _bytes = new byte[dataCodewords];
        public int Length { get; private set; }

        public void Write(int value, int count)
        {
            for (int i = count - 1; i >= 0; i--, Length++)
                if (((value >> i) & 1) == 1) _bytes[Length / 8] |= (byte)(0x80 >> (Length % 8));
        }

        public byte[] ToByteArray() => _bytes;
    }
}
