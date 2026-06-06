using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class SumOfDigit
    {
        public int Sum(int n)
        {
            int sum = 0;
            while(n!=0)
            {
                int digit =  n % 10;
                sum += digit;
                n /= 10;
            }
            return sum;
        }
    }
}
