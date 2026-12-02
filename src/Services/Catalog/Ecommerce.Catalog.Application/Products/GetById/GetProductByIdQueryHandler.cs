using Ecommerce.Catalog.Application.Abstractions.Caching;
using Ecommerce.Catalog.Application.Abstractions.Caching;
using Ecommerce.Catalog.Application.Abstractions.Persistence;
using Ecommerce.Catalog.Application.Common.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;


namespace Ecommerce.Catalog.Application.Products.GetById
{
    public sealed class GetProductByIdQueryHandler(
        ICatalogRepository repository,
        ICacheService cacheService,
        ILogger<GetProductByIdQueryHandler> logger
        ) : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
    {
          public async Task<Result<ProductResponse>> Handle(
    GetProductByIdQuery request,
    CancellationToken cancellationToken)
{
    var cacheKey = $"catalog:product:{request.Id}";

    // Redis is an optimization, not our source of truth.
    try
    {
        var cachedProduct =
            await cacheService.GetAsync<ProductResponse>(
                cacheKey,
                cancellationToken);

        if (cachedProduct is not null)
        {
            logger.LogInformation(
                "Cache HIT for product {ProductId}",
                request.Id);

            return Result<ProductResponse>.Success(
                cachedProduct);
        }

        logger.LogInformation(
            "Cache MISS for product {ProductId}",
            request.Id);
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        logger.LogWarning(
            ex,
            "Redis read failed for product {ProductId}. Falling back to SQL Server.",
            request.Id);
    }

    // SQL Server is the source of truth.
    var product = await repository.GetProductByIdAsync(
        request.Id,
        cancellationToken);

    if (product is null)
    {
        return Result<ProductResponse>.Failure(
            new Error(
                "Product.NotFound",
                "The product was not found."));
    }

    var response = new ProductResponse(
        product.Id,
        product.Name,
        product.Price,
        product.Stock,
        product.CategoryId);

    // A cache write failure must not discard a valid database result.
    try
    {
        await cacheService.SetAsync(
            cacheKey,
            response,
            TimeSpan.FromMinutes(5),
            cancellationToken);
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        logger.LogWarning(
            ex,
            "Redis write failed for product {ProductId}. Returning database result.",
            request.Id);
    }

    return Result<ProductResponse>.Success(response);
}
    }
}
