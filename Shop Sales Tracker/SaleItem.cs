public class SaleItem
{
    private Product _product;
    private int _quantitySold;

    public SaleItem(Product product, int quantitySold)
    {
        _product = product;
        _quantitySold = quantitySold;
    }
    public double GetTotal()
    {
        return _product.GetSellingPrice() * _quantitySold;
    }
    public double GetProfit()
    {
        return (_product.GetSellingPrice() - _product.GetBuyingPrice()) * _quantitySold;
    }
    // getters
    public Product GetProductSale()
    {
        return _product;
    } 
    public int GetQuantitySold()
    {
        return _quantitySold;
    }
    public string GetSaveString()
    {
        return $"{_product.GetName()}|{_product.GetProductId()}|{_product.GetBuyingPrice()}|{_product.GetSellingPrice()}|{_product.GetQuantity()}|{_quantitySold}";
    }
}