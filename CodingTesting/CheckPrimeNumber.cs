using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class CheckPrimeNumber
    {
        public bool Check_PrimeNumber(int n)
        {
            if(n <= 1) return false;

            for(int i = 2; i <= n/2;i++)
            {
                if(n %  i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
