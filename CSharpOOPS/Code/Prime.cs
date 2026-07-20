using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CheckPrime
    {
        int a,count=1;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void Check()
        {
            for(int i = 2;i<=a/2;i++)
            {
                if (a % i == 0)
                    count++;
                    break;
            }

            if (count == 1)
                Console.WriteLine($"{a} is Prime Number");
            else
                Console.WriteLine($"{a} is not a Prime Number");

        }
        
    }
    class Prime
    {
        static void Main(string[] args)
        {
            CheckPrime c = new CheckPrime();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());

            c.GetData(n);
            c.Check();

        }
    }
}
