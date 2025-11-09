
using System;

namespace RaytracerWPF
{
    public class Camera
    {
        private Vec origin, lowerLeft, horizontal, vertical;

        private Camera() { }

        public static Camera CreateLookAt(Vec eye, Vec center, Vec up, double fovDeg, double aspect)
        {
            var cam = new Camera();
            double theta = fovDeg * Math.PI / 180.0;
            double h = Math.Tan(theta / 2.0);
            double viewportHeight = 2.0 * h;
            double viewportWidth = aspect * viewportHeight;

            var w = (eye - center).Normalized();
            var u = up.Cross(w).Normalized();
            var v = w.Cross(u);

            cam.origin = eye;
            cam.horizontal = u * viewportWidth;
            cam.vertical = v * viewportHeight;
            cam.lowerLeft = eye - cam.horizontal/2 - cam.vertical/2 - w;

            return cam;
        }

        public Ray GetRay(double s, double t)
        {
            var dir = (lowerLeft + s*horizontal + t*vertical - origin).Normalized();
            return new Ray(origin, dir);
        }
    }
}
