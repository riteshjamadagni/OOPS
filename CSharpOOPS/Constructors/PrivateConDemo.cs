using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Constructors
{
    class Test
    {
        private static Test X;
        private Test()
        {
            Console.WriteLine("Object is Created.");
        }

        public static Test GetInstance()
        {
            if(X==null)
            {
                X = new Test();
            }
            return X;
        }
    }
    class PrivateConDemo
    {
        static void Main(string[] args)
        {
            Test s1 = Test.GetInstance();
            Test s2 = Test.GetInstance();

            Console.WriteLine(object.ReferenceEquals(s1, s2));
        }
    }
}
