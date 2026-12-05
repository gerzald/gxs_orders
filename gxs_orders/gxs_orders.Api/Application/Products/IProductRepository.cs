using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> ListByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> IsUsedInOrdersAsync(int id, CancellationToken cancellationToken = default);
    void Add(Product product);
    void Remove(Product product);
}
