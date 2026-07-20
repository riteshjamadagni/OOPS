using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Constructors
{
    using System;

    class Program3
    {
        public double p, n, r;

        public Program3(double p, double n, double r)
        {
            this.p = p;
            this.n = n;
            this.r = r;

        }
    }

    class ParameterizedConDemo
    {
        static void Main(string[] args)
        {
            Program3 p1 = new Program3(10, 12, 13);

            
        }
    }
}
