namespace Shop.Models;

public class Product{
    public long? Id { get; set; }
    public Category?  ProductCategory { get; set; }
    public Brand?  ProductBrand { get; set; }
    public DateTime? CreateAt { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public string? Description { get; set; }
    public string? ImageURL { get; set; }
};