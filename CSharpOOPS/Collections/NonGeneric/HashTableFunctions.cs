using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class HashTableFunctions
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add("Name", "John");
            ht.Add("Age", 30);
            ht.Add("City", "New York");
            ht.Add("IsStudent", true);
            foreach(var key in ht.Keys)
            {
                Console.WriteLine($"{key}: {ht[key]}");
            }
            Console.WriteLine("Count:" + ht.Count);
            Console.WriteLine();
            ht.ContainsValue(30);
            ht.ContainsKey("City");
     
            Console.WriteLine("-----------------------------------");
            ht.Remove("Age");
            foreach (var key in ht.Keys)
            {
                Console.WriteLine($"{key}: {ht[key]}");
            }
            Console.WriteLine("Count:" + ht.Count);
            Console.WriteLine("Contains Key IsStudent:"+ht.ContainsKey("IsStudent"));
            Console.WriteLine("Contains Value New York:" + ht.ContainsValue("New York"));
            Console.WriteLine("-----------------------------------");

            ht.Clear();
            Console.WriteLine("\nHashtable elements after clearing:");
            foreach (var key in ht.Keys)
            {
                Console.WriteLine($"{key}: {ht[key]}");
            }
            Console.WriteLine("Count:" + ht.Count);
            Console.WriteLine("-----------------------------------");
        }
    }
}
