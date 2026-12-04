using gxs_orders.Api.Application.Common.Results;
using gxs_orders.Api.Application.Products.Dtos;

namespace gxs_orders.Api.Application.Products;

public interface IProductService
{
    Task<Result<IReadOnlyList<ProductResponse>>> ListAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
    Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
