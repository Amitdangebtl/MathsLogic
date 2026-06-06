using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class ArmstrongNumber
    {
        public bool ArmstrongNum(int n)
        {
            int count = 0; int temp = n; int original = n;
            while(temp != 0)
            {
                count++;
                temp /= 10;
            }
            int sum = 0; temp = n;
            while(temp != 0)
            {
                int digit = temp % 10;
                sum += (int)Math.Pow(digit, count);
                temp /= 10;
            }

            return sum == original;
        }
    }
}
