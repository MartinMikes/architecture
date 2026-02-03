using Ardalis.MinimalClean.Web.Domain.ProductAggregate;

namespace Ardalis.MinimalClean.Web.ProductFeatures;
public record ProductDto(ProductId Id, string Name, decimal UnitPrice);
