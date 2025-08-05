using ECommerce_API.Entities;
using ECommerce_API.Entities.Models;
using ECommerce_API.Service.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<ServiceResponse<int>>> Register(UserRegister user)
        {
            var response = await _authService.Register(new User
            {
                Email = user.Email,
            }, user.Password);

            return Ok(response);

        }

        [HttpPost("Login")]
        public async Task<ActionResult<ServiceResponse<string>>> Login(UserLogin user)
        {
            var result = await _authService.Login(user.Email, user.Password);
            if (result == null)
            {
                return BadRequest("Fail");
            }
            return Ok(result);
        }

        [HttpPut("Role-For-Admin/{email}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ServiceResponse<bool>>> RoleForAdmin([FromRoute]string email)
        {
            var response = await _authService.RoleForAdmin(email);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpPut("Change-Password")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> ChangePassword(UserChangePassword userChangePassword)
        {
            var response = await _authService.ChangePassword(userChangePassword.OldPassword, userChangePassword.NewPassword, userChangePassword.ConfirmPassword);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

        [HttpDelete("Delete-Account")]
        [Authorize]
        public async Task<ActionResult<ServiceResponse<bool>>> DeleteAccount(string password)
        {
            var response = await _authService.DeleteAcoount(password);
            if (!response.Success)
            {
                return BadRequest(response.Message);
            }
            return Ok(response);
        }

    }
}
