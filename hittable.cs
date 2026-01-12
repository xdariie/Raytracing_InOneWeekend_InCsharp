namespace RayTracing
{
    using Point3 = Vec3;
        public struct HitRecord
    {
        public Point3 P; // where ray pointed
        public Vec3 Normal;
        public Material Mat;
        public double T; // distance
        public bool FrontFace; // for example for water it is vital to know if the ray goes from inside or outside

        public void SetFaceNormal(Ray r, Vec3 outwardNormal)
        {
            FrontFace = Vec3.Dot(r.Direction, outwardNormal) < 0;
            Normal = FrontFace ? outwardNormal : -outwardNormal;
        }
    }

    public interface IHittable
    {
        bool Hit(Ray r, Interval rayT, out HitRecord rec);
    }
}