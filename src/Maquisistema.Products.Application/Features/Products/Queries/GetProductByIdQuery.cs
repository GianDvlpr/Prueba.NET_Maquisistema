using Maquisistema.Products.Application.DTOs;
using MediatR;

namespace Maquisistema.Products.Application.Features.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductResponseDto>
{
    public int ProductId { get; set; }
}