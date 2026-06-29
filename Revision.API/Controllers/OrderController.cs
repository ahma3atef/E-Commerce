using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Revision.API.DTOs;
using Revision.API.Exceptions;
using Revision.API.Helpers;
using Revision.API.Interfaces;
using System.Security.Claims;

namespace Revision.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private int GetCurrrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> PlaceOrder()
        {
            var orderResponse = await _orderService.PlaceOrder(GetCurrrentUserId());
            return Ok(orderResponse);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            var orderResponse = await _orderService.GetById(GetCurrrentUserId(), Id);
            return Ok(orderResponse);
        }

        [HttpGet]
        public async Task<IActionResult> GetMyOrders()
        {
            var orders = await _orderService.GetMyOrders(GetCurrrentUserId());
            return Ok(orders);
        }

        [Authorize(Roles = Roles.Admin)]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            await _orderService.UpdateStatus(id, dto);
            return Ok();
        }
    }
}
