namespace Maquisistema.Products.Application.DTOs;

public class ProductResponseDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string StatusName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Discount { get; set; } = string.Empty;
    public decimal FinalPrice { get; set; }
}