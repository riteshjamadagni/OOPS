using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Xml.Linq;
using ssSoftTechPractice.OOPS.Interface;
using System.Diagnostics;

namespace ssSoftTechPractice.OOPS.Collections.NonGeneric
{


    class ShoppingCartManagementSystem
    {

        public static int pID = 101, pQuantity;
        public static string pName, pCategory;
        public static double pPrice;

        static void Main(string[] args)
        {
            ArrayList productList = new ArrayList();


            Console.WriteLine("===== SHOPPING CART SYSTEM =====\r\n1. Add Product\r\n2. Display Products\r\n3. Search Product\r\n4. Update Quantity\r\n5. Remove Product\r\n6. Calculate Bill\r\n7. Products Above Price\r\n8. Sort Products\r\n9. Category Wise Display\r\n10. Shopping Summary\r\n11.Exit");
            int choice = 0;
            do
            {

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter Product Details (Product Name, Category, Price, Quantity):");

                        pName = Console.ReadLine();
                        pCategory = Console.ReadLine();
                        pPrice = double.Parse(Console.ReadLine());
                        pQuantity = int.Parse(Console.ReadLine());
                        productList.AddRange(new object[]
                        {
                             pID,pName,pCategory,pPrice,pQuantity
                        });
                        pID++;
                        Console.WriteLine("----------------------------------------------");
                        break;

                    case 2:
                        Console.WriteLine("================================================================");
                        Console.WriteLine("\n\t\t\tProduct Details \n(Product ID, Product Name, Category, Price, Quantity):");
                        int count = 0;
                        foreach (var item in productList)
                        {
                            Console.Write(item + " ");
                            count++;
                            if (count % 5 == 0)
                            {
                                Console.WriteLine();
                            }

                        }
                        Console.WriteLine("================================================================");
                        break;

                    case 3:

                        Console.WriteLine("Search Product");
                        Console.WriteLine("1. Search By ID");
                        Console.WriteLine("2. Search By Name");

                        int searchChoice = int.Parse(Console.ReadLine());

                        bool found = false;

                        if (searchChoice == 1)
                        {
                            Console.WriteLine("Enter Product ID:");
                            int searchId = int.Parse(Console.ReadLine());

                            for (int i = 0; i < productList.Count; i += 5)
                            {
                                if ((int)productList[i] == searchId)
                                {
                                    Console.WriteLine($"Product ID: {productList[i]}");
                                    Console.WriteLine($"Product Name: {productList[i + 1]}");
                                    Console.WriteLine($"Category: {productList[i + 2]}");
                                    Console.WriteLine($"Price: {productList[i + 3]}");
                                    Console.WriteLine($"Quantity: {productList[i + 4]}");

                                    found = true;
                                    break;
                                }
                            }
                        }
                        else if (searchChoice == 2)
                        {
                            Console.WriteLine("Enter Product Name:");
                            string searchName = Console.ReadLine();

                            for (int i = 0; i < productList.Count; i += 5)
                            {
                                if (productList[i + 1].ToString() ==
                                    searchName)
                                {
                                    Console.WriteLine($"Product ID: {productList[i]}");
                                    Console.WriteLine($"Product Name: {productList[i + 1]}");
                                    Console.WriteLine($"Category: {productList[i + 2]}");
                                    Console.WriteLine($"Price: {productList[i + 3]}");
                                    Console.WriteLine($"Quantity: {productList[i + 4]}");

                                    found = true;
                                    break;
                                }
                            }
                        }

                        if (!found)
                        {
                            Console.WriteLine("Product Not Found");
                        }

                        break;

                    case 4:
                        Console.WriteLine("Enter Product ID:");
                        int updateId = int.Parse(Console.ReadLine());

                        bool flagUpdate = false;

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            if ((int)productList[i] == updateId)
                            {
                                Console.WriteLine("Product Found");

                                Console.WriteLine("Old Quantity: " + productList[i + 4]);

                                Console.WriteLine("Enter New Quantity:");
                                int newQty = int.Parse(Console.ReadLine());

                                productList[i + 4] = newQty;

                                Console.WriteLine("Quantity Updated Successfully");
                                Console.WriteLine("New Quantity: " + productList[i + 4]);

                                flagUpdate = true;
                                break;
                            }
                        }

                        if (!flagUpdate)
                        {
                            Console.WriteLine("Product Not Found");
                        }

                        break;

                    case 5:
                        Console.WriteLine("Enter Product ID to Remove:");
                        int removeId = int.Parse(Console.ReadLine());

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            if ((int)productList[i] == removeId)
                            {
                                productList.RemoveRange(i, 5);
                                Console.WriteLine("Product Removed Successfully");
                            }
                            else
                            {
                                Console.WriteLine("Product Not Found");
                            }
                            break;
                        }


