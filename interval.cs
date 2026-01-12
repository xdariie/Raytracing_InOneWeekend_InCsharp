namespace RayTracing
{
    public struct Interval
    {
        public double Min;
        public double Max;

        // default interval is empty
        public Interval()
        {
            Min = Utils.Infinity;
            Max = -Utils.Infinity;
        }

        public Interval(double min, double max)
        {
            Min = min;
            Max = max;
        }

        public double Size()
        {
            return Max - Min;
        }

        //inclusive
        public bool Contains(double x)
        {
            return Min <= x && x <= Max;
        }

        // strict
        public bool Surrounds(double x)
        {
            return Min < x && x < Max;
        }

        public double Clamp(double x)
        {
            if (x < Min) return Min;
            if (x > Max) return Max;
            return x;
        }

        public static readonly Interval Empty =
            new Interval(Utils.Infinity, -Utils.Infinity);

        public static readonly Interval Universe =
            new Interval(-Utils.Infinity, Utils.Infinity);
    }
}