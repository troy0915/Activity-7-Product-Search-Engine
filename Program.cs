using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_7_Product_Search_Engine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> products = new List<string>();
            Console.WriteLine("Enter 8 product names:");

            for (int i = 0; i < 8; i++)
            {
                Console.Write($"Product {i + 1}: ");
                string productName = Console.ReadLine();
                products.Add(productName);
            }
            Console.Write("Enter a keyword to search for products: ");
            string keyword = Console.ReadLine().ToLower();

            List<string> matchingProducts = new List<string>();

            foreach (var product in products)
            {
                if (product.ToLower().Contains(keyword))
                {
                    matchingProducts.Add(product);
                }
            }
            if (matchingProducts.Count > 0)
            {
                Console.WriteLine("\nMatching products:");
                foreach (var match in matchingProducts)
                {
                    Console.WriteLine(match);
                }
            }
            else
            {
                Console.WriteLine("\nNo products found.");
            }
        }
    }
}






