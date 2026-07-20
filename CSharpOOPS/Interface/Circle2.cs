using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Interface
{
    //One interace inherit into another interface
    interface Ishape1
    {
        void getData(int r);
        void Cal();
        
    }
    interface Ishape2:Ishape1
    {
        void Display();
    }


    class Circle2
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
