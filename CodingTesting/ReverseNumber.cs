using System;
using CodingTesting;
class ReverseNumber
{
    public int Reverse_Number(int n)
    {
        int reverse = 0;
        while(n!=0)
        {
            int digit = n% 10;
            reverse = reverse*10 + digit;
            n /= 10;
        }
        return reverse;
    }

}