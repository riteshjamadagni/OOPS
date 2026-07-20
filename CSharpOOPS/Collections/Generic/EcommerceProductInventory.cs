using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ssSoftTechPractice.OOPS.Inheritance;

namespace ssSoftTechPractice.OOPS.Collections.Generic
{
    class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

    }
    class EcommerceProductInventory : Product
    {

        static void Main(string[] args)
        {

            List<Product> product = new List<Product>
            {
                 new Product { ProductId = 101, ProductName = "Laptop", Category = "Electronics", Price = 50000, Stock = 10 },
                 new Product { ProductId = 102, ProductName = "Mobile", Category = "Electronics", Price = 25000, Stock = 15 },
                 new Product { ProductId = 103, ProductName = "Headphones", Category = "Electronics", Price = 3000, Stock = 20 },
                 new Product { ProductId = 104, ProductName = "Rice", Category = "Grocery", Price = 60, Stock = 50 },
                 new Product { ProductId = 105, ProductName = "Wheat Flour", Category = "Grocery", Price = 45, Stock = 40 },
                 new Product { ProductId = 106, ProductName = "Shampoo", Category = "Personal Care", Price = 250, Stock = 30 },
                 new Product { ProductId = 107, ProductName = "Soap", Category = "Personal Care", Price = 40, Stock = 100 },
                 new Product { ProductId = 108, ProductName = "Toothpaste", Category = "Personal Care", Price = 120, Stock = 25 },
                 new Product { ProductId = 109, ProductName = "Notebook", Category = "Stationery", Price = 80, Stock = 60 },
                 new Product { ProductId = 110, ProductName = "Pen", Category = "Stationery", Price = 20, Stock = 150 },
                 new Product { ProductId = 111, ProductName = "BMW", Category = "Car", Price = 10000000, Stock = 0 }
            };

            Dictionary<string, List<Product>> dic = new Dictionary<string, List<Product>>();

            Console.WriteLine("1.Add Product \n2.Display Categorywise Products \n3.Most Expensive Product \n4.Out of Stock Products " +
               "\n5.Total Inventory Value \n6.Search Product using Product Id \n7.Sort Product by Price " + "\n8.Average Price per category" +
               " \n9.Category Having Maximum Product \n10.Exit");
            int choice = 0;
            do
            {
                switch (choice)
                {
                    case 1:
                        Product p = new Product();
                        Console.WriteLine("Enter Product ID:");
                        p.ProductId = int.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Product Name:");
                        p.ProductName = Console.ReadLine();
                        Console.WriteLine("Enter Category:");
                        p.Category = Console.ReadLine();
                        Console.WriteLine("Enter Price::");
                        p.Price = double.Parse(Console.ReadLine());
                        Console.WriteLine("Enter Stock/Quantity:");
                        p.Stock = int.Parse(Console.ReadLine());
                        product.Add(p);

                        break;
                    case 2:
                        foreach (Product i in product)
                        {
                            if (!dic.ContainsKey(i.Category))
                            {
                                dic[i.Category] = new List<Product>();
                            }

                            dic[i.Category].Add(i);
                        }

                        Console.WriteLine("Category wise Products:");
                        foreach (var category in dic)
                        {
                            Console.WriteLine($"Category: {category.Key}");
                            foreach (var p1 in category.Value)
                            {
                                Console.WriteLine($"{p1.ProductId}, {p1.ProductName}, {p1.Category}, {p1.Price}, {p1.Stock}");
                            }
                            Console.WriteLine();
                        }
                        break;
                    case 3:
                        Product expensive = product[0];
                        foreach (var i in product)
                        {
                            if (i.Price > expensive.Price)
                            {
                                expensive = i;
                            }
                        }

                        Console.WriteLine($"{expensive.ProductId}, {expensive.ProductName}, {expensive.Category}, {expensive.Price}, {expensive.Stock}");


                        break;
                    case 4:
                        Console.WriteLine("Out of Stock Products:");

                        foreach (Product p1 in product)
                        {
                            if (p1.Stock == 0)
                            {
                                Console.WriteLine($"{p1.ProductId}, {p1.ProductName}, {p1.Category}, {p1.Price}, {p1.Stock}");
                            }
                        }

                        break;
                    case 5:
                        double total = 0;

                        foreach (Product p1 in product)
                        {
                            total += p1.Price * p1.Stock;
                        }

                        Console.WriteLine("Total Inventory Value = " + total);
                        break;
                    case 6:
                        Console.WriteLine("Enter Product ID:");
                        int id = int.Parse(Console.ReadLine());

                        bool found = false;

                        foreach (Product p1 in product)
                        {
                            if (p1.ProductId == id)
                            {
                                Console.WriteLine($"{p1.ProductId}, {p1.ProductName}, {p1.Category}, {p1.Price}, {p1.Stock}");
                                found = true;
                                break;
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Product not found.");
                        }

                        break;
                    case 7:
                        product.Sort((p1, p2) => p1.Price.CompareTo(p2.Price));

                        Console.WriteLine("Products Sorted by Price:");

                        foreach (Product p1 in product)
                        {
                            Console.WriteLine($"{p1.ProductId}, {p1.ProductName}, {p1.Category}, {p1.Price}, {p1.Stock}");
                        }

                        break;
                    case 8:
                        foreach (var category in dic)
                        {
                            double sum = 0;

                            foreach (Product p1 in category.Value)
                            {
                                sum += p1.Price;
                            }

                            double avg = sum / category.Value.Count;

                            Console.WriteLine($"{category.Key} Average Price = {avg}");
                        }
                        break;
                    case 9:
                        string maxCategory = "";
                        int maxCount = 0;

                        foreach (var category in dic)
                        {
                            if (category.Value.Count > maxCount)
                            {
                                maxCount = category.Value.Count;
                                maxCategory = category.Key;
                            }
                        }

                        Console.WriteLine("Category having maximum products: " + maxCategory);
                        Console.WriteLine("No. of products = " + maxCount);
                        break;
                    case 10:

                        break;
                }
                Console.WriteLine("Enter your choice:");
                choice = int.Parse(Console.ReadLine());
            } while (choice != 10);

        }
    }
}
