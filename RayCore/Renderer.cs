
using System;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RaytracerWPF
{
    public enum RenderMode
    {
        Full,           
        GeometryOnly,   
        DiffuseOnly,    
        ShadowsOnly,    
        Normals
    }
    public class Renderer
    {
        const double EPS = 1e-4;

        public BitmapSource RenderToBitmap(Scene scene, int width, int height, RenderMode mode = RenderMode.Full)
        {
            var stride = width * 4;
            var pixels = new byte[stride * height];

            for (int y = 0; y < height; y++)
            {
                double v = 1.0 - (y + 0.5) / height;
                for (int x = 0; x < width; x++)
                {
                    double u = (x + 0.5) / width;

                    var ray = scene.Camera.GetRay(u, v);
                    var color = Trace(ray, scene, mode); // Передаем режим

                    byte b = (byte)Math.Clamp(color.Z * 255.0, 0, 255);
                    byte g = (byte)Math.Clamp(color.Y * 255.0, 0, 255);
                    byte r = (byte)Math.Clamp(color.X * 255.0, 0, 255);

                    int idx = y * stride + x * 4;
                    pixels[idx + 0] = b;
                    pixels[idx + 1] = g;
                    pixels[idx + 2] = r;
                    pixels[idx + 3] = 255;
                }
            }

            return BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
        }

        private Vec Trace(in Ray ray, Scene scene, RenderMode mode)
        {
            if (!HitWorld(ray, scene, 0.001, double.MaxValue, out var rec))
            {
                return new Vec(0.2, 0.3, 0.8); 
            }

          
            if (mode == RenderMode.GeometryOnly)
            {
                return rec.Color;
            }

           
            if (mode == RenderMode.Normals)
            {
                return new Vec(
                    (rec.Normal.X + 1) * 0.5,
                    (rec.Normal.Y + 1) * 0.5,
                    (rec.Normal.Z + 1) * 0.5
                );
            }

            var lightDir = (scene.LightPos - rec.Point).Normalized();
            double ndotl = Math.Max(0.0, rec.Normal.Dot(lightDir));
            var lightDist = (scene.LightPos - rec.Point).Length();

            var shadowRay = new Ray(rec.Point + rec.Normal * EPS, lightDir);
            bool inShadow = HitWorld(shadowRay, scene, 0.001, lightDist - EPS, out _);

            if (mode == RenderMode.ShadowsOnly)
            {
                return inShadow ? new Vec(0, 0, 0) : new Vec(1, 1, 1);
            }

            double diffuse = inShadow ? 0.0 : ndotl;
            var ambient = 0.1;

            if (mode == RenderMode.DiffuseOnly)
            {
                diffuse = ndotl; 
                inShadow = false;
            }

            var col = rec.Color * (ambient + diffuse);
            return new Vec(Math.Clamp(col.X, 0, 1), Math.Clamp(col.Y, 0, 1), Math.Clamp(col.Z, 0, 1));
        }

        private bool HitWorld(in Ray r, Scene scene, double tMin, double tMax, out HitRecord closest)
        {
            closest = default;
            double closestSoFar = tMax;
            bool hit = false;

            foreach (var obj in scene.Objects)
            {
                if (obj.Hit(r, tMin, closestSoFar, out var rec))
                {
                    hit = true;
                    closestSoFar = rec.T;
                    closest = rec;
                }
            }

            return hit;
        }
    }
}

