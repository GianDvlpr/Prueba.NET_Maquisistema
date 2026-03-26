using Maquisistema.Products.Application.Contracts;
using Maquisistema.Products.Domain.Entities;
using Maquisistema.Products.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Maquisistema.Products.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken)
    {
        return await _context.Products.FirstOrDefaultAsync(x => x.ProductId == productId, cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        await _context.Products.AddAsync(product, cancellationToken);
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}