using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class EvenOdd
    {
        int a;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void Check()
        {
            if (a%2==0)
                Console.WriteLine($"{a} is Even Number");
            else
                Console.WriteLine($"{a} is Odd Number");

        }
    }
    class CheckEvenOdd
    {
        static void Main(string[] args)
        {
            EvenOdd c = new EvenOdd();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());

            c.GetData(n);
            c.Check();

        }
    }
}
