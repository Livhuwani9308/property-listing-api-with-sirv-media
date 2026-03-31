using GenCoreAPI.Entities;
using GenCoreAPI.Entities.DTOs;
using GenCoreAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GenCoreAPI.Controllers
{
    public class UserController(IUserService _userService) : BaseController
    {
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<ActionResult> RegisterAsync(User model)
        {
            var response = await _userService.RegisterAsync(model);

            return StatusCode(response.StatusCode, response);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult> LoginAsync(LoginDto model)
        {
            var response = await _userService.LoginAsync(model);

            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("list")]
        public async Task<ActionResult> GetUsersListAsync()
        {
            var response = await _userService.GetUsersListAsync();

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("search")]
        public async Task<ActionResult> SearchUserAsync([FromBody] SearchUserModelDto model)
        {
            var response = await _userService.SearchUserAsync(model);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult> UpdateUserAsync(int id, [FromBody] UserDto model)
        {
            var response = await _userService.UpdateUserAsync(id, model);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("reset-password/{id}")]
        public async Task<ActionResult> ResetPasswordAsync(int id, [FromBody] ResetPasswordDto model)
        {
            var response = await _userService.ResetPasswordAsync(id, model);

            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("delete/{id}")]
        public async Task<ActionResult> DeleteUserAsync(int id)
        {
            var response = await _userService.DeleteUserAsync(id);

            return StatusCode(response.StatusCode, response);
        }
    }
}