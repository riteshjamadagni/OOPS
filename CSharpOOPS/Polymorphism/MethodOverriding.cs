using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Polymorphism
{
    class Parent
    {
        public virtual void Show()
        {
            Console.WriteLine("Parent class");
        }
    }

    class Child:Parent
    {
        public override void Show()
        {
            Console.WriteLine("Child class");
        }
    }
    class MethodOverriding
    {
        static void Main(string[] args)
        {
            Parent p = new Child();

            p.Show();

            Child c = new Child();

            c.Show();
        }
    }
}
