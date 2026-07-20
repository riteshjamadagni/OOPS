using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CheckArmstrong
    {
        int a, sum = 0, temp, d;

        public void GetData(int a)
        {
            this.a = a;
            temp = a;
        }

        public void Check()
        {
            while (temp > 0)
            {
                d = temp % 10;
                sum = sum + (d * d * d);
                temp = temp / 10;
            }

            if (sum == a)
               Console.WriteLine("Given Number is Armstrong Number");
            else
                Console.WriteLine("Given Number is Not Armstrong Number");
           
        }

    }

    class Armstrong
    {
        static void Main(string[] args)
        {
            int n;
            Console.WriteLine("Enter Number:");
            n = int.Parse(Console.ReadLine());
            CheckArmstrong c = new CheckArmstrong();
            c.GetData(n);
            c.Check();

        }

    }
}
