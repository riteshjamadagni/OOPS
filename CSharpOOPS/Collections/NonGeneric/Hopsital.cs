using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class Hopsital
    {
        static int pID = 1001, pAge;
        static string pName, pDisease;
        static string nextPatient;
        static void Main(string[] args)
        {
            Queue patientQueue = new Queue();
            Console.WriteLine("===== Hospital Patient Management System =====\n1.Add Patient to Queue \n2.Show All Patients \n3.Call Next Patient \n4.Display Waiting Patients \n5.View First Patient \n6.Count Waiting Patients \n7.Search Patient by ID \n8.Remove All Patients \n9.Display Patients Above Age 60 \n10.Exit");
            Console.WriteLine("Enter your choice: ");
            int choice = 0;

            do
            {
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Patient Name: ");
                        pName = Console.ReadLine();
                        Console.WriteLine("Enter Patient Age: ");
                        pAge = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Patient Disease: ");
                        pDisease = Console.ReadLine();
                        patientQueue.Enqueue(new object[] { pID, pName, pAge, pDisease });
                        pID++;
                        break;

                    case 2:
                        Console.WriteLine("================================================================");
                        Console.WriteLine("\n\t\t\tPatient Details \n(Patient ID, Patient Name, Age, Disease):");
                        foreach (object[] patient in patientQueue)
                        {
                            Console.WriteLine($"{patient[0]}\t{patient[1]}\t{patient[2]}\t{patient[3]}");
                        }

                        Console.WriteLine("================================================================");
                        break;

                    case 3:
                        if (patientQueue.Count > 0)
                        {
                            object[] patient = (object[])patientQueue.Dequeue();

                            Console.WriteLine("\nNext Patient:");
                            Console.WriteLine($"Patient ID: {patient[0]}");
                            Console.WriteLine($"Patient Name: {patient[1]}");
                            Console.WriteLine($"Age: {patient[2]}");
                            Console.WriteLine($"Disease: {patient[3]}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in queue.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("================================================================");
                        Console.WriteLine("\n\t\t\tWaiting Patients:");
                        foreach (object[] patient in patientQueue)
                        {
                            Console.WriteLine($"{patient[0]}\t{patient[1]}\t{patient[2]}\t{patient[3]}");
                        }

                        Console.WriteLine("================================================================");
                        break;

                    case 5:
                        if (patientQueue.Count > 0)
                        {
                            object[] patient = (object[])patientQueue.Peek();
                            Console.WriteLine("\nFirst Patient in Queue:");
                            Console.WriteLine($"ID: {patient[0]}");
                            Console.WriteLine($"Name: {patient[1]}");
                            Console.WriteLine($"Age: {patient[2]}");
                            Console.WriteLine($"Disease: {patient[3]}");
                        }
                        else
                        {
                            Console.WriteLine("No patients in queue.");
                        }
                        break;

                    case 6:
                        Console.WriteLine($"Number of waiting patients: {patientQueue.Count}");
                        break;

                    case 7:
                        Console.WriteLine("Enter Patient ID to search: ");
                        int searchID = int.Parse(Console.ReadLine());
                        bool found = false;
                        foreach (object[] patient in patientQueue)
                        {
                            if ((int)patient[0] == searchID)
                            {
                                Console.WriteLine("\nPatient Found:");
                                Console.WriteLine($"Patient ID: {patient[0]}");
                                Console.WriteLine($"Patient Name: {patient[1]}");
                                Console.WriteLine($"Age: {patient[2]}");
                                Console.WriteLine($"Disease: {patient[3]}");
                                found = true;
                                break;
                            }
                        }
                        break;

                    case 8:
                        patientQueue.Clear();
                        Console.WriteLine("All patients removed from queue.");
                        break;

                    case 9:
                        Console.WriteLine("================================================================");
                        Console.WriteLine("Patients Above Age 60");

                        bool found60 = false;

                        foreach (object[] patient in patientQueue)
                        {
                            if ((int)patient[2] > 60)
                            {
                                Console.WriteLine($"{patient[0]}\t{patient[1]}\t{patient[2]}\t{patient[3]}");
                                found = true;
                            }
                        }

                        if (!found60)
                        {
                            Console.WriteLine("No patients above age 60.");
                        }

                        Console.WriteLine("================================================================");
                        break;


                }
                Console.WriteLine("Enter your choice: ");
                choice = int.Parse(Console.ReadLine());
            } while (choice != 10);
        }
    }
}
