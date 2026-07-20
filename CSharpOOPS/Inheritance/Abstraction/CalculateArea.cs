using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance.Abstraction
{
    abstract class Shape
    {
        public static float a;
        public abstract void CalArea();
    
    }

    class Circle:Shape
    {
        
        public override void CalArea()
        {
            Console.WriteLine("Enter Radius of Circle:");
            float r = float.Parse(Console.ReadLine());
            a = 3.14f * r * r;
            Console.WriteLine("Area of Circle:" + a);
        }
        
    }

    class Rectangle:Shape
    {
        public override void CalArea()
        {
            Console.WriteLine("Enter l and b:");
            float l = float.Parse(Console.ReadLine());
            float b = float.Parse(Console.ReadLine());
            a = l * b;
            Console.WriteLine("Area of Rectangle:" + a);
        }
    }

    class Triangle: Shape
    {
        public override void CalArea()
        {
            Console.WriteLine("Enter b and h:");
            float b = float.Parse(Console.ReadLine());
            float h = float.Parse(Console.ReadLine());
            a = 0.5f * b * h;
            Console.WriteLine("Area of Triangle:" + a);
        }
    }
    class CalculateArea
    {
        static void Main(string[] args)
        {
            Circle c = new Circle();
            Rectangle r = new Rectangle();
            Triangle t = new Triangle();

            Console.WriteLine("Choose: \n1.Circle \n2.Rectangle \n3.Triangle");
            int choice = int.Parse(Console.ReadLine());

            switch(choice)
            {
                case 1:
                    c.CalArea();
                    break;

                case 2:
                    r.CalArea();
                    break;

                case 3:
                    t.CalArea();
                    break;

                default:
                    Console.WriteLine("Invalid Choosen Option");
                    break;

            }
        }
    }
}
