using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class PalindromNumber
    {
        public bool IsPalindromNumber(int n)
        {
            int reverse = 0;
            int original = n;
            while (n != 0)
            {
                int digit = n % 10;
                reverse = reverse * 10 + digit;
                n /= 10;
            }
            return reverse == original;
        }   

    }
}
