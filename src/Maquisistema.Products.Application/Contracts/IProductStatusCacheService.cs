namespace Maquisistema.Products.Application.Contracts;

public interface IProductStatusCacheService
{
    Task<string> GetStatusNameAsync(int status, CancellationToken cancellationToken);
}