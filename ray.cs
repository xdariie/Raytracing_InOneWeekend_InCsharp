
namespace RayTracing
{
    using Point3 = Vec3;
    public struct Ray
    {
        public Point3 Origin;
        public Vec3 Direction;

        public Ray(Point3 origin, Vec3 direction)
        {
            Origin = origin;
            Direction = direction;
        }

        // P(t) = origin + t * direction
        public Point3 At(double t)
        {
            return Origin + t * Direction;
        }
    }
}