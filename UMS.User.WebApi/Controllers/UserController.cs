using Microsoft.AspNetCore.Mvc;
using UMS.Users.Application.Services.Interface;

namespace UMS.Users.WebApi.Controllers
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

        [HttpGet("Get-all-user")]
        public IActionResult GetAllUser()
        {
            return Ok(_userService.GetAllUserAsync());
        }
    }
}
