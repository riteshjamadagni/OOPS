using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ssSoftTechPractice.OOPS.Inheritance.Abstraction
{
    abstract class BankAccount
    {
        public static int acc_no;
        public static string cName;
        public static double total;

        public abstract void Deposit();
        public abstract void Withdraw();

        public void GetData(int a, string b, double c)
        {
            acc_no = a;
            cName = b;
            total = c;
        }

        public void Display()
        {
            Console.WriteLine($"Account No. :" + acc_no);
            Console.WriteLine($"Customer Name:" + cName);
            Console.WriteLine($"Total Amount:" + total);
        }
    }

    class SavingsAccount : BankAccount
    {
        double d, w;
        public override void Deposit()
        {
            Console.WriteLine("Enter Deposit Amount:");
            d = double.Parse(Console.ReadLine());
            total += d;
            Console.WriteLine($"Deposited Amount:{d} and Total Amount: {total}");
            Console.WriteLine("-----------");

        }
        public override void Withdraw()
        {
            Console.WriteLine("Enter Withdraw Amount:");
            w = double.Parse(Console.ReadLine());
            total -= w;
            Console.WriteLine($"Withdraw Amount:{d} and Total Amount: {total}");
            Console.WriteLine("-----------");
        }
    }
    class CurrentAccount : BankAccount
    {
        double d, w;
        public override void Deposit()
        {
            Console.WriteLine("Enter Deposit Amount:");
            d = double.Parse(Console.ReadLine());
            total += d;
            Console.WriteLine($"Deposited Amount:{d} and Total Amount: {total}");
            Console.WriteLine("-----------");
        }
        public override void Withdraw()
        {
            Console.WriteLine("Enter Withdraw Amount:");
            w = double.Parse(Console.ReadLine());
            total -= w;
            Console.WriteLine($"Withdraw Amount:{d} and Total Amount: {total}");
            Console.WriteLine("-----------");
        }

        static void Main(string[] args)
        {
            SavingsAccount s = new SavingsAccount();
            CurrentAccount c = new CurrentAccount();

            Console.WriteLine("Choose \n1.Savings Account \n2.Current Account");
            int n = int.Parse(Console.ReadLine());

            int a = 0;

            do
            {

                switch (n)
                {
                    case 1:
                        Console.WriteLine("Enter Account Number:");
                        acc_no = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Customer Name:");
                        cName = Console.ReadLine();
                        Console.WriteLine("===================================");
                        Console.WriteLine("Savings Account Details:");
                        s.Display();


                        int choice;
                        do
                        {
                            Console.WriteLine("Choose \n1.Deposit 2.Withdraw 3.Exit");
                            choice = int.Parse(Console.ReadLine());
                            Console.WriteLine("-----------");
                            if (choice == 1)
                                s.Deposit();
                            else
                                 if (choice == 2)
                                s.Withdraw();

                        } while (choice != 3);



                        Console.WriteLine("Total Amount:" + total);
                        Console.WriteLine("---------------------------------------------");
                        break;

                    case 2:
                        Console.WriteLine("Enter Account Number:");
                        acc_no = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Customer Name:");
                        cName = Console.ReadLine();
                        Console.WriteLine("Current Account Details:");
                        Console.WriteLine("----------------------------");
                        c.Display();

                        int c1 =0;
                        do
                        {
                            Console.WriteLine("Choose \n1.Deposit 2.Withdraw 3.Exit");
                            c1 = int.Parse(Console.ReadLine());
                            Console.WriteLine("-----------");
                            if (c1 == 1)
                                c.Deposit();
                            else
                                 if (c1 == 2)
                                c.Withdraw();

                        } while (c1 != 3);

                        Console.WriteLine("Total Amount:" + total);
                        Console.WriteLine("---------------------------------------------");
                        break;
                        

                    default:
                        Console.WriteLine("Enter Valid Information");
                        break;



                }

                Console.WriteLine("If you want to repeat process the enter 1");
                a = int.Parse(Console.ReadLine());
                Console.WriteLine("=======================================");

            } while(a==1);

           

        }
    }
}
