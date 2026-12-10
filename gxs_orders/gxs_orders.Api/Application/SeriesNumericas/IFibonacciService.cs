using gxs.core.Results;
using gxs_orders.Api.Application.Products.Dtos;

namespace gxs_orders.Api.Application.SeriesNumericas
{
    public interface IFibonacciService
    {
        Task<Result<IReadOnlyList<int>>> RunAsync(int cycles, CancellationToken cancellationToken = default);
    }
}
