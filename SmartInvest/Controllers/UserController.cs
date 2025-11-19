using Microsoft.AspNetCore.Mvc;
using SmartInvest.Models;
using SmartInvest.Services;
using SmartInvest.Models;

namespace SmartInvest.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserRegisterRequest req)
        {
            var user = await _userService.Register(req.Username, req.Password, req.Monto, req.Perfil);
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginRequest req)
        {
            var user = await _userService.Login(req.Username, req.Password);
            if (user == null) return Unauthorized("Credenciales incorrectas");
            return Ok(user);
        }
    }

    public record UserRegisterRequest(string Username, string Password, decimal Monto, RiskProfile Perfil);
    public record UserLoginRequest(string Username, string Password);
}
