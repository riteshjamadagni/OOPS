using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class BrowserHistoryManagementSystem
    {
        static void Main(string[] args)
        {
            string url;
            string CurrentPage= null, PreviousPage=null;
            Stack st = new Stack();
            Console.WriteLine("1.Visit a new webpage. \n2.Display current webpage.\n3.Go Back to previous webpage.\n4.Display complete browsing history.\n5.Clear browsing history.\n6.Count total visited pages.\n7.Search a webpage in history.\n8.Display the last 5 visited pages.\n9.Exit.");
            int choice = 0;
            do
            {
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Url of Page:");
                        url = Console.ReadLine();
                        PreviousPage = CurrentPage;
                        CurrentPage = url;
                        st.Push(url);
                        break;
                    case 2:
                        if(st.Count > 0)
                            Console.WriteLine("Current Webpage:" + CurrentPage);
                        break;
                     

                    case 3:
                        if (st.Count > 0)
                        {
                            Console.WriteLine("Previous Page: " + PreviousPage);
                        }
                        else
                        {
                            Console.WriteLine("History is empty.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("Complete Browsing History:");
                        foreach (var item in st)
                        {
                            Console.WriteLine(item);
                        }
                        break;

                    case 5:
                        st.Clear();
                        Console.WriteLine("Browsing history cleared.");
                        break;

                    case 6:
                        Console.WriteLine("Total visited pages: " + st.Count);
                        break;

                    case 7:
                        Console.Write("Enter URL to search: ");
                        string searchUrl = Console.ReadLine();

                        if (st.Contains(searchUrl))
                            Console.WriteLine("Webpage found in history.");
                        else
                            Console.WriteLine("Webpage not found.");
                        break;

                    case 8:
                        if (st.Count > 0)
                        {
                            Console.WriteLine("Last 5 visited pages:");

                            int count = 0;
                            foreach (var item in st)
                            {
                                Console.WriteLine(item);
                                count++;

                                if (count == 5)
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("History is empty.");
                        }
                        break;

                    case 9:
                        Console.WriteLine("Exiting...");
                        break;
                }

                Console.WriteLine("Enter your choice:");
                choice = int.Parse(Console.ReadLine());
            } while (choice != 9);
        }
    }
}
