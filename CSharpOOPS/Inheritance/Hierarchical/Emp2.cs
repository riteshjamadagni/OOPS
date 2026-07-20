using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance.Hierarchical
{
    class Person2
    {
        int age;
        string name;

        public Person2(int age, string name)
        {
            this.age = age;
            this.name = name;
        }

        public void Display()
        {
            Console.WriteLine("Age:" + age);
            Console.WriteLine("Name:" + name);
        }

    }

    class Student2 : Person2
    {
        int roll, per;

        public Student2(int roll, int per, int age, string name) : base(age,name)
        {
            this.roll = roll;
            this.per = per;
        }

        public void Display()
        {
            base.Display();
            Console.WriteLine("Roll:" + roll);
            Console.WriteLine("Percentage:" + per);
        }


    }
    class Emp2 : Person2
    {
        double sal;

        public Emp2(int sal, int age, string name):base(age,name)
        {
            this.sal = sal;
        }

        public void Display()
        {
            base.Display();
            Console.WriteLine("Salary:" + sal);
        }
        static void Main(string[] args)
        {

            Student2 s = new Student2(11, 83, 23, "Ritesh");
            s.Display();

            Console.WriteLine("----------------");

            Emp2 e = new Emp2(25000, 35, "Rahul");
            e.Display();

            Console.ReadLine();


        }

    }
}
