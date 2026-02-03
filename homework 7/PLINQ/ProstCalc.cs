using System;
using System.Linq;

namespace PLINQ
{
    public class ProstCalc
    {
        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;


            for (int i = 3; i * i <= n; i += 2)
                if (n % i == 0) return false;


            return true;
        }

        public int[] Find(int start, int end)
        {
            return Enumerable.Range(start, end - start + 1)
                .AsParallel()
                .Where(IsPrime)
                .ToArray();
        }
    }
}
