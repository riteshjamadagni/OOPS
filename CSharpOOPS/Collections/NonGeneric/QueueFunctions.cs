using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class QueueFunctions
    {
        static void Main(string[] args)
        {
            Queue queue = new Queue();
            queue.Enqueue("Hello");
            queue.Enqueue(123);
            queue.Enqueue(45.67);
            queue.Enqueue(true);
            queue.Enqueue(false);
            Console.WriteLine("Queue elements:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + queue.Count);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Dequeued element: " + queue.Dequeue());
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("Count:" + queue.Count);
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Peeked element: " + queue.Peek());
            Console.WriteLine("Count:" + queue.Count);

            Console.WriteLine("Contains Hello:" + queue.Contains("Hello"));

            queue.Clear();
            Console.WriteLine("\nQueue elements after clearing:");
            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("Count:" + queue.Count);
            Console.WriteLine("-----------------------------------");
        }

    }
}
