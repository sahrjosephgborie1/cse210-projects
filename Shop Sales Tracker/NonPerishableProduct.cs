public class NonPerishableProduct : Product
{
    private string _shelfLifeInMonths;

    public NonPerishableProduct(string name, string productId, double buyingPrice, double sellingprice, int quantity, string shelfLifeInMonths)
    : base(name, productId, buyingPrice, sellingprice, quantity)
    {
        _shelfLifeInMonths = shelfLifeInMonths;
    }

    // getters
    public string GetShelfLifeInMonths()
    {
        return _shelfLifeInMonths;
    }

}