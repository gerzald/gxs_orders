using FluentValidation;
using FluentValidation.Results;
using gxs_orders.Api.Application.Common;
using gxs.core.Persistence;
using gxs.core.Results;
using gxs_orders.Api.Application.Common.Validation;
using gxs_orders.Api.Application.Products.Dtos;
using gxs_orders.Api.Application.Products.Factories;
using gxs_orders.Api.Domain.Entities.Products;

namespace gxs_orders.Api.Application.Products;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductFactoryResolver _factories;
    private readonly IValidator<ProductRequest> _createValidator;

    public ProductService(
        IProductRepository productRepository,
        IUnitOfWork unitOfWork,
        IProductFactoryResolver factories,
        IValidator<ProductRequest> createValidator)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
        _factories = factories;
        _createValidator = createValidator;
    }

    public async Task<Result<IReadOnlyList<ProductResponse>>> ListAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Product> list = await _productRepository.ListAsync(cancellationToken);
        IReadOnlyList<ProductResponse> responses = list.Select(ProductResponse.From).ToList();
        return Result.Ok(responses);
    }

    public async Task<Result<ProductResponse>> GetAsync(int id, CancellationToken cancellationToken = default)
    {
        Product? product = await GetProduct(id, cancellationToken);
        if (product is null)
            return Result.NotFound($"No se encontró el producto con id '{id}'.");

        return Result.Ok(ProductResponse.From(product));
    }

    public async Task<Result<ProductResponse>> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        ValidationResult validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return Result.ValidationError(validation.Errors.ToErrors());

        Product product = _factories.Resolve(request).Create(request);
        product.CreatedBy = AuditUser.System;

        _productRepository.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(ProductResponse.From(product));
    }

    public async Task<Result<ProductResponse>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        Product? product = await GetProduct(id, cancellationToken);
        if (product is null)
            return Result.NotFound($"No se encontró el producto con id '{id}'.");

        IProductFactory factory = _factories.Resolve(request);
        if (!factory.Supports(product))
            return Result.BusinessRuleViolation("El tipo de producto no se puede cambiar.");

        if (await _productRepository.SkuExistsAsync(request.Sku, id, cancellationToken))
            return Result.ValidationError("Ya existe un producto con este SKU.", nameof(request.Sku));

        factory.Update(product, request);
        product.UpdatedAt = DateTime.UtcNow;
        product.UpdatedBy = AuditUser.System;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(ProductResponse.From(product));
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        Product? product = await GetProduct(id, cancellationToken);
        if (product is null)
            return Result.NotFound($"No se encontró el producto con id '{id}'.");

        if (await _productRepository.IsUsedInOrdersAsync(id, cancellationToken))
            return Result.BusinessRuleViolation("No se puede eliminar un producto que está en órdenes.");

        _productRepository.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok();
    }

    private Task<Product?> GetProduct(int id, CancellationToken cancellationToken)
        => _productRepository.GetByIdAsync(id, cancellationToken);
}
