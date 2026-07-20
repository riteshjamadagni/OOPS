using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Constructors
{
    class Program2
    {
        public static double n;
        static Program2()
        {
            n = 10;
            Console.WriteLine("This is Static Constructor...");

        }

    }
    class DemoStaticCon
    {
        static double p, r, si;
        static void Main(string[] args)
        {
            Program2 p1 = new Program2();
            Console.WriteLine("Enter Values of p,r:");
            p = double.Parse(Console.ReadLine());
            r = double.Parse(Console.ReadLine());
            si = p * (Program2.n) * r / 100;
            Console.WriteLine("Simple Intrest:" + si);


        }

       
    }
}
