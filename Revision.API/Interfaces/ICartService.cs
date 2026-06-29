using Revision.API.DTOs;

namespace Revision.API.Interfaces
{
    public interface ICartService
    {
        public Task<CartDto> GetCart(int userId);
        public Task<CartDto> AddItem(int userId, AddCartItemDto item);
        public Task<CartDto> UpdateItem(int userId, int cartItemId, UpdateCartItemDto item);
        public Task<CartDto> RemoveItem(int userId, int cartItemId);
        public Task ClearCart(int userId);

    }
}
