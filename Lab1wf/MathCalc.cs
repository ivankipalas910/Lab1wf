using System;

namespace Lab1wf
{
    class MathCalc
    {
        public static double F1(double x)
        {
            return Math.Pow(x, 2) + Math.Sin(7 * x);
        }

        public static double F2(double x)
        {
            return Math.Abs(Math.Pow(x, 3) + 10 * x);
        }

        public static double F3(double x)
        {
            return Math.Sqrt(2 * Math.Pow(x, 4) + Math.Pow(x, 2) + 1);
        }
    }
}
