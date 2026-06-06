using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class PrintPrimeNumbersBetween1toN
    {
        public bool IsPrime(int n)
        {
            if(n <= 1) return false;

            for(int i = 2; i<= n/2; i++)
            {
                if(n% i == 0)
                {
                    return false;
                }
            }
            return true;
        }

        public void PrintPrimeNumbers_Between1toN(int n)
        {
            Console.WriteLine("Given Number Under accured Prime Numbers : ");
            for(int i = 2;i< n;i++)
            {
                if(IsPrime(i))
                {
                    Console.Write(" "+ i);
                }
            }
        }
    }
}
