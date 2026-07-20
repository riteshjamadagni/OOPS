//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ssSoftTechPractice.OOPS.ExeptionHandling
//{
//    class AgeException : Exception
//    {
//        public AgeException(string message) : base(message)
//        {

//        }
//    }

//    class Below18Exception : Exception
//    {
//        public Below18Exception(string message) : base(message)
//        {
//        }
//    }
//    class CustomException
//    {
//        static void Main(string[] args)
//        {
//            int age;
//            Console.WriteLine("Enter your age: ");
//            age = int.Parse(Console.ReadLine());

//            try
//            {
//                if (age < 0)
//                {
//                    throw new AgeException("Age must be Positive");
//                }
//                else
//                {
//                    Console.WriteLine("Your age is: " + age);
//                }

//                try
//                {
//                    if(age>0 && age<18)
//                    {
//                        throw new Below18Exception("Not eligible for Voting");
//                    }
//                    else
//                    {
//                        Console.WriteLine("Eligible for vote");
//                    }
//                }
//                catch(Exception ex)
//                {
//                    Console.WriteLine(ex.Message);
//                }
//            }
//            catch(Exception ex)
//            {
//                Console.WriteLine(ex.Message);
//            }
           
//        }
            
//    }
//}
