using System;
using System.IO;

namespace RayTracing
{
    // In the book: using color = vec3;
    // In C# we just treat Vec3 as color (RGB).
    public static class ColorUtil
    {
        public static double LinearToGamma(double linearComponent)
        {
            return (linearComponent > 0.0) ? Math.Sqrt(linearComponent) : 0.0;
        }

        //Write one pixel to PPM stream: "R G B\n"
        public static void WriteColor(TextWriter output, Vec3 pixelColor)
        {
            double r = pixelColor.X;
            double g = pixelColor.Y;
            double b = pixelColor.Z;

            // applying gamma correction
            r = LinearToGamma(r);
            g = LinearToGamma(g);
            b = LinearToGamma(b);

            //clamp to [0.000, 0.999] to avoid hitting 256 after scaling
            var intensity = new Interval(0.000, 0.999);

            int rByte = (int)(256 * intensity.Clamp(r));
            int gByte = (int)(256 * intensity.Clamp(g));
            int bByte = (int)(256 * intensity.Clamp(b));

            output.Write(rByte);
            output.Write(' ');
            output.Write(gByte);
            output.Write(' ');
            output.Write(bByte);
            output.Write('\n');
        }
    }
}