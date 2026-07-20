using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Inheritance
{
    //Multi level With Constructor
    class Person3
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

    class Stud2 : Person3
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
    class Emp2 : Stud2
    {
        int sal;
        public void  Getdata(int sal, int roll, int per, int age, string name)
        {
            base.GetData(roll, per, age, name);
            this.sal = sal;
        }

        public void Display()
        {
            base.Display();
            Console.WriteLine("Salary:" + sal);
        }
        static void Main(string[] args)
        {

            Emp2 e2 = new Emp2();
            e2.Getdata(12000, 1, 78, 25, "Rohit");
            e2.Display();


        }

    }
}
