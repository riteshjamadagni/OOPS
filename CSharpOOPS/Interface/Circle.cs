using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Interface
{
    //One Interface implement in one class
    interface Ishape
    {
        void GetData(int r);
        void Cal();
        void Display();
    }
    class Circle:Ishape
    {
        int r;
        float a;
        public void GetData(int r)
        {
            this.r = r;
        }

        public void Cal()
        {
            a = 3.14f * r * r;
        }

        public void Display()
        {
            Console.WriteLine($"Area of Circle is {a}");
        }

        static void Main(string[] args)
        {
            Circle c = new Circle();
            c.GetData(3);
            c.Cal();
            c.Display();
        }
    }
}
