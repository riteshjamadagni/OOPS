using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class RevNum
    {
        int a, revNum=0, d;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void Cal()
        {
            while (a > 0)
            {
                d = a % 10;
                revNum = (revNum * 10) + d;
                a /= 10;
            }
        }

        public void Display()
        {
            Console.WriteLine($"Reversed number: {revNum}");
        }
    }
    class ReverseNum
    {
        static void Main(string[] args)
        {
            RevNum r = new RevNum();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());

            r.GetData(n);
            r.Cal();
            r.Display();
        }
    }
}
