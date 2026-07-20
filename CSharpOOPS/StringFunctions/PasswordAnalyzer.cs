using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.StringFunctions
{
    class PasswordAnalyzer
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Password:");
            string pass = Console.ReadLine();

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;

            if (pass.Length >= 8)
            {
                for (int i = 0; i < pass.Length; i++)
                {
                    if (char.IsUpper(pass[i]))
                        hasUpper = true;

                    else if (char.IsLower(pass[i]))
                        hasLower = true;

                    else if (char.IsDigit(pass[i]))
                        hasDigit = true;

                    else
                        hasSpecial = true;
                }

                if (hasUpper && hasLower && hasDigit && hasSpecial)
                    Console.WriteLine("Strong Password");
                else
                    Console.WriteLine("Weak Password");
            }
            else
            {
                Console.WriteLine("Password must contain at least 8 characters");
            }
        }
    }

}

