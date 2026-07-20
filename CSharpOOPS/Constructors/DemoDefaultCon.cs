using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Constructors
{
    class Program
    {
        
        public Program()
        {
            Console.WriteLine("This is Default Constructor");
        }
     
    }

    class DemoDefaultCon
    {
        static double p, n, r, si;
        static void Main(string[] args)
        {
            Program p1 = new Program();
            Console.WriteLine("Enter Values of p, n, r:");
            p = double.Parse(Console.ReadLine());
            n = double.Parse(Console.ReadLine());
            r = double.Parse(Console.ReadLine());
            si = p * n * r / 100;
            Console.WriteLine("Simple Intrest:" + si);

        }
    }
}
