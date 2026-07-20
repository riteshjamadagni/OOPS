using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.StaticKeyword
{
    class Demo
    {
        public static int a=1;
        int b=2, c=3;

        public static void Show()
        {
            Console.WriteLine("Value of a:"+a);
        }

        public void Display()

        {
            Console.WriteLine("Values of b and c:" + b + " and " + c);
        }       
    }
    class DemoStaticMethod
    {
        static void Main(string[] args)
        { 
            Demo d = new Demo();
            Demo.Show();
            d.Display();
        }
      

    }
}
