using ECommerce_API.Entities;
using ECommerce_API.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserMoneyController : ControllerBase
    {
        private readonly IUserMoneyService _userMoneyService;
        public UserMoneyController(IUserMoneyService userMoneyService)
        {
            _userMoneyService = userMoneyService;
        }

        [HttpPost("Add-money"), Authorize]
        public async Task<ActionResult<ServiceResponse<UserMoney>>> CreateUserMoney(UserMoney money)
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (user == null)
            {
                return BadRequest("User is not found");
            }
            money.UserId = int.Parse(user);
            var result = await _userMoneyService.AddMoney(money);
            return Ok(result);
        }
    }
}
