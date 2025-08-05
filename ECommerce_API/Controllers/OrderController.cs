using ECommerce_API.Entities;
using ECommerce_API.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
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

        [HttpGet("Get-Order-By-User"), Authorize]
        public async Task<ActionResult<ServiceResponse<List<Order>>>> GetOrderByUser()
        {
            var result = await _orderService.GetOrderByUser();
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("Store-Cart_Item"), Authorize]
        public async Task<ActionResult<ServiceResponse<List<Order>>>> StoreCartItems(List<Order> order)
        {
            var result = await _orderService.StoreCartItem(order);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPost("Refund/{orderId}"), Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> Refund([FromRoute]int orderId)
        {
            var result = await _orderService.Refund(orderId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
    }
}
