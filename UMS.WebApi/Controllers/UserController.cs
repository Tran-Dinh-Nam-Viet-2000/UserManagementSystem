using Microsoft.AspNetCore.Mvc;
using UMS.Users.Application.Services.Interface;

namespace UMS.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("Get-users")]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _userService.GetUsersAsync());
        }

        [HttpGet("Get-user")]
        public async Task<IActionResult> GetUser(int id)
        {
            return Ok(await _userService.GetUserAsync(id));
        }
    }
}
