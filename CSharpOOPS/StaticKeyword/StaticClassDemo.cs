using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.StaticKeyword
{
    static class DemoClass
    {
        static DemoClass()
        {
            Console.WriteLine("This is Static Class");
        }
        public static void Sum(int a, int b)
        {
            Console.WriteLine("Sum:" + (a + b));
        }

        public static void Mul(int a, int b)
        {
            Console.WriteLine("Multiplication:" + (a * b));
        }
    }
    class StaticClassDemo
    {
        static void Main(string[] args)
        {
            DemoClass.Sum(10, 20);
            DemoClass.Mul(10, 20);
            Console.ReadLine();
        }
    }
}
