using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CheckPalindrome
    {
        int a, temp, revNum = 0, d;

        public void GetData(int a)
        {
            this.a = a;
            temp = a;
        }

        public void Cal()
        {
            while (a > 0)
            {
                d = a % 10;
                revNum = (revNum * 10) + d;
                a /= 10;
            }
        }

        public void Display()
        {
            if (temp == revNum)
                Console.WriteLine("Given Number is Palindrome");
            else
                Console.WriteLine("Given Number is not Palindrome");

        }
    }
    class PalindromeNum
    {
        static void Main(string[] args)
        {
            CheckPalindrome c = new CheckPalindrome();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());

            c.GetData(n);
            c.Cal();
            c.Display();

        }
    }
}
