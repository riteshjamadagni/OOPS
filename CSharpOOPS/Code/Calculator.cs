using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class Cal
    {
        int a, b;
        public void GetData(int a, int b)
        {
            this.a = a;
            this.b = b;
        }

        public void Calculate()
        {
            char c;
            do
            {
                Console.WriteLine("Choose Option: \n1.Addition \n2.Substraction \n3.Multiplication \n4.Division");
                int n = int.Parse(Console.ReadLine());
                switch (n)
                {
                    case 1:
                        Console.WriteLine($"Addition Of {a} and {b} = {a + b}");
                        break;

                    case 2:
                        Console.WriteLine($"Substraction Of {a} and {b} = {a - b}");
                        break;

                    case 3:
                        Console.WriteLine($"Multiplication Of {a} and {b} = {a * b}");
                        break;

                    case 4:
                        if (b > 0)
                            Console.WriteLine($"Division Of {a} and {b} s= {a / b}");
                        break;
                    default:
                        Console.WriteLine("Invalid Choosen Option.");
                        break;
                }
                Console.WriteLine("If you want to repeat then press 'y' ");
                c = char.Parse(Console.ReadLine());

            } while (c == 'y');
        }
        class Calculator
        {
            static void Main(string[] args)
            {
                int a, b;
                Console.WriteLine("Enter two numbers:");
                a = int.Parse(Console.ReadLine());
                b = int.Parse(Console.ReadLine());

                Cal c = new Cal();
                c.GetData(a, b);
                c.Calculate();

            }


        }
    }

}