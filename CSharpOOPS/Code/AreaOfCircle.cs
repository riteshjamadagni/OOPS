using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ssSoftTechPractice;
using ssSoftTechPractice.OOPS;

namespace ssSoftTechPractice.OOPS
{
    class Circle
    {
        float r, a;

        public void GetData(float r)
        {
            this.r = r;
        }
        public void Area()
        {
            a = 3.14f * r * r;
            Console.WriteLine("Area of Circle:" + a);
        }
    }

}

    class AreaOfCircle
    {
        static void Main(string[] args)
        {
            Circle c = new Circle();
            Console.WriteLine("Enter radius of Circle:");
            float r = float.Parse(Console.ReadLine());
            c.GetData(r);
            c.Area();

        }
    }

