using gxs.core.Results;
using gxs_orders.Api.Domain.Entities.SeriesNumericas;

namespace gxs_orders.Api.Application.SeriesNumericas
{
    public class FibonacciService : IFibonacciService
    {
        private readonly Fibonacci fibonacciSerie = new Fibonacci();

        public Task<Result<IReadOnlyList<int>>> RunAsync(int cycles, CancellationToken cancellationToken = default)
        {
            List<int> serie = fibonacciSerie.Run(cycles);
            return Task.FromResult(Result.Ok<IReadOnlyList<int>>(serie));
        }
    }
}
