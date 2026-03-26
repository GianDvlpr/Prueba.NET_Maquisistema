using Maquisistema.Products.Application.Contracts;
using Maquisistema.Products.Application.DTOs;
using MediatR;

namespace Maquisistema.Products.Application.Features.Products.Queries;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductResponseDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IDiscountService _discountService;
    private readonly IProductStatusCacheService _statusCacheService;

    public GetProductByIdQueryHandler(
        IProductRepository productRepository,
        IDiscountService discountService,
        IProductStatusCacheService statusCacheService)
    {
        _productRepository = productRepository;
        _discountService = discountService;
        _statusCacheService = statusCacheService;
    }

    public async Task<ProductResponseDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

        if (product is null)
            throw new KeyNotFoundException("Producto no encontrado.");

        var statusName = await _statusCacheService.GetStatusNameAsync(product.Status, cancellationToken);
        var discount = await _discountService.GetDiscountByProductIdAsync(product.ProductId, cancellationToken);
        var finalPrice = product.Price * (100 - discount) / 100;

        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            Name = product.Name,
            StatusName = statusName,
            Stock = product.Stock,
            Description = product.Description,
            Price = product.Price,
            Discount = $"{discount}%",
            FinalPrice = decimal.Round(finalPrice, 2)
        };
    }
}