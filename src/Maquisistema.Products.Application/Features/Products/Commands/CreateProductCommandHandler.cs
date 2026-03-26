using Maquisistema.Products.Application.Contracts;
using Maquisistema.Products.Domain.Entities;
using MediatR;

namespace Maquisistema.Products.Application.Features.Products.Commands;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
{
    private readonly IProductRepository _productRepository;

    public CreateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var existing = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("El producto ya existe.");

        var product = new Product(
            request.ProductId,
            request.Name,
            request.Status,
            request.Stock,
            request.Description,
            request.Price);

        await _productRepository.AddAsync(product, cancellationToken);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return product.ProductId;
    }
}