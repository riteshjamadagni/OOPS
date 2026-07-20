using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Encapsulation
{
    class Circle
    {
        private float r;
        private float a;

        public float Radius
        {
            set{ r= value;}
            get{return r;}
        }

        public void CalculateArea()
        {
            a = 3.14f * r * r;
            Console.WriteLine("Area of Circle is: " + a);
        }
    }
    class CircleArea
    {
       
        static void Main(string[] args)
        {

            Circle c = new Circle();
            Console.WriteLine("Enter the radius of circle: ");
            c.Radius = float.Parse(Console.ReadLine());
            Console.WriteLine("Radius of Circle is: " + c.Radius);  
            c.CalculateArea();


        }
    }
}
