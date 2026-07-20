using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class Factorial
    {
        int a,fact=1;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void CalFact()
        {
            while(a>0)
            {
                fact *= a;
                a--;
            }

            Console.WriteLine($"Factorial : {fact}");
        }
    }
    class FactorialOfNum
    {
        static void Main(string[] args)
        {
            Factorial f = new Factorial();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());

            f.GetData(n);
            f.CalFact();
        }
    }
}
