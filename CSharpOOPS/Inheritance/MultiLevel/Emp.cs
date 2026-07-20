using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ssSoftTechPractice.OOPS.Inheritance
{

    //Multi level With Constructor
    class Person
    {
        int age;
        string name;

        public Person(int age, string name)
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

    class Stud : Person
    {
        int roll, per;

        public Stud(int roll, int per, int age, string name) : base(age, name)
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
    class Emp : Stud
    {
        int sal; 
        public Emp(int sal,int roll, int per, int age, string name): base(roll,per,age,name)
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

            Emp e1 = new Emp(10000, 12, 87, 23, "abc");
            e1.Display();
             

        }

    }
}

