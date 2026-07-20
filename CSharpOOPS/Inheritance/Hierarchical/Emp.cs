using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance.Hierarchical
{
    //Hierarchical without Constructor
    class Person
    {
        int age;
        string name;
        
        public void GetData(int age,string name)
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

    class Student:Person
    {
        int roll, per;

        public void GetData(int roll, int per, int age, string name)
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


    }
    class Emp:Person
    {
        double sal;

        public void Getdata(int sal,int age,string name)
        {
            base.GetData(age,name);
            this.sal = sal;
        }

        public void Display()
        {
            base.Display();
            Console.WriteLine("Salary:" + sal);
        }
        static void Main(string[] args)
        {

            Student s = new Student();
            s.GetData(101, 85, 20, "Ritesh");
            s.Display();

            Console.WriteLine("----------------");

            Emp e = new Emp();
            e.Getdata(25000, 30, "Rahul");
            e.Display();

            Console.ReadLine();


        }

    }
}
