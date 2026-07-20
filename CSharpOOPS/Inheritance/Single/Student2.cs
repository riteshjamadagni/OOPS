using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance
{
    class Person2
    {
        int age;
        string name;

        public void GetData(int age, string name)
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

        public void  Getdata(int roll, int per, int age, string name) 
        {
            base.GetData(age, name);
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
            Student2 s1 = new Student2();
            s1.Getdata(12, 89, 23, "abc");
            s1.Display();
        }

    }
}
