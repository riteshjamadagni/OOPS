using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.ExeptionHandling
{
    class DemoException
    {
        static void Main()
        {
            int[] arr = { 10, 20, 30 };
            int a = 10;
            int b = 0;

            try
            {
              
                int result = a / b;
                Console.WriteLine("Result = " + result);

                Console.WriteLine(arr[5]);
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }

            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Sum of a and b: "+(a+b));
            }









        }
    }
}
