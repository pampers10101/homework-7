using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParallelCalculations
{
    public class FibCalc
    {
        private long CalculateFibonacci(int n)
        {
            if (n < 0) throw new ArgumentException("Индекс не может быть отрицательным");
            if (n == 0) return 0;
            if (n == 1) return 1;

            long a = 0, b = 1;
            for (int i = 2; i <= n; i++)
            {
                long next = a + b;
                a = b;
                b = next;
            }
            return b;
        }

        public Dictionary<int, long> Compute(int[] indices)
        {
            var results = new Dictionary<int, long>();

            Parallel.ForEach(indices, index =>
            {
                long fibValue = CalculateFibonacci(index);
                lock (results)
                {
                    results[index] = fibValue;
                }
            });

            return results;
        }
    }
}
