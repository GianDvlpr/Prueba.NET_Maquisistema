namespace Maquisistema.Products.Domain.Entities;

public class Product
{
    public int ProductId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Status { get; private set; }
    public int Stock { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }

    private Product() { }

    public Product(int productId, string name, int status, int stock, string description, decimal price)
    {
        ProductId = productId;
        Name = name;
        Status = status;
        Stock = stock;
        Description = description;
        Price = price;
    }

    public void Update(string name, int status, int stock, string description, decimal price)
    {
        Name = name;
        Status = status;
        Stock = stock;
        Description = description;
        Price = price;
    }
}