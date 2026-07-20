using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Encapsulation
{
    class Area
    {
        private float pi = 3.14f;
        private float r;
        private float circlearea;


        //read Only
        public float Pi
        {
            get { return pi; } 
        }
        
        //write only
        public float Radius
        {
            set { r = value; }
           
        }

        public void CalculateArea()
        {
            circlearea = pi * r * r;
            
        }

        //Write Only
        public float CircleArea
        {
            get { return circlearea; }
        }
    }
    class ReadOnlyWriteOnly
    {
        static void Main(string[] args)
        {
            Area a = new Area();
            Console.WriteLine("Pi Value"+a.Pi);
            Console.WriteLine("Enter the radius of circle: ");

            a.Radius = float.Parse(Console.ReadLine());
            Console.WriteLine("area of circle:" + a.CircleArea);

        }
    }
}
