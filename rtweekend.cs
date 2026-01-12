using System;

namespace RayTracing
{
    public static class Utils
    {
        // Constants
        public const double Pi = 3.1415926535897932385;
        public const double Infinity = double.PositiveInfinity;

        private static readonly Random rng = new Random();

        // Utility Functions
        public static double DegreesToRadians(double degrees)
        {
            return degrees * Pi / 180.0;
        }

        // Returns a random real in [0,1)
        public static double RandomDouble()
        {
            return rng.NextDouble();
        }

        // Returns a random real in [min, max)
        public static double RandomDouble(double min, double max)
        {
            return min + (max - min) * RandomDouble();
        }
    }
}