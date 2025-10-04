namespace Shop.Models;

public class ProductDto
{
    public long? ProductCategoryId { get; set; }
    public long? ProductBrandId { get; set; }
    public DateTime? CreateAt { get; set; }
    public DateTime? UpdateDate { get; set; }
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public string? Description { get; set; }
    public string? ImageURL { get; set; }
}