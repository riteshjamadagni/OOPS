using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class SortedListFunctions
    {
        static void Main(string[] args)
        {
            SortedList sl = new SortedList();

            sl.Add(103, "Ritesh");
            sl.Add(101, "Amit");
            sl.Add(102, "Sagar");

            Console.WriteLine("Original SortedList:");
            foreach(var key in sl.Keys)
            {
                Console.WriteLine($"{key}: {sl[key]}");
            }

      
            Console.WriteLine("\nCount = " + sl.Count);

      
            Console.WriteLine("Contains Key 101 : " + sl.ContainsKey(101));

      
            Console.WriteLine("Contains Value Sagar : " + sl.ContainsValue("Sagar"));

     
            Console.WriteLine("Index Of Key 102 : " + sl.IndexOfKey(102));

            Console.WriteLine("Index Of Value Amit : " + sl.IndexOfValue("Amit"));

  
            sl.Remove(101);
            Console.WriteLine("\nAfter Remove(101):");
            foreach (var key in sl.Keys)
            {
                Console.WriteLine($"{key}: {sl[key]}");
            }

            sl.RemoveAt(0);
            Console.WriteLine("\nAfter RemoveAt(0):");
            foreach (var key in sl.Keys)
            {
                Console.WriteLine($"{key}: {sl[key]}");
            }


            sl.Add(104, "Rahul");



            Console.WriteLine("\nKeys:");
            foreach (var key in sl.Keys)
            {
                Console.WriteLine(key);
            }

            Console.WriteLine("\nValues:");
            foreach (var value in sl.Values)
            {
                Console.WriteLine(value);
            }


            sl.Clear();
            Console.WriteLine("\nAfter Clear()");

            foreach (var key in sl.Keys)
            {
                Console.WriteLine($"{key}: {sl[key]}");
            }
            Console.WriteLine("Count = " + sl.Count);


        }
    }
}
