// Original code was written in C++.
// The original code was taken from here:
// https://github.com/RayTracing/raytracing.github.io/blob/release/books/RayTracingInOneWeekend.html


using System;
using System.IO;

namespace RayTracing
{
    using Point3 = Vec3;
    public static class Program
    {
        public static void Main()
        {
            // World
            var world = new HittableList();

            var groundMaterial = new Lambertian(new Vec3(0.5, 0.5, 0.5));
            world.Add(new Sphere(
                new Point3(0, -1000, 0),
                1000,
                groundMaterial
            ));

            // Random small spheres
            for (int a = -11; a < 11; a++)
            {
                for (int b = -11; b < 11; b++)
                {
                    double chooseMat = Utils.RandomDouble();
                    Point3 center = new Point3(
                        a + 0.9 * Utils.RandomDouble(),
                        0.2,
                        b + 0.9 * Utils.RandomDouble()
                    );

                    if ((center - new Point3(4, 0.2, 0)).Length() > 0.9)
                    {
                        Material sphereMaterial;

                        if (chooseMat < 0.8)
                        {
                            // Diffuse
                            Vec3 albedo =
                                Vec3.Random() * Vec3.Random();
                            sphereMaterial =
                                new Lambertian(albedo);
                        }
                        else if (chooseMat < 0.95)
                        {
                            // Metal
                            Vec3 albedo =
                                Vec3.Random(0.5, 1.0);
                            double fuzz =
                                Utils.RandomDouble(0, 0.5);
                            sphereMaterial =
                                new Metal(albedo, fuzz);
                        }
                        else
                        {
                            // Glass
                            sphereMaterial =
                                new Dielectric(1.5);
                        }

                        world.Add(new Sphere(center, 0.2, sphereMaterial));
                    }
                }
            }

            // Three main spheres
            var material1 = new Dielectric(1.5);
            world.Add(new Sphere(
                new Point3(0, 1, 0),
                1.0,
                material1
            ));

            var material2 = new Lambertian(new Vec3(0.4, 0.2, 0.1));
            world.Add(new Sphere(
                new Point3(-4, 1, 0),
                1.0,
                material2
            ));

            var material3 = new Metal(new Vec3(0.7, 0.6, 0.5), 0.0);
            world.Add(new Sphere(
                new Point3(4, 1, 0),
                1.0,
                material3
            ));

            // Camera
            var cam = new Camera
            {
                AspectRatio = 16.0 / 9.0,
                ImageWidth = 1200,
                SamplesPerPixel = 10,
                MaxDepth = 20,

                Vfov = 20,
                LookFrom = new Point3(13, 2, 3),
                LookAt = new Point3(0, 0, 0),
                VUp = new Vec3(0, 1, 0),

                DefocusAngle = 0.6,
                FocusDist = 10.0
            };

            // Render
            using var writer = Console.Out;
            cam.Render(world, writer);
        }
    }
}
