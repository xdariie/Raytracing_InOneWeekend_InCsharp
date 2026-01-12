using System.Collections.Generic;

namespace RayTracing
{
    public class HittableList : IHittable
    {
        private readonly List<IHittable> objects = new();

        public HittableList() { }

        public HittableList(IHittable obj)
        {
            Add(obj);
        }

        public void Clear()
        {
            objects.Clear();
        }

        public void Add(IHittable obj)
        {
            objects.Add(obj);
        }

        public bool Hit(Ray r, Interval rayT, out HitRecord rec)
        {
            rec = default;

            HitRecord tempRec;
            bool hitAnything = false;
            double closestSoFar = rayT.Max;

            foreach (var obj in objects)
            {
                if (obj.Hit(r, new Interval(rayT.Min, closestSoFar), out tempRec))
                {
                    hitAnything = true;
                    closestSoFar = tempRec.T;
                    rec = tempRec;
                }
            }

            return hitAnything;
        }
    }
}