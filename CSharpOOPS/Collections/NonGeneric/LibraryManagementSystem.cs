using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{
    class LibraryManagementSystem
    {
        static int bookId = 101;
        static double bookPrice;
        static string bookName, bookAuthor;
        static void Main(string[] args)
        {
            Hashtable htBook = new Hashtable();
            Console.WriteLine("===== Library MANAGEMENT =====\n1.Add Book \n2.Search Book by ID\r\n3.Update Book Price\r\n4.Delete Book\r\n5.Display All Books\r\n6.nCount Books\r\n7.Display Books by Author\r\n8.Most Expensive Book\r\n9.Check Book Availability\r\n10.Library Summary \n11.Exit");
            int choice = 0;
            do
            {
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Book Name:");
                        bookName = Console.ReadLine();
                        Console.WriteLine("Enter Author Name:");
                        bookAuthor = Console.ReadLine();
                        Console.WriteLine("Enter Book Price:");
                        bookPrice = double.Parse(Console.ReadLine());
                        htBook.Add(bookId, new { Name = bookName, Author = bookAuthor, Price = bookPrice });
                        bookId++;
                        break;

                    case 2:
                        Console.WriteLine("Enter Book ID to search:");
                        int searchId = int.Parse(Console.ReadLine());
                        if (htBook.ContainsKey(searchId))
                        {
                            dynamic book = htBook[searchId];
                            Console.WriteLine($"Book Found! \n Book ID={searchId}, Name={book.Name}, Author={book.Author}, Price={book.Price}");
                        }
                        else
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Enter Book ID to update price:");
                        int updateId = int.Parse(Console.ReadLine());
                        if (htBook.ContainsKey(updateId))
                        {
                            dynamic bookToUpdate = htBook[updateId];
                            Console.WriteLine($"Current Price of '{bookToUpdate.Name}' is {bookToUpdate.Price}");
                            Console.WriteLine("Enter new price:");
                            double newPrice = double.Parse(Console.ReadLine());
                            htBook[updateId] = new { Name = bookToUpdate.Name, Author = bookToUpdate.Author, Price = newPrice };
                            Console.WriteLine("Book price updated successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Enter Book ID to delete:");
                        int deleteId = int.Parse(Console.ReadLine());
                        if (htBook.ContainsKey(deleteId))
                        {
                            htBook.Remove(deleteId);
                            Console.WriteLine("Book deleted successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Book not found.");
                        }
                        break;

                    case 5:
                        Console.WriteLine("Displaying All Books:");
                        foreach (var key in htBook.Keys)
                        {
                            dynamic book = htBook[key];
                            Console.WriteLine($"Book ID={key}, Name={book.Name}, Author={book.Author}, Price={book.Price}");
                        }
                        break;

                    case 6:
                        Console.WriteLine($"Total number of books: {htBook.Count}");
                        break;

                    case 7:
                        Console.WriteLine("Enter Author Name to display their books:");
                        string authorName = Console.ReadLine();
                        Console.WriteLine($"Books by {authorName}:");
                        foreach (var key in htBook.Keys)
                        {
                            dynamic book = htBook[key];
                            if (book.Author.Equals(authorName))
                            {
                                Console.WriteLine($"Book ID={key}, Name={book.Name}, Price={book.Price}");
                            }
                        }

                        break;

                    case 8:
                        double maxPrice = double.MinValue;
                        dynamic expensiveBook = null;
                        foreach (var key in htBook.Keys)
                        {
                            dynamic book = htBook[key];
                            if (book.Price > maxPrice)
                            {
                                maxPrice = book.Price;
                                expensiveBook = book;
                            }
                        }
                        Console.WriteLine("Most Expensive Book:");
                        if (expensiveBook != null)
                        {
                            Console.WriteLine($"Name={expensiveBook.Name}, Author={expensiveBook.Author}, Price={expensiveBook.Price}");
                        }
                        else
                        {
                            Console.WriteLine("No books available.");
                        }
                        break;

                    case 9:
                        Console.WriteLine("Enter Book ID to check availability:");
                        Console.WriteLine("Enter Book name:");
                        string bookNameToCheck = Console.ReadLine();
                        
                        foreach (var key in htBook.Keys)
                        {
                            dynamic book = htBook[key];
                            if (book.Name.Equals(bookNameToCheck))
                            {
                                Console.WriteLine($"Book '{bookNameToCheck}'  is available with Book ID={key}, Author={book.Author}, Price={book.Price}");
                                break;
                            }
                        }
                        break;


                    case 10:
                        int totalBooks = 0;
                        double totalPrice = 0;
                        foreach (var key in htBook.Keys)
                        {
                            dynamic book = htBook[key];
                            totalBooks++;
                            totalPrice += book.Price;
                        }
                        Console.WriteLine("Library Summary:");
                        Console.WriteLine($"Total Books: {totalBooks}");
                        Console.WriteLine($"Total Price of All Books: {totalPrice}");
                        break;


                }

                Console.WriteLine("Enter your choice:");
                choice = int.Parse(Console.ReadLine());
            } while (choice != 11);
        }
    }
}
