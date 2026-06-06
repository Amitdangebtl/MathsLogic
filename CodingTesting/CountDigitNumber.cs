using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class CountDigitNumber
    {
        public int CountDigit(int n)
        {
            int count = 0;
            while(n!=0)
            {
                int digit = n % 10;
                count++;
                n /= 10;
            }
            return count;
        }
    }
}
