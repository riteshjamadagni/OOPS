using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS
{
    class TextAnalytics
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Text:");
            string text = Console.ReadLine();
            int charText = 0, words = 1, sentence = 0, vowels = 0, consonent = 0;

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ' || text[i] == '.')
                {
                    words++;
                }
                else
                {
                    charText++;
                }

                if (text[i] == '.')
                {
                    sentence++;
                }

                if (text[i] == 'a' || text[i] == 'e' || text[i] == 'i' || text[i] == 'o' || text[i] == 'u' || text[i] == 'A' || text[i] == 'E' || text[i] == 'I' || text[i] == 'O' || text[i] == 'U')
                {
                    vowels++;
                }
                else if(text[i] != ' ' && text[i] != '.')
                {
                    consonent++;
                }
            }

            Console.WriteLine($"Words:{words} sentences:{sentence} vowels:{vowels} consonent:{consonent} Total characters:{charText}");


        }
    }
}
