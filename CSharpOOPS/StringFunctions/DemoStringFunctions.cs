using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.StringFunctions
{
    class DemoStringFunctions
    {
        static void Main(string[] args)
        {
            string str = "Ritesh";
            Console.WriteLine("String:" + str);

            //String Length
            Console.WriteLine("String Length:" + str.Length);

            //Uppercase and Lowercase
            Console.WriteLine("UpperCase:" + str.ToUpper());
            Console.WriteLine("LowerCase :" + str.ToLower());

            //Indexof()
            Console.WriteLine("Index of i :" + str.IndexOf('i'));

            //Trim()

            string name = "   abc   ";
            Console.WriteLine(name.Trim());

            //Contains()

            Console.WriteLine(str.Contains("te"));

            //StartsWith()
            Console.WriteLine(str.StartsWith("Ri"));

            //EndsWith()
            Console.WriteLine(str.EndsWith("sh"));

            //Replace()
            Console.WriteLine(str.Replace("R", "P"));

            //Substring
            string s = str.Substring(2, 4);
            Console.WriteLine(s);

            //Equals()
            string s1 = "Hello";
            string s2 = "Hello";
            Console.WriteLine(s1.Equals(s2));

            //Concate
            string fname = "Ritesh";
            string lname = "Jamadagni";
            Console.WriteLine(string.Concat(fname, " ", lname));


            //IsNullOrEmpty()
            string q = "";
            Console.WriteLine(string.IsNullOrEmpty(q));

            //Insert() :Inserts a string at a specified position.
            string str1 = "Hello World";
            string result = str1.Insert(5, " C#");
            Console.WriteLine(result);

            //Remove() : Removes characters from a specified position.
            Console.WriteLine(str1.Remove(5));

           // Compare()
            string a1 = "Apple";
            string a2 = "Banana";
            Console.WriteLine(string.Compare(a1, a2));

            //Copy()
            a2 = string.Copy(a1);
            Console.WriteLine(a2);
        }
    }
}
