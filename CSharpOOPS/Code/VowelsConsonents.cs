using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class CheckVowelsConsonents
    {
        char c;

        public void GetData(char c)
        {
            this.c = c;
        }

        public void Check()
        {
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u' || c == 'A' || c == 'E' || c == 'I' || c == 'O' || c == 'U')
                Console.WriteLine($"{c} is Vowel");
            else
                Console.WriteLine($"{c} is Consonent");

        }
    }
    class VowelsConsonents
    {
        static void Main(string[] args)
        {
           
            CheckVowelsConsonents c1 = new CheckVowelsConsonents();
            Console.WriteLine("Enter character:");
            char c = char.Parse(Console.ReadLine());

            c1.GetData(c);
            c1.Check();

        }
    }
}
