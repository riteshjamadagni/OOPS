using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CalAddition
    {
        int a, b,sum;

        public void GetData(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        public void Add()
        {
            sum = a + b;
        }
        public void Display()
        {
            Console.WriteLine("Addition of {0} and {1} is {2}", a, b, sum);
        }
    }
    class Addition2Num:CalAddition
    {
        static void Main(string[] args)
        {
            CalAddition c = new CalAddition();
            c.GetData(10, 20);
            c.Add();
            c.Display();

        }
    }
}
