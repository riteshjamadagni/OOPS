using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class Fact
    {
        int a, fact = 1;
        public void GetData(int a)
        {
            this.a = a;
        }

        public void CalFact() 
        { 
            for(int i=1; i <= a; i++)
            {
                fact = fact * i;
            }
        }

        public void Display()
        {
            Console.WriteLine($"Factorial of {a} is {fact}");
        }


    }
    class Factorial
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number: ");
            int a = int.Parse(Console.ReadLine());

            Fact f= new Fact();

            f.GetData(a);
            f.CalFact();
            f.Display();

        }
    }
}
