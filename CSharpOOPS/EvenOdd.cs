using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{

    class CheckEvenOdd
    {
        int a;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void Check()
        {
            if (a % 2 == 0)
            {
                Console.WriteLine("Given Number is Even Number");
            }
            else
            {
                Console.WriteLine("Given is Odd Number");
            }
        }
    }
    class EvenOdd
    {
        static void Main(string[] args)
        {
            CheckEvenOdd a = new CheckEvenOdd();
            a.GetData(34);
            a.Check();
        }
    }
}
