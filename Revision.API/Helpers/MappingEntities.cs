using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Models;

namespace Revision.API.Helpers
{
    public static class MappingEntities
    {
        public static TDestination Map<TSource, TDestination>(TSource source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            var destination = Activator.CreateInstance<TDestination>();
            foreach (var sourceProp in typeof(TSource).GetProperties())
            {
                var destProp = typeof(TDestination).GetProperty(sourceProp.Name);
                if (destProp != null && destProp.CanWrite && destProp.PropertyType == sourceProp.PropertyType)
                {
                    destProp.SetValue(destination, sourceProp.GetValue(source));
                }
            }
            return destination;
        }

        public static CartDto MapCartToCartDto(Cart cart) => new CartDto
        {
            Id = cart.Id,
            Items = cart.CartItems.Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product?.Name,
                ProductImage = ci.Product?.ImageUrl,
                UnitPrice = ci.Product?.Price ?? 0,
                Quantity = ci.Quantity,
                TotalPrice = (ci.Product?.Price ?? 0) * ci.Quantity
            }).ToList() ?? new List<CartItemDto>(),
            GrandTotal = cart.CartItems?.Sum(ci => (ci.Product?.Price ?? 0) * ci.Quantity) ?? 0,
            ItemCount = cart.CartItems?.Sum(ci => ci.Quantity) ?? 0
        };

        public static ResponseCategoryDto MapCategoryToCategoryDto(Category c) => new ResponseCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Products = c.Products?
               .Where(p => !p.IsDeleted)
               .Select(p => new ResponseProductDto
               {
                   Id = p.Id,
                   Name = p.Name,
                   Description = p.Description,
                   Price = p.Price,
                   Stock = p.Stock,
                   ImageUrl = p.ImageUrl,
                   CategoryId = p.CategoryId,
               }).ToList() ?? new List<ResponseProductDto>()
        };

        public static OrderResponseDto MapOrderToOrderResponseDto(Order order) => new OrderResponseDto
        {
            Id = order.Id,
            Status = order.Status.ToString(),
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            OrderItems = order.OrderItems.Select(oi => new OrderItemResponseDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                ProductName = oi.Product?.Name,
                Quantity = oi.Quantity,
                UnitPrice = oi.Price,
                TotalPrice = oi.Price * oi.Quantity
            }).ToList()
        };
    }
}