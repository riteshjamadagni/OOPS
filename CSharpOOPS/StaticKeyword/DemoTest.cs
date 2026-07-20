using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.StaticKeyword
{
    class Test
    {
       public static int a;
        int b, c;

        public Test()
        {
            a++;
            b++;
            c++;
        }

        public void Display()
        {
            Console.WriteLine($"a,b,c : {a}, {b}, {c}");
           
        }

    }
    class DemoTest
    {
        static void Main(string[] args)
        {
            Test t1 = new Test();
            t1.Display();
            Test t2 = new Test();
            t2.Display();
            Test t3 = new Test();
            t3.Display();
        }
    }
}
