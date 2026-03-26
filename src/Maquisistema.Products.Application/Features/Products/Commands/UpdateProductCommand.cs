using MediatR;

namespace Maquisistema.Products.Application.Features.Products.Commands;

public class UpdateProductCommand : IRequest<Unit>
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Stock { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}