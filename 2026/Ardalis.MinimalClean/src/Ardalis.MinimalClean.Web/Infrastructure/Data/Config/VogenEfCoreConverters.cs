using Ardalis.MinimalClean.Web.Domain.CartAggregate;
using Ardalis.MinimalClean.Web.Domain.GuestUserAggregate;
using Ardalis.MinimalClean.Web.Domain.OrderAggregate;
using Ardalis.MinimalClean.Web.Domain.ProductAggregate;
using Vogen;

namespace Ardalis.MinimalClean.Web.Infrastructure.Data.Config;

[EfCoreConverter<ProductId>]
[EfCoreConverter<CartId>]
[EfCoreConverter<CartItemId>]
[EfCoreConverter<GuestUserId>]
[EfCoreConverter<OrderId>]
[EfCoreConverter<OrderItemId>]
[EfCoreConverter<Quantity>]
[EfCoreConverter<Price>]
internal partial class VogenEfCoreConverters;
