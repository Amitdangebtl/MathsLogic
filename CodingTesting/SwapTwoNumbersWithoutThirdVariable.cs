using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class SwapTwoNumbersWithoutThirdVariable
    {
        public void Swap_TwoNumbersWithoutThirdVariable(int a, int b)
        {
            int C = 0;

            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine("After Swap two Numbers : "+ (a,b));

        }
    }
}
