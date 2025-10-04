using Shop.Models;

namespace Shop.Services;

public interface IProductServices
{
    bool Add(ProductDto product);
    bool Update(ProductDto product);
    bool Delete(int id);
    IEnumerable<Product> GetAll();
    Product Get(int id);
}