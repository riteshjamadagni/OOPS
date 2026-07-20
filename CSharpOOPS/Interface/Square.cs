using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Interface
{
    //Multiple Interfaces implement in One class
    interface Interface1
    {
        void GetData(int r);
        void Cal();
    }
    interface Interface2
    {
        void Display();
    }
    class Square:Interface1,Interface2
    {
        int l;

        float a;
        public void GetData(int l)
        {
            this.l = l;
        }

        public void Cal()
        {
            a = l*l;
        }

        public void Display()
        {
            Console.WriteLine($"Area of Square is {a}");
        }

        static void Main(string[] args)
        {
            Square s = new Square();
            s.GetData(3);
            s.Cal();
            s.Display();
        }
    }
}
