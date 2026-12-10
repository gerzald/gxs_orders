using gxs.core.Web;
using gxs_orders.Api.Application.SeriesNumericas;
using Microsoft.AspNetCore.Mvc;

namespace gxs_orders.Api.Controllers.SeriesNumericas
{
    [ApiController]
    [Route("api/fibonacci")]
    public class FibonacciController : ControllerBase
    {
        private readonly IFibonacciService _fibonacciService;

        public FibonacciController(IFibonacciService fibonacciService)
        {
            _fibonacciService = fibonacciService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<int>>> GetSerie([FromQuery] int cycles, CancellationToken cancellationToken)
        {
            return this.ToActionResult(await _fibonacciService.RunAsync(cycles, cancellationToken));
        }
    }
}
