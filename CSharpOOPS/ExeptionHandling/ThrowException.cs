using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.ExeptionHandling
{
    class ThrowException
    {
        static void Main(string[] args)
        {
            int age;
            Console.WriteLine("Enter your age: ");
            age = int.Parse(Console.ReadLine());

            try
            {
                if (age < 0)
                {
                    throw new Exception("Age cannot be negative");
                }
                else
                {
                    Console.WriteLine("Your age is: " + age);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
           
        }
    }
}
