using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CheckPosNeg
    {
        int a;

        public void GetData(int a)
        {
            this.a = a;
        }

        public void Check()
        {
            if (a > 0)
                Console.WriteLine($"{a} is Positive Number");
            else
                Console.WriteLine($"{a} is Negative Number");

        }
    }
    class PosNeg
    {
        static void Main(string[] args)
        {
            CheckPosNeg c = new CheckPosNeg();
            Console.WriteLine("Enter Number:");
            int n = int.Parse(Console.ReadLine());
            c.GetData(n);
            c.Check();
        }
        
    }
}
