public class PerishableProduct : Product
{
    private string _experingDate;

    public PerishableProduct(string name, string productId, double buyingPrice, double sellingprice, int quantity, string experingDate)
    : base(name, productId, buyingPrice, sellingprice, quantity)
    {
        _experingDate = experingDate;
    }

    // getters
    public string GetExperingDate()
    {
        return _experingDate;
    }
}