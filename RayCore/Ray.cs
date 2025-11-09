
namespace RaytracerWPF
{
    public struct Ray
    {
        public Vec Origin;
        public Vec Dir;
        public Ray(in Vec origin, in Vec dir) { Origin = origin; Dir = dir; }

        public Vec At(double t) => Origin + Dir * t;
    }
}
