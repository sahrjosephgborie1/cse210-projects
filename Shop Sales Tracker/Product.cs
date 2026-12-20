public class Product
{
    private string _name;
    private string _productId;
    private double _buyingPrice;
    private double _sellingPrice;
    private int _quantity;

    public Product(string name, string productId, double buyingPrice, double sellingprice, int quantity)
    {
        _name = name;
        _productId = productId;
        _buyingPrice = buyingPrice;
        _sellingPrice = sellingprice;
        _quantity = quantity;
    }

    public void ReduceStock(int amout)
    {
        _quantity = _quantity - amout;
    }
    


    // Getters
    public  string GetName()
    {
        return _name;
    }
    public string GetProductId()
    {
        return _productId;
    }
    public double GetBuyingPrice()
    {
        return _buyingPrice;
    }
    public double GetSellingPrice()
    {
        return _sellingPrice;
    }
    public int GetQuantity()
    {
        return _quantity;
    }
}