using System;

namespace PrimeChecker
{
    public static class PrimeChecker
    {
        /// <summary>
        /// Checks if a number is prime using sqrt optimization.
        /// </summary>
        public static bool IsPrime(long number)
        {
            if (number <= 1) return false;
            if (number <= 3) return true;
            if (number % 2 == 0 || number % 3 == 0) return false;

            long limit = (long)Math.Sqrt(number);
            for (long i = 5; i <= limit; i += 6)
            {
                if (number % i == 0 || number % (i + 2) == 0)
                    return false;
            }

            return true;
        }
    }
}
