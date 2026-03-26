namespace Maquisistema.Products.Application.Contracts;

public interface IDiscountService
{
    Task<decimal> GetDiscountByProductIdAsync(int productId, CancellationToken cancellationToken);
}