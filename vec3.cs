using System;

namespace RayTracing
{
    // Alias (like point3 in C++)
    using Point3 = Vec3;
    
    public struct Vec3
    {
        
        public double X;
        public double Y;
        public double Z;

        public Vec3(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double Length()
        {
            return Math.Sqrt(LengthSquared());
        }

        public double LengthSquared()
        {
            return X * X + Y * Y + Z * Z;
        }

        public bool NearZero()
        {
            const double s = 1e-8;
            return Math.Abs(X) < s && Math.Abs(Y) < s && Math.Abs(Z) < s;
        }

        // Random vectors
        public static Vec3 Random()
        {
            return new Vec3(
                Utils.RandomDouble(),
                Utils.RandomDouble(),
                Utils.RandomDouble()
            );
        }

        public static Vec3 Random(double min, double max)
        {
            return new Vec3(
                Utils.RandomDouble(min, max),
                Utils.RandomDouble(min, max),
                Utils.RandomDouble(min, max)
            );
        }

        // Operator overloads
        public static Vec3 operator -(Vec3 v)
            => new Vec3(-v.X, -v.Y, -v.Z);

        public static Vec3 operator +(Vec3 u, Vec3 v)
            => new Vec3(u.X + v.X, u.Y + v.Y, u.Z + v.Z);

        public static Vec3 operator -(Vec3 u, Vec3 v)
            => new Vec3(u.X - v.X, u.Y - v.Y, u.Z - v.Z);

        // Component-wise multiplication (used for color)
        public static Vec3 operator *(Vec3 u, Vec3 v)
            => new Vec3(u.X * v.X, u.Y * v.Y, u.Z * v.Z);

        public static Vec3 operator *(double t, Vec3 v)
            => new Vec3(t * v.X, t * v.Y, t * v.Z);

        public static Vec3 operator *(Vec3 v, double t)
            => t * v;

        public static Vec3 operator /(Vec3 v, double t)
            => (1 / t) * v;

        public static double Dot(Vec3 u, Vec3 v)
        {
            return u.X * v.X + u.Y * v.Y + u.Z * v.Z;
        }

        public static Vec3 Cross(Vec3 u, Vec3 v)
        {
            return new Vec3(
                u.Y * v.Z - u.Z * v.Y,
                u.Z * v.X - u.X * v.Z,
                u.X * v.Y - u.Y * v.X
            );
        }

        public static Vec3 UnitVector(Vec3 v)
        {
            return v / v.Length();
        }

     
        //Depth of Field
        public static Vec3 RandomInUnitDisk()
        {
            while (true)
            {
                var p = new Vec3(
                    Utils.RandomDouble(-1, 1),
                    Utils.RandomDouble(-1, 1),
                    0
                );

                if (p.LengthSquared() < 1)
                    return p;
            }
        }

        public static Vec3 RandomUnitVector()
        {
            while (true)
            {
                var p = Random(-1, 1);
                var lenSq = p.LengthSquared();

                if (lenSq > 1e-160 && lenSq <= 1.0)
                    return p / Math.Sqrt(lenSq);
            }
        }

        public static Vec3 RandomOnHemisphere(Vec3 normal)
        {
            var onUnitSphere = RandomUnitVector();
            // смотрят ли в одно направление
            return Dot(onUnitSphere, normal) > 0.0
                ? onUnitSphere
                : -onUnitSphere;
        }

        public static Vec3 Reflect(Vec3 v, Vec3 n)
        {
            return v - 2 * Dot(v, n) * n;
        }

        public static Vec3 Refract(Vec3 uv, Vec3 n, double etaiOverEtat)
        {
            var cosTheta = Math.Min(Dot(-uv, n), 1.0);
            var rOutPerp = etaiOverEtat * (uv + cosTheta * n);
            var rOutParallel =
                -Math.Sqrt(Math.Abs(1.0 - rOutPerp.LengthSquared())) * n;

            return rOutPerp + rOutParallel;
        }
    }

    
}