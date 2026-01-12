using System;
using System.IO;

namespace RayTracing
{
    using Point3 = Vec3;
    public class Camera
    {
        // Public settings
        public double AspectRatio = 1.0;
        public int ImageWidth = 100;
        public int SamplesPerPixel = 10;
        public int MaxDepth = 10;

        public double Vfov = 90;
        public Point3 LookFrom = new Point3(0, 0, 0);
        public Point3 LookAt = new Point3(0, 0, -1);
        public Vec3 VUp = new Vec3(0, 1, 0);

        public double DefocusAngle = 0;
        public double FocusDist = 10;

        // private camera state
        private int imageHeight;
        private double pixelSamplesScale;
        private Point3 center;
        private Point3 pixel00Loc;
        private Vec3 pixelDeltaU;
        private Vec3 pixelDeltaV;
        private Vec3 u, v, w;
        private Vec3 defocusDiskU;
        private Vec3 defocusDiskV;

        public void Render(IHittable world, TextWriter output)
        {
            Initialize();

            output.WriteLine("P3");
            output.WriteLine($"{ImageWidth} {imageHeight}");
            output.WriteLine("255");

            for (int j = 0; j < imageHeight; j++)
            {
                for (int i = 0; i < ImageWidth; i++)
                {
                    Vec3 pixelColor = new Vec3(0, 0, 0);

                    for (int s = 0; s < SamplesPerPixel; s++)
                    {
                        Ray r = GetRay(i, j);
                        pixelColor += RayColor(r, MaxDepth, world);
                    }

                    ColorUtil.WriteColor(
                        output,
                        pixelSamplesScale * pixelColor
                    );
                }
            }
        }

        private void Initialize()
        {
            imageHeight = (int)(ImageWidth / AspectRatio);
            if (imageHeight < 1) imageHeight = 1;

            pixelSamplesScale = 1.0 / SamplesPerPixel;
            center = LookFrom;

            double theta = Utils.DegreesToRadians(Vfov);
            double h = Math.Tan(theta / 2);
            double viewportHeight = 2 * h * FocusDist;
            double viewportWidth = viewportHeight * ((double)ImageWidth / imageHeight);

            w = Vec3.UnitVector(LookFrom - LookAt);
            u = Vec3.UnitVector(Vec3.Cross(VUp, w));
            v = Vec3.Cross(w, u);

            Vec3 viewportU = viewportWidth * u;
            Vec3 viewportV = viewportHeight * -v;

            pixelDeltaU = viewportU / ImageWidth;
            pixelDeltaV = viewportV / imageHeight;

            Point3 viewportUpperLeft =
                center - FocusDist * w - viewportU / 2 - viewportV / 2;

            pixel00Loc = viewportUpperLeft + 0.5 * (pixelDeltaU + pixelDeltaV);

            double defocusRadius =
                FocusDist * Math.Tan(Utils.DegreesToRadians(DefocusAngle / 2));

            defocusDiskU = u * defocusRadius;
            defocusDiskV = v * defocusRadius;
        }

        private Ray GetRay(int i, int j)
        {
            Vec3 offset = SampleSquare();
            Point3 pixelSample =
                pixel00Loc
                + (i + offset.X) * pixelDeltaU
                + (j + offset.Y) * pixelDeltaV;

            Point3 rayOrigin =
                DefocusAngle <= 0 ? center : DefocusDiskSample();

            Vec3 rayDirection = pixelSample - rayOrigin;
            return new Ray(rayOrigin, rayDirection);
        }

        private Vec3 SampleSquare()
        {
            return new Vec3(
                Utils.RandomDouble() - 0.5,
                Utils.RandomDouble() - 0.5,
                0
            );
        }

        private Point3 DefocusDiskSample()
        {
            Vec3 p = Vec3.RandomInUnitDisk();
            return center + p.X * defocusDiskU + p.Y * defocusDiskV;
        }

        private Vec3 RayColor(Ray r, int depth, IHittable world)
        {
            if (depth <= 0)
                return new Vec3(0, 0, 0);

            if (world.Hit(r, new Interval(0.001, Utils.Infinity), out HitRecord rec))
            {
                if (rec.Mat.Scatter(r, rec, out Vec3 attenuation, out Ray scattered))
                    return attenuation * RayColor(scattered, depth - 1, world);

                return new Vec3(0, 0, 0);
            }

            Vec3 unitDirection = Vec3.UnitVector(r.Direction);
            double a = 0.5 * (unitDirection.Y + 1.0);
            return (1.0 - a) * new Vec3(1, 1, 1) + a * new Vec3(0.5, 0.7, 1.0);
        }
    }
}