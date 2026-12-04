using gxs_orders.Api.Application.Products;
using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Controllers.Common;
using Microsoft.AspNetCore.Mvc;

namespace gxs_orders.Api.Controllers.Products;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _products;

    public ProductsController(IProductService products)
    {
        _products = products;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> List(CancellationToken cancellationToken)
        => this.ToActionResult(await _products.ListAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Get(int id, CancellationToken cancellationToken)
        => this.ToActionResult(await _products.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request, CancellationToken cancellationToken)
        => this.ToCreatedAtActionResult(
            await _products.CreateAsync(request, cancellationToken),
            nameof(Get),
            product => new { id = product.Id });

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductResponse>> Update(int id, ProductRequest request, CancellationToken cancellationToken)
        => this.ToActionResult(await _products.UpdateAsync(id, request, cancellationToken));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        => this.ToActionResult(await _products.DeleteAsync(id, cancellationToken));
}
