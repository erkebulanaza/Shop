using Shop.Models;

namespace Shop.Infrastructure;

public interface IProductRepository
{
    List<Product> GetAll();
    int Add(ProductDto product);
    Product Get(int product);
    int Update(ProductDto product);
    int Delete(int product);
}