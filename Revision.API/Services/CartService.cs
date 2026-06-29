using Microsoft.EntityFrameworkCore;
using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Helpers;
using Revision.API.Interfaces;
using Revision.API.Models;

namespace Revision.API.Services
{
    public class CartService : ICartService
    {
        private readonly AppDbContext _context;
        public CartService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CartDto> GetCart(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            return MappingEntities.MapCartToCartDto(cart);
        }

        public async Task<CartDto> AddItem(int userId, AddCartItemDto dto)
        {
            var product = await _context.Products.FindAsync(dto.ProductId);
            if (product == null)
                throw new Exception("Product not found");

            if (product.Stock < dto.Quantity)
                throw new Exception("Not enough stock available");

            var cart = await GetOrCreateCartAsync(userId);

            var existingItem = 
                cart.CartItems.FirstOrDefault(ci => ci.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                int newQuantity = existingItem.Quantity + dto.Quantity;

                if (product.Stock < newQuantity)
                    throw new Exception("Not enough stock available");
            }
            else
            {
                cart.CartItems.Add(new CartItems
                {
                    CartId = cart.Id,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity
                });
            }
            await _context.SaveChangesAsync();

            //Reload to get updated cart with product details
            await _context.Entry(cart).Collection(c => c.CartItems)
                .Query().Include(ci => ci.Product).LoadAsync();

            return MappingEntities.MapCartToCartDto(cart);
        }

        public async Task<CartDto> UpdateItem(int userId, int cartItemId, UpdateCartItemDto dto)
        {
            var cart = await GetOrCreateCartAsync(userId);

            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);
            
            if (item == null)
                throw new Exception("Cart item not found");
            
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null)
                throw new Exception("Product not found");
            
            if (product!.Stock < dto.Quantity)
                throw new Exception("Not enough stock available");
            
            item.Quantity = dto.Quantity;
            
            await _context.SaveChangesAsync();
            
            //Reload to get updated cart with product details
            await _context.Entry(cart).Collection(c => c.CartItems)
                .Query().Include(ci => ci.Product).LoadAsync();
            
            return MappingEntities.MapCartToCartDto(cart);
        }

        public async Task<CartDto> RemoveItem(int userId, int cartItemId)
        {
            var cart = await GetOrCreateCartAsync(userId);
         
            var item = cart.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);

            if (item == null)
                throw new Exception("Cart item not found");

            cart.CartItems.Remove(item);
            
            await _context.SaveChangesAsync();

            //Reload to get updated cart with product details
            await _context.Entry(cart).Collection(c => c.CartItems)
                .Query().Include(ci => ci.Product).LoadAsync();

            return MappingEntities.MapCartToCartDto(cart);
        }

        public async Task ClearCart(int userId)
        {
            var cart = await GetOrCreateCartAsync(userId);

            _context.CartItems.RemoveRange(cart.CartItems);
            
            await _context.SaveChangesAsync();
        }
        // Gets the user's cart, or creates one if they don't have one yet
        private async Task<Cart> GetOrCreateCartAsync(int userId)
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItems>()
                };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }
            return cart;
        }
    }
}
