using System;

namespace IceSlide.Domain
{
    /// <summary>Signed Q16.16 fixed-point number (1 unit = 1 px). Pure integer math; deterministic across CPUs.</summary>
    public struct Fix : IComparable<Fix>, IEquatable<Fix>
    {
        public const int Shift = 16;
        public const int OneRaw = 1 << Shift;
        public readonly int Raw;

        public Fix(int raw) { Raw = raw; }

        public static Fix FromInt(int v) { return new Fix(v << Shift); }
        public static Fix FromRaw(int raw) { return new Fix(raw); }
        public static Fix FromDouble(double v) { return new Fix((int)Math.Round(v * OneRaw)); }
        public double ToDouble() { return Raw / (double)OneRaw; }

        public static readonly Fix Zero = new Fix(0);
        public static readonly Fix One = new Fix(OneRaw);
        public static readonly Fix Half = new Fix(OneRaw >> 1);
        public static readonly Fix SqrtHalf = new Fix(46341); // 0.70711 in Q16.16

        public static Fix operator +(Fix a, Fix b) { return new Fix(unchecked(a.Raw + b.Raw)); }
        public static Fix operator -(Fix a, Fix b) { return new Fix(unchecked(a.Raw - b.Raw)); }
        public static Fix operator -(Fix a) { return new Fix(unchecked(-a.Raw)); }
        public static Fix operator *(Fix a, Fix b) { return new Fix((int)(((long)a.Raw * (long)b.Raw) >> Shift)); }
        public static Fix operator /(Fix a, Fix b)
        {
            if (b.Raw == 0) throw new DivideByZeroException("Fix division by zero");
            return new Fix((int)(((long)a.Raw << Shift) / (long)b.Raw));
        }
        public static bool operator <(Fix a, Fix b) { return a.Raw < b.Raw; }
        public static bool operator >(Fix a, Fix b) { return a.Raw > b.Raw; }
        public static bool operator <=(Fix a, Fix b) { return a.Raw <= b.Raw; }
        public static bool operator >=(Fix a, Fix b) { return a.Raw >= b.Raw; }
        public static bool operator ==(Fix a, Fix b) { return a.Raw == b.Raw; }
        public static bool operator !=(Fix a, Fix b) { return a.Raw != b.Raw; }

        public int CompareTo(Fix other) { return Raw.CompareTo(other.Raw); }
        public bool Equals(Fix other) { return Raw == other.Raw; }
        public override bool Equals(object obj) { return obj is Fix && ((Fix)obj).Raw == Raw; }
        public override int GetHashCode() { return Raw; }
        public override string ToString() { return ToDouble().ToString("0.####", System.Globalization.CultureInfo.InvariantCulture); }

        public static Fix Abs(Fix a) { return a.Raw < 0 ? new Fix(unchecked(-a.Raw)) : a; }
        public static Fix Min(Fix a, Fix b) { return a.Raw <= b.Raw ? a : b; }
        public static Fix Max(Fix a, Fix b) { return a.Raw >= b.Raw ? a : b; }

        /// <summary>sqrt(value) in Q16.16 for a non-negative Q16.16 value.</summary>
        public static Fix Sqrt(Fix value)
        {
            if (value.Raw <= 0) return Zero;
            return new Fix((int)Isqrt(((long)value.Raw) << Shift));
        }

        /// <summary>sqrt of a long Q16.16 value (used for squared speeds that exceed int range). Returns Fix.</summary>
        public static Fix SqrtLongQ16(long q16)
        {
            if (q16 <= 0) return Zero;
            return new Fix((int)Isqrt(q16 << Shift));
        }

        /// <summary>Deterministic integer square root: floor(sqrt(n)).</summary>
        public static long Isqrt(long n)
        {
            if (n <= 0) return 0;
            long x = n;
            for (int i = 0; i < 64; i++)
            {
                long nx = (x + n / x) >> 1;
                if (nx >= x) break;
                x = nx;
            }
            while (x > n / x) x--;
            while (x + 1 <= n / (x + 1)) x++;
            return x;
        }
    }
}
