namespace SharedExpressions
{
    public static class DoubleExpressions
    {
        public static bool EqualsDouble(this double left, double right)
        {
            return Math.Abs(left - right) < 0.0000001;
        }

        public static bool LessDouble(this double left, double right)
        {
            return left < right - 0.0001;
        }

        public static bool MoreDouble(this double left, double right)
        {
            return left > right + 0.0001;
        }

        public static int Round(this double d)
        {
            return (int)d.Round(0);
        }

        public static double Round(this double d, int digits)
        {
            return Math.Round(d, digits, MidpointRounding.AwayFromZero);
        }
    }
}