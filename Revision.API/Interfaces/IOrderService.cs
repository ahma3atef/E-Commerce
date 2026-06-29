using Revision.API.DTOs;

namespace Revision.API.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> PlaceOrder(int userId);
        Task<IEnumerable<OrderResponseDto>> GetMyOrders(int userId);
        Task<OrderResponseDto> GetById(int userId, int orderId);
        Task<OrderResponseDto> UpdateStatus(int orderId, UpdateOrderStatusDto dto);
    }
}