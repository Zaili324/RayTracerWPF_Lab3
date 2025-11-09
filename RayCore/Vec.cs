
using System;

namespace RaytracerWPF
{
    public struct Vec
    {
        public double X, Y, Z;
        public Vec(double x, double y, double z) { X = x; Y = y; Z = z; }

        public static Vec operator +(Vec a, Vec b) => new Vec(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static Vec operator -(Vec a, Vec b) => new Vec(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static Vec operator *(Vec a, double s) => new Vec(a.X * s, a.Y * s, a.Z * s);
        public static Vec operator *(double s, Vec a) => a * s;
        public static Vec operator /(Vec a, double s) => new Vec(a.X / s, a.Y / s, a.Z / s);

        public double Dot(in Vec b) => X*b.X + Y*b.Y + Z*b.Z;
        public Vec Cross(in Vec b) => new Vec(
            Y*b.Z - Z*b.Y,
            Z*b.X - X*b.Z,
            X*b.Y - Y*b.X
        );

        public double Length() => Math.Sqrt(X*X + Y*Y + Z*Z);
        public Vec Normalized()
        {
            var len = Length();
            return len > 0 ? new Vec(X/len, Y/len, Z/len) : new Vec(0,0,0);
        }
    }
}
