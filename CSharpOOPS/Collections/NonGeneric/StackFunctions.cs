using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class StackFunctions
    {
        static void Main(string[] args)
        {
            Stack stack = new Stack();
            stack.Push("Hello");
            stack.Push(123);
            stack.Push(45.67);
            stack.Push(true);
            stack.Push(false);
            Console.WriteLine("Stack elements:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + stack.Count);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Popped element: " + stack.Pop());

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("Count:" + stack.Count);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Peeked element: " + stack.Peek());
            Console.WriteLine("Count:" + stack.Count);
            stack.Contains("Hello");

            
            stack.Push("World");
            Console.WriteLine("After Push World:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + stack.Count);

            Console.WriteLine("-----------------------------------");
            stack.Clear();
            Console.WriteLine("\nStack elements after clearing:");
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
        }
    }
}
