using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class ArrayListFunctions
    {
        static void Main(string[] args)
        {
            ArrayList arrList = new ArrayList();

            arrList.Add("Hello");
            arrList.Add(123);
            arrList.Add(45.67);
            arrList.Add(true);
            arrList.Add(false);
            Console.WriteLine("ArrayList elements:");
            foreach (var item in arrList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:"+arrList.Count);
           
            Console.WriteLine("-----------------------------------");
            arrList.Remove(123);
            foreach (var item in arrList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + arrList.Count);
            Console.WriteLine("-----------------------------------");
            arrList.Insert(1, "World");
            arrList.Remove(false);
            arrList.RemoveAt(2);
            
            foreach (var item in arrList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + arrList.Count);
            Console.WriteLine("Contains Hello:" + arrList.Contains("Hello"));
            Console.WriteLine("-----------------------------------");

            arrList.Clear();

            Console.WriteLine("\nArrayList elements after clearing:");
            foreach (var item in arrList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + arrList.Count);
            Console.WriteLine("-----------------------------------");


        }
    }
}
