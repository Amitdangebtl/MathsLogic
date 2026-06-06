using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingTesting
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter First Number : ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Secode Number : ");
            int m = int.Parse(Console.ReadLine());

            //Class Object

            PalindromNumber palindromNumber = new PalindromNumber();
            SumOfDigit sumOfDigit = new SumOfDigit();
            ReverseNumber reverseNumber = new ReverseNumber();
            CountDigitNumber countDigitNumber = new CountDigitNumber();
            SwapTwoNumbersWithoutThirdVariable swapTwoNumbersWithoutThirdVariable = new SwapTwoNumbersWithoutThirdVariable();
            CheckPrimeNumber checkPrimeNumber = new CheckPrimeNumber();
            PrintPrimeNumbersBetween1toN printPrimeNumbersBetween1ToN = new PrintPrimeNumbersBetween1toN();
            FindFactorial findFactorial = new FindFactorial();
            FibonacciSeries fibonacciSeries = new FibonacciSeries();
            ArmstrongNumber armstrongNumber = new ArmstrongNumber();



            //Call

            Console.WriteLine("Reverse Number : " + reverseNumber.Reverse_Number(n));
            if (palindromNumber.IsPalindromNumber(n))
            {
                Console.WriteLine("Your Number is Palindrom !!");
            }
            else
            {
                Console.WriteLine("Your Number is Not Palindrom !!");
            }
            Console.WriteLine("Sum of Digit is : " + sumOfDigit.Sum(n));
            Console.WriteLine("Digit of Total Count : " + countDigitNumber.CountDigit(n));
            swapTwoNumbersWithoutThirdVariable.Swap_TwoNumbersWithoutThirdVariable(n, m);
            if (checkPrimeNumber.Check_PrimeNumber(n))
            {
                Console.WriteLine("Your Number is Prime Number !!");
            }
            else
            {
                Console.WriteLine("Your Number is Not Prime Number !!");
            }
            printPrimeNumbersBetween1ToN.PrintPrimeNumbers_Between1toN(n);
            Console.WriteLine("That Number Fectorial is : "+ findFactorial.Factorial(n));
            if (armstrongNumber.ArmstrongNum(n))
            {
                Console.WriteLine("Your Number is Armstrong Number !!");
            }
            else
            {
                Console.WriteLine("Your Number is Not Armstrong Number !!");
            }


            fibonacciSeries.FibonacciNumbers(n);


            Console.ReadLine();
        }
    }
}
