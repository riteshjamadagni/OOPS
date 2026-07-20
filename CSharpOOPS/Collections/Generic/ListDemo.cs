//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ssSoftTechPractice.OOPS.Collections.Generic
//{
//    class Student
//    {
//        static string stdName;
//        static int stdRoll;
//        static int stdAge;

//        public void GetData(string name, int roll, int age)
//        {
//            stdName = name;
//            stdRoll = roll;
//            stdAge = age;
//        }

//        public void ShowData()
//        {
//            Console.WriteLine("Student Name: " + stdName);
//            Console.WriteLine("Student Roll: " + stdRoll);
//            Console.WriteLine("Student Age: " + stdAge);
//        }

//    }
//    class ListDemo
//    { 
//        static void Main(string[] args)
//        {
//            Student s1 = new Student();
//            s1.GetData("Rohit", 101, 22);
            
//            List<Student> a = new List<Student>();
//            a.Add(s1);

//            foreach(var i in a)
//            {
//                i.ShowData();
//            }
//        }
//    }
//}
