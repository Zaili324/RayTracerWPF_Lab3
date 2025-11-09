
using System;
using System.Collections.Generic;

namespace RaytracerWPF
{
    public interface IHittable
    {
        bool Hit(in Ray r, double tMin, double tMax, out HitRecord rec);
    }

    public struct HitRecord
    {
        public Vec Point;
        public Vec Normal;
        public double T;
        public Vec Color;
    }

    public class Sphere : IHittable
    {
        public Vec Center;
        public double Radius;
        public Vec Color;

        public Sphere(Vec c, double r, Vec color) { Center = c; Radius = r; Color = color; }

        public bool Hit(in Ray r, double tMin, double tMax, out HitRecord rec)
        {
            rec = default;
            var oc = r.Origin - Center;
            var a = r.Dir.Dot(r.Dir);
            var half_b = oc.Dot(r.Dir);
            var c = oc.Dot(oc) - Radius*Radius;
            var discriminant = half_b*half_b - a*c;
            if (discriminant < 0) return false;
            var sqrtd = Math.Sqrt(discriminant);

            var root = (-half_b - sqrtd) / a;
            if (root < tMin || root > tMax)
            {
                root = (-half_b + sqrtd) / a;
                if (root < tMin || root > tMax) return false;
            }

            rec.T = root;
            rec.Point = r.At(rec.T);
            rec.Normal = (rec.Point - Center) / Radius;
            rec.Color = Color;
            return true;
        }
    }

    public class Scene
    {
        public List<IHittable> Objects { get; } = new();
        public Vec LightPos { get; set; } = new Vec(5,5,-2);
        public Camera Camera { get; set; } = Camera.CreateLookAt(new Vec(0,0,0), new Vec(0,0,-1), new Vec(0,1,0), 60, 16.0/9.0);
    }
}
