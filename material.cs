namespace RayTracing
{
    public abstract class Material
    {
        public abstract bool Scatter(
            Ray rIn,
            HitRecord rec,
            out Vec3 attenuation,
            out Ray scattered
        );
    }

    // Lambertian (diffuse)
    // матовая
    public class Lambertian : Material
    {
        private readonly Vec3 albedo; //цвет

        public Lambertian(Vec3 albedo)
        {
            this.albedo = albedo;
        }

        public override bool Scatter(
            Ray rIn,
            HitRecord rec,
            out Vec3 attenuation,
            out Ray scattered)
        {
            Vec3 scatterDirection = rec.Normal + Vec3.RandomUnitVector();

            if (scatterDirection.NearZero())
                scatterDirection = rec.Normal;

            scattered = new Ray(rec.P, scatterDirection);
            attenuation = albedo;
            return true;
        }
    }

    //Metal (reflective)
    public class Metal : Material
    {
        private readonly Vec3 albedo;
        private readonly double fuzz;

        public Metal(Vec3 albedo, double fuzz)
        {
            this.albedo = albedo;
            this.fuzz = fuzz < 1 ? fuzz : 1;
        }

        public override bool Scatter(
            Ray rIn,
            HitRecord rec,
            out Vec3 attenuation,
            out Ray scattered)
        {
            Vec3 reflected = Vec3.Reflect(
                Vec3.UnitVector(rIn.Direction),
                rec.Normal
            );

            reflected += fuzz * Vec3.RandomUnitVector();

            scattered = new Ray(rec.P, reflected);
            attenuation = albedo;

            return Vec3.Dot(scattered.Direction, rec.Normal) > 0;
        }
    }

    // Dielectric (glass)
    public class Dielectric : Material
    {
        private readonly double refractionIndex;

        public Dielectric(double refractionIndex)
        {
            this.refractionIndex = refractionIndex;
        }

        public override bool Scatter(
            Ray rIn,
            HitRecord rec,
            out Vec3 attenuation,
            out Ray scattered)
        {
            attenuation = new Vec3(1.0, 1.0, 1.0);

            double ri = rec.FrontFace
                ? (1.0 / refractionIndex)
                : refractionIndex;

            Vec3 unitDirection = Vec3.UnitVector(rIn.Direction);

            double cosTheta = Math.Min(
                Vec3.Dot(-unitDirection, rec.Normal), 1.0);

            double sinTheta = Math.Sqrt(1.0 - cosTheta * cosTheta);

            bool cannotRefract = ri * sinTheta > 1.0;
            Vec3 direction;

            if (cannotRefract ||
                Reflectance(cosTheta, ri) > Utils.RandomDouble())
            {
                direction = Vec3.Reflect(unitDirection, rec.Normal);
            }
            else
            {
                direction = Vec3.Refract(unitDirection, rec.Normal, ri);
            }

            scattered = new Ray(rec.P, direction);
            return true;
        }

        private static double Reflectance(double cosine, double refIdx)
        {
            double r0 = (1 - refIdx) / (1 + refIdx);
            r0 = r0 * r0;
            return r0 + (1 - r0) * Math.Pow(1 - cosine, 5);
        }
    }
}