using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance
{
    //Single Inheritance with constructor
    class Person1
    {
        int age;
        string name;

        public Person1(int age, string name)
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

    class Student : Person1
    {
        int roll, per;

        public Student(int roll, int per, int age, string name) : base(age, name)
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

        static void Main(string[] args)
        {
            Student s1 = new Student(12, 86, 24, "Ritesh");
            s1.Display();
        }

    }
}
