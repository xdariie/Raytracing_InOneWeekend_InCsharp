namespace RayTracing
{
    using Point3 = Vec3;
    public class Sphere : IHittable
    {
        public Point3 Center;
        public double Radius;
        public Material Mat;

        public Sphere(Point3 center, double radius, Material mat)
        {
            Center = center;
            Radius = Math.Max(0, radius);
            Mat = mat;
        }

        public bool Hit(Ray r, Interval rayT, out HitRecord rec)
        {
            rec = default;

            Vec3 oc = Center - r.Origin;

            double a = r.Direction.LengthSquared();
            double h = Vec3.Dot(r.Direction, oc);
            double c = oc.LengthSquared() - Radius * Radius;

            double discriminant = h * h - a * c;
            if (discriminant < 0)
                return false;

            double sqrtd = Math.Sqrt(discriminant);

            // Find the nearest root in range
            double root = (h - sqrtd) / a;
            if (!rayT.Surrounds(root))
            {
                root = (h + sqrtd) / a;
                if (!rayT.Surrounds(root))
                    return false;
            }

            rec.T = root;
            rec.P = r.At(rec.T);

            Vec3 outwardNormal = (rec.P - Center) / Radius;
            rec.SetFaceNormal(r, outwardNormal);
            rec.Mat = Mat;

            return true;
        }
    }
}