public class Sale
{
    private List<SaleItem> _saleItems;

    private DateTime _dateTime; 

    public Sale()
    {
        _saleItems = new List<SaleItem>();
        
        // _dateTime = new DateTime(); 
        _dateTime = DateTime.Now;
    }
    public string GetSaveString()
    {
        string result = "";

        foreach (SaleItem saleItem in _saleItems)
        {
            result += $"{saleItem.GetSaveString()}";
        }
        return result;
    }
    public List<SaleItem> LisOfSaveSaleItems()
    {
        return _saleItems;
    }
    public void AddSaleItem(SaleItem saleItem)
    {
        _saleItems.Add(saleItem);
    }
    public double GetTotal()
    {
        double totalSales = 0;
        foreach (SaleItem saleItem in _saleItems)
        {
            
            double getTotal = saleItem.GetTotal();
            totalSales += getTotal;
        }
        return totalSales;
    }

    public double GetProfit()
    {
        double totalProfit = 0;
        foreach (SaleItem item in _saleItems)
        {
            double getProfit = item.GetProfit();
            totalProfit += getProfit;
        }
        return totalProfit;
    }

}