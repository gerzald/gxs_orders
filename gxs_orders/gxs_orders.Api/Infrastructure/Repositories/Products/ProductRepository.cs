using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Domain.Entities.Products;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.Products;

public class ProductRepository : IProductRepository
{
    private readonly OrdersDbContext _db;

    public ProductRepository(OrdersDbContext db)
    {
        _db = db;
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => _db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default)
        => await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Product>> ListByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
        => await _db.Products.AsNoTracking().Where(p => ids.Contains(p.Id)).ToListAsync(cancellationToken);

    public Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        string normalized = sku.Trim().ToUpperInvariant();
        return _db.Products.AnyAsync(
            p => p.Sku == normalized && (excludeId == null || p.Id != excludeId), cancellationToken);
    }

    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken cancellationToken = default)
        => _db.OrderDetails.AnyAsync(d => d.ProductId == id, cancellationToken);

    public void Add(Product product) => _db.Products.Add(product);

    public void Remove(Product product) => _db.Products.Remove(product);
}
