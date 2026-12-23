public class Shop
{
    private List<Product> _products;
    private List<Sale> _sales;

    public Shop()
    {
        _products = new List<Product>();
        _sales = new List<Sale>();
    }
    public void DisplayAllProducts()
    {
        Console.WriteLine("=== SHOP STOCK ===");

        foreach (Product product in _products)
        {
            Console.WriteLine($"{product.GetProductId()} - {product.GetName()} - {product.GetBuyingPrice()} - Qty: {product.GetQuantity()}");
        }

    }
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    public void SellProduct(string productID, int quantity)
    {
        foreach (Product product in _products)
        {
            if (product.GetProductId().ToLower() == productID)
            {
                if (product.GetQuantity() < quantity)
                {
                    Console.WriteLine("Not enough stock! come back next time.");
                    break;
                }
                else
                {
                    product.ReduceStock(quantity);

                    // new sale Item
                    SaleItem saleItem = new SaleItem(product, quantity);
                    Sale sale = new Sale();
                    sale.AddSaleItem(saleItem);

                    // sale
                    _sales.Add(sale);
                }
            }
        }
    }
    public List<Product> GetLowStock(int threshold)
    {
        List<Product> low = new List<Product>();

        foreach (Product p in _products)
        {
            if (p.GetQuantity() < threshold)
            {
                low.Add(p);
            }
        }
        return low;
    }
    public double GetTotalSales()
    {
        double totalSale = 0;
        foreach (Sale sale in _sales)
        {
            double getTotal = sale.GetTotal();
            totalSale += getTotal;
        }
        return totalSale;
    }
    public double GetTotalProfit()
    {
        double totalProfit = 0;
        foreach (Sale sale in _sales)
        {
            double getProfit = sale.GetProfit();
            totalProfit += getProfit;
        }
        return totalProfit;
    }
    public void ShowDailyReport()
    {
        double totalSales = 0;
        double totalProfit = 0;

        DateTime dateTime;
        dateTime = DateTime.Now;

        foreach (Sale sale in _sales)
        {
            totalSales += sale.GetTotal();
            totalProfit += sale.GetProfit();
        }

        Console.WriteLine();
        Console.WriteLine("=== DAILY REPORT ===");
        Console.WriteLine("Number of Sales: " + _sales.Count);
        Console.WriteLine("Total Sale Nle" + totalSales);
        Console.WriteLine("Total Profit: Nle" + totalProfit);

        List<Product> low = GetLowStock(5);
        Console.WriteLine("--- Low Stock ---");

        int count = 0;
        foreach (Product p in low)
        {
            Console.WriteLine($"{p.GetName()} remain: {p.GetQuantity()}");
            count ++;
            Console.WriteLine($"{count}. {p.GetName()} remain {p.GetQuantity()}");
        }

        Console.WriteLine($"DateTime: {dateTime}");
    }

    public void SaveDailyReport(string filename)
    {
        // string filename = "SchoolDatabase";
        Console.WriteLine("Saving File...");
        

        using (StreamWriter outputfile = new StreamWriter(filename))
        {
            // print the date time of the report
            DateTime dateTime;
            dateTime = DateTime.Now;

            outputfile.WriteLine(dateTime);

            // print the report
            foreach (Sale sale in _sales)
            {
                outputfile.WriteLine($"{sale.GetSaveString()}");
                // outputfile.WriteLine($"");
            }

            outputfile.WriteLine();
            List<Product> low = GetLowStock(5);
            outputfile.WriteLine("Low Stock");
            foreach (Product p in low)
            {
                outputfile.WriteLine($"{p.GetName()} | {p.GetQuantity()}");
            }
        }
        Console.WriteLine("Done!");
    }

}