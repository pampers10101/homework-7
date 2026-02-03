using System;
using System.Linq;

namespace PLINQ
{
    public class ChetCalc
    {
        public int Count(int[] numbers)
        {
            return numbers
                .AsParallel()
                .Where(n => n % 2 == 0)
                .Count();
        }
    }
}
