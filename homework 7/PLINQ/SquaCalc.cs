using System;
using System.Linq;

namespace PLINQ
{
    public class SquaCalc
    {
        public long Calculate(int[] numbers)
        {
            return numbers
                .AsParallel()
                .Select(n => (long)n * n)
                .Sum();
        }
    }
}
