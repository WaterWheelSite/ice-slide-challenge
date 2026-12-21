namespace IceSlide.Domain
{
    public struct Vec2
    {
        public Fix X;
        public Fix Y;

        public Vec2(Fix x, Fix y) { X = x; Y = y; }

        public static readonly Vec2 Zero = new Vec2(Fix.Zero, Fix.Zero);

        public static Vec2 operator +(Vec2 a, Vec2 b) { return new Vec2(a.X + b.X, a.Y + b.Y); }
        public static Vec2 operator -(Vec2 a, Vec2 b) { return new Vec2(a.X - b.X, a.Y - b.Y); }
        public static Vec2 operator *(Vec2 a, Fix s) { return new Vec2(a.X * s, a.Y * s); }

        /// <summary>Dot product for small vectors (normals, unit directions).</summary>
        public static Fix Dot(Vec2 a, Vec2 b)
        {
            return new Fix((int)(((long)a.X.Raw * (long)b.X.Raw + (long)a.Y.Raw * (long)b.Y.Raw) >> Fix.Shift));
        }

        /// <summary>Dot product returning long Q16.16 (safe for squared speeds).</summary>
        public static long DotLong(Vec2 a, Vec2 b)
        {
            return ((long)a.X.Raw * (long)b.X.Raw + (long)a.Y.Raw * (long)b.Y.Raw) >> Fix.Shift;
        }

        public static Fix Length(Vec2 v)
        {
            long sq = DotLong(v, v);
            return Fix.SqrtLongQ16(sq);
        }

        public static Vec2 Normalized(Vec2 v)
        {
            Fix len = Length(v);
            if (len.Raw == 0) return Zero;
            return new Vec2(v.X / len, v.Y / len);
        }
    }
}
