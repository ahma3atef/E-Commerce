using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision.API.DTOs;
using Revision.API.Interfaces;
using System.Security.Claims;

namespace Revision.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        private int GetCurrentUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            
            var cart = await _cartService.GetCart(GetCurrentUserId());
            return Ok(cart);
        }

        [Authorize]
        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
        {
            var cart = await _cartService.AddItem(GetCurrentUserId(), dto);
            return Ok(cart);  
        }

        [Authorize]
        [HttpPut("items/{cartItemId}")]
        public async Task<IActionResult> UpdateItem(int cartItemId, [FromBody] UpdateCartItemDto dto)
        {
            var cart = await _cartService.UpdateItem(GetCurrentUserId(), cartItemId, dto);
            return Ok(cart);
        }

        [Authorize]
        [HttpDelete("items/{cartItemId}")]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            var cart = await _cartService.RemoveItem(GetCurrentUserId(), cartItemId);
            return Ok(cart);
        }

        [Authorize]
        [HttpDelete()]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCart(GetCurrentUserId());
            return Ok();
        }
    }
}