                        break;

                    case 6:
                        int totalItems = 0;
                        double grandTotal = 0;

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            double price = Convert.ToDouble(productList[i + 3]);
                            int qty = Convert.ToInt32(productList[i + 4]);

                            totalItems += qty;
                            grandTotal += price * qty;
                        }

                        Console.WriteLine("Total Number of Items: " + totalItems);
                        Console.WriteLine("Total Cart Value: " + grandTotal);

                        break;

                    case 7:
                        Console.WriteLine("Enter Price:");
                        double limit = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Products Above RS.:" + limit);

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            double price = Convert.ToDouble(productList[i + 3]);

                            if (price > limit)
                            {
                                Console.WriteLine(productList[i] + "\t" + productList[i + 1] + "\t" + productList[i + 2] + "\t" + productList[i + 3] + "\t" + productList[i + 4]);
                            }
                        }

                        break;

                    case 8:
                        for (int i = 0; i < productList.Count - 5; i += 5)
                        {
                            for (int j = i + 5; j < productList.Count; j += 5)
                            {
                                double p1 = Convert.ToDouble(productList[i + 3]);
                                double p2 = Convert.ToDouble(productList[j + 3]);

                                if (p1 > p2)
                                {
                                    for (int k = 0; k < 5; k++)
                                    {
                                        object temp = productList[i + k];
                                        productList[i + k] = productList[j + k];
                                        productList[j + k] = temp;
                                    }
                                }
                            }
                        }

                        Console.WriteLine("Products Sorted Low To High");

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            Console.WriteLine(productList[i] + "\t" +
                                              productList[i + 1] + "\t" +
                                              productList[i + 2] + "\t" +
                                              productList[i + 3] + "\t" +
                                              productList[i + 4]);
                        }

                        break;
                    case 9:
                        Console.Write("Enter Category: ");
                        string category = Console.ReadLine();

                        bool catfound = false;

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            string productCategory = productList[i + 2].ToString();

                            if (productCategory == category)
                            {
                                Console.WriteLine(productList[i] + "\t" +
                                                  productList[i + 1] + "\t" +
                                                  productList[i + 2] + "\t" +
                                                  productList[i + 3] + "\t" +
                                                  productList[i + 4]);

                                catfound = true;
                            }
                        }
                        if(!catfound)
                        {
                            Console.WriteLine("No products found in this category.");
                        }


                        break;

                    case 10:
                        int totalProducts = productList.Count / 5;
                        int totalQuantity = 0;

                        double totalBill = 0;

                        string expensiveProduct = "";
                        string cheapProduct = "";

                        double maxPrice = 0;
                        double minPrice = double.MaxValue;

                        for (int i = 0; i < productList.Count; i += 5)
                        {
                            string name = productList[i + 1].ToString();
                            double price = Convert.ToDouble(productList[i + 3]);
                            int qty = Convert.ToInt32(productList[i + 4]);

                            totalQuantity += qty;
                            totalBill += price * qty;

                            if (price > maxPrice)
                            {
                                maxPrice = price;
                                expensiveProduct = name;
                            }

                            if (price < minPrice)
                            {
                                minPrice = price;
                                cheapProduct = name;
                            }
                        }

                        Console.WriteLine("===== SHOPPING SUMMARY =====");
                        Console.WriteLine("Total Products : " + totalProducts);
                        Console.WriteLine("Total Quantity : " + totalQuantity);
                        Console.WriteLine("Most Expensive Product : " + expensiveProduct);
                        Console.WriteLine("Cheapest Product : " + cheapProduct);
                        Console.WriteLine("Total Bill : " + totalBill);

                        break;

                   
                }

                Console.WriteLine("Enter your choice:");
                choice = int.Parse(Console.ReadLine());
                Console.WriteLine("----------------------------------------------");

            } while (choice != 11);



        }

    }
}
