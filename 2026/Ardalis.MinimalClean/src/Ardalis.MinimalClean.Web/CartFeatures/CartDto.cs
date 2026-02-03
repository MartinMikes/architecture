using Ardalis.MinimalClean.Web.Domain.CartAggregate;

namespace Ardalis.MinimalClean.Web.CartFeatures;

public record CartDto(CartId Id, IReadOnlyList<CartItemDto> Items, decimal Total);

public record CartItemDto(int ProductId, int Quantity, decimal UnitPrice, decimal TotalPrice);
