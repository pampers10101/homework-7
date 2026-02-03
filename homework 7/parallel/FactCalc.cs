using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParallelCalculations
{
    public class FactCalc
    {
        public Dictionary<int, long> Compute(int[] numbers)
        {
            var results = new Dictionary<int, long>();

            Parallel.ForEach(numbers, num =>
            {
                if (num < 0)
                    throw new ArgumentException($"Факториал не определён для отрицательного числа: {num}");

                long factorial = 1;
                for (int i = 1; i <= num; i++)
                {
                    factorial *= i;
                }

                lock (results)
                {
                    results[num] = factorial;
                }
            });

            return results;
        }
    }
}
