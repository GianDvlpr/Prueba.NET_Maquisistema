using Maquisistema.Products.Application.Contracts;
using MediatR;

namespace Maquisistema.Products.Application.Features.Products.Commands;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Unit>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Unit> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

        if (product is null)
            throw new KeyNotFoundException("Producto no encontrado.");

        product.Update(
            request.Name,
            request.Status,
            request.Stock,
            request.Description,
            request.Price);

        await _productRepository.UpdateAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}