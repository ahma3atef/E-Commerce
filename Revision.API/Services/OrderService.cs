using Microsoft.EntityFrameworkCore;
using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Exceptions;
using Revision.API.Helpers;
using Revision.API.Interfaces;
using Revision.API.Models;

namespace Revision.API.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        public OrderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<OrderResponseDto> GetById(int userId, int orderId)
        {
            var order = await _context.Orders
               .Include(o => o.OrderItems)
                   .ThenInclude(oi => oi.Product)
               .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            // not found OR belongs to someone else — same error either way
            if (order == null)
                throw new NotFoundException("Order not found");

            return MappingEntities.MapOrderToOrderResponseDto(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetMyOrders(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return orders.Select(MappingEntities.MapOrderToOrderResponseDto);
        }

        public async Task<OrderResponseDto> PlaceOrder(int userId)
        {           
            // Load the user's cart with items + products
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
                throw new BadRequestException("Your cart is empty");

            // Validate stock for every item BEFORE creating anything
            foreach (var item in cart.CartItems)
            {
                if (item.Product.Stock < item.Quantity)
                    throw new BadRequestException(
                        $"Not enough stock for '{item.Product.Name}'. Only {item.Product.Stock} left");
            }

            // Build the order — snapshot prices, reduce stock
            var order = new Order
            {
                UserId = userId,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                OrderItems = new List<OrderItems>()
            };

            decimal total = 0;

            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItems
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Product.Price   // snapshot — survives future price changes
                };

                order.OrderItems.Add(orderItem);
                total += item.Product.Price * item.Quantity;

                item.Product.Stock -= item.Quantity;  // reduce stock
            }

            order.Total = total;

            _context.Orders.Add(order);

            // Clear the cart — it served its purpose
            _context.CartItems.RemoveRange(cart.CartItems);

            await _context.SaveChangesAsync();

            // Reload with product names for the response
            await _context.Entry(order).Collection(o => o.OrderItems)
                .Query().Include(oi => oi.Product).LoadAsync();

            return MappingEntities.MapOrderToOrderResponseDto(order);
        }

        public async Task<OrderResponseDto> UpdateStatus(int orderId, UpdateOrderStatusDto dto)
        {
            var validStatuses = AllowedTransitions.Keys.ToArray();

            if (!validStatuses.Contains(dto.Status))
                throw new BadRequestException(
                    $"Invalid status. Must be one of: {string.Join(", ", validStatuses)}");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new NotFoundException("Order not found");

            // Reject nonsense jumps — e.g. Pending → Delivered, or anything → Pending
            if (!AllowedTransitions[order.Status].Contains(dto.Status))
                throw new BadRequestException(
                    $"Cannot change status from '{order.Status}' to '{dto.Status}'");

            // ─── Real side effects per transition ──────────────
            if (dto.Status == "Cancelled")
            {
                // Give the stock back — these items are no longer reserved
                foreach (var item in order.OrderItems)
                {
                    item.Product.Stock += item.Quantity;
                }
            }
            else if (dto.Status == "Shipped")
            {
                order.ShippedAt = DateTime.UtcNow;
            }
            else if (dto.Status == "Delivered")
            {
                order.DeliveredAt = DateTime.UtcNow;
            }

            order.Status = dto.Status;
            await _context.SaveChangesAsync();


            return MappingEntities.MapOrderToOrderResponseDto(order);
        }

        // Defines which status can move to which — prevents nonsense jumps
        private static readonly Dictionary<string, string[]> AllowedTransitions = new()
        {
            ["Pending"] = new[] { "Processing", "Cancelled" },
            ["Processing"] = new[] { "Shipped", "Cancelled" },
            ["Shipped"] = new[] { "Delivered" },
            ["Delivered"] = Array.Empty<string>(),   // final state — nothing can follow
            ["Cancelled"] = Array.Empty<string>()    // final state — nothing can follow
        };
    }
}
