using Shop.Infrastructure;
using Shop.Models;

namespace Shop.Services;

public class ProductServices : IProductServices
{
    private readonly IProductRepository _products;

    public ProductServices(IProductRepository products)
    {
        _products = products;
    }

    public bool Add(ProductDto product)
    {
        int rows = _products.Add(product);
        return rows > 0;
    }

    public bool Update(ProductDto product)
    {
        int rows = _products.Update(product);
        return rows > 0;
    }

    public bool Delete(int id)
    {
        int rows = _products.Delete(id);
        return rows > 0;
    }

    public IEnumerable<Product> GetAll()
    {
        return _products.GetAll();
    }

    public Product Get(int product)
    {
        return _products.Get(product);
    }
}
