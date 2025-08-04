using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act.List7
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
                    products.Add(Console.ReadLine());
                }

                Console.Write("\nEnter a keyword to search: ");
                string keyword = Console.ReadLine().ToLower();

                List<string> matches = new List<string>();

                foreach (string product in products)
                {
                    if (product.ToLower().Contains(keyword))
                    {
                        matches.Add(product);
                    }
                }

                Console.WriteLine("\n Search Result");

                if (matches.Count > 0)
                {
                    foreach (string match in matches)
                    {
                        Console.WriteLine(match);
                    }
                }
                else
                {
                    Console.WriteLine("No products found.");
                }
            
        }

    }
}

