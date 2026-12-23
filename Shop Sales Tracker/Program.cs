using System;
using System.Security.Cryptography;

class Program
{
    static void Main(string[] args)
    {
        // create shop first
        Shop shop = new Shop();

        // 3 test products 
        Product product1 = new Product("50kg Bag of imported Rice", "SL-101", 850, 950, 20);
        shop.AddProduct(product1);

        PerishableProduct perishableProduct1 = new PerishableProduct("5Ltre Palm Oil - Bonthe Oil", "SL-102", 280, 340, 15, "Feb 2027");
        shop.AddProduct(perishableProduct1);

        NonPerishableProduct nonPerishableProduct1 = new NonPerishableProduct("Maggie Cube - Star Maggie(box)", "Sl-103", 95, 120, 50, "38 month before expering date");
        shop.AddProduct(nonPerishableProduct1);

        // menu loop
        while (true)
        {
            Console.WriteLine("=== Gborie and Son Enterprise");
            Console.WriteLine("Our Menu");
            Console.WriteLine("     1. Add Product");
            Console.WriteLine("     2. Sell Product");
            Console.WriteLine("     3. View Low Stock");
            Console.WriteLine("     4. Daily Report");
            Console.WriteLine("     5. Save Report");
            Console.WriteLine("     6. Exit");
            Console.Write("Choose Option: ");

            int userOption = int.Parse(Console.ReadLine());

            if (userOption == 6)
            {
                Console.WriteLine("Exiting...Done");
                break;
            }
            else if (userOption == 2)
            {
                shop.DisplayAllProducts();

                Console.WriteLine();
                Console.Write("Wattin you wan buy: (Enter productID eg- Sl-101): ");

                string productId = Console.ReadLine().ToLower();
                
                Console.Write("Quantity: (How many eg- 1 or 2): ");

                int quantity = int.Parse(Console.ReadLine());
  
                
                shop.SellProduct(productId, quantity);
                Console.WriteLine();
                
            }
            else if (userOption == 3)
            {
                List<Product> low = shop.GetLowStock(5);
                int countLowListAmount = low.Count;

                if (countLowListAmount > 0)
                {
                    int count = 0;
                    foreach (Product p in low)
                    {
                        count ++;
                        Console.WriteLine($"{count}. {p.GetName()} Quantity: {p.GetQuantity()}");                       
                    }
                }
                else
                {
                    Console.WriteLine("No low stock");
                }

            }
            else if (userOption == 4)
            {
                shop.ShowDailyReport();
            }
            else if (userOption == 5)
            {
                string fileName = $"{DateTime.Now:dd MMM, yyyy HH-mm-ss}.txt".ToLower();

                shop.SaveDailyReport(fileName);
                
            }
            
        }
    }
}