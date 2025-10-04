using Dapper;
using Npgsql;
using Shop.Models;

namespace Shop.Infrastructure;

public class ProductRepository : IProductRepository
{
    private NpgsqlConnection _connection;

    public ProductRepository(NpgsqlConnection connection)
    {
        _connection = connection;
    }

    public List<Product> GetAll()
    {
        var selectQuery = @"
        SELECT p.id as Id,p.create_date as CreateAt, p.update_date as UpdateDate, p.name, p.price, p.description, p.image_url as ImageURL,
        c.id as Id, c.name,
        b.id as Id, b.name
        FROM product p
        LEFT JOIN categories c ON p.product_category = c.id
        LEFT JOIN brands b ON p.product_brand = b.id";

        var product = _connection.Query<Product, Category, Brand, Product>(
            selectQuery,
            (product, category, brand) =>
            {
                product.ProductCategory = category;
                product.ProductBrand = brand;
                return product;
            },
            splitOn: "Id"
        ).ToList();

        return product;
    }


    public int Add(ProductDto dto)
    {
        var insertQuery = @"INSERT INTO product (product_category, product_brand, name, price, description, image_url)
        VALUES (@ProductCategoryId, @ProductBrandId,  @Name, @Price, @Description, @ImageURL)
        RETURNING id;";
        return _connection.Execute(insertQuery, dto);
    }

    public Product Get(int productId)
    {
        if (productId == null)
        {
            
        }
        var selectQuery = @"
        SELECT p.id as Id ,p.create_date as CreateAt, p.update_date as UpdateDate, p.name, p.price, p.description, image_url as ImageURL,
        c.id as Id, c.name as Name,
        b.id as Id, b.name as Name
        FROM product p
        LEFT JOIN categories c ON p.product_category = c.id
        LEFT JOIN brands b ON p.product_brand = b.id
        WHERE p.id = @Id";

        var product = _connection.Query<Product, Category, Brand, Product>(
            selectQuery,
            (product, category, brand) =>
            {
                product.ProductCategory = category;
                product.ProductBrand = brand;
                return product;
            },
            new { Id = productId },
            splitOn: "Id"
        ).FirstOrDefault();

        return product;
    }


    public int Update(ProductDto product)
    {
        var query = @"
        UPDATE product
        SET id= @Id,
        name = @Name,
        price = @Price,
        description = @Description,
        product_category = @ProductCategoryId,
        product_brand = @ProductBrandId,
        update_date = current_date
        WHERE id = @Id;
    ";
        return _connection.Execute(query, product);
    }

public int Delete(int id)
    {
        var deleteQuery = $@"DELETE FROM product WHERE id = @Id";
        return _connection.Execute(deleteQuery, new { Id = id });
    }
}