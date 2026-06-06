using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class FibonacciSeries
    {
        public void FibonacciNumbers(int n)
        {
            int a = 0, b = 1, c;
            Console.WriteLine("Fibonacci Series : ");
            for(int i = 0; i < n;i++)
            {
                Console.Write(" " + a);

                c = a + b;
                a = b;
                b = c;
            }

        }
    }
}
