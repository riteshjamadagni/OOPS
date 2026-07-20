using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Interface
{
    //Explicit Implementation 
    interface Interface3
    {
        void Show();
    }
    interface Interface4
    {
        void Show();
    }
    
       
    class ExplicitImplementation:Interface3,Interface4
    {
        void Interface3.Show()
        {
            Console.WriteLine("This is Interface3 Show Method");
        }
        void Interface4.Show()
        {
            Console.WriteLine("This is Interface4 Show Method");
        }

        static void Main(string[] args)
        {
            ExplicitImplementation obj = new ExplicitImplementation();

            Interface3 i3 = obj;
            i3.Show();

            Interface4 i4 = obj;
            i4.Show();

        }
    }
}
