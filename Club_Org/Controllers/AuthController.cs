using Club_Org.Entities;
using Club_Org.Service;
using Microsoft.AspNetCore.Mvc;

namespace Club_Org.Controllers
{
    public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAUserService _userService;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly IPasswordHasher _passwordHasher;

        public AuthController(IAUserService userService, JwtTokenGenerator jwtTokenGenerator, IPasswordHasher passwordHasher)
        {
            _userService = userService;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHasher = passwordHasher;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(AUser user)
        {
            var existingUser = await _userService.GetByEmailAsync(user.Email);
            if (existingUser != null)
                return BadRequest("Користувач уже існує.");

            user.Password = _passwordHasher.HashPassword(user.Password);
            await _userService.CreateAsync(user);

            return Ok("Користувач зареєстрований.");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var user = await _userService.GetByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized("Неправильна пошта або пароль.");

            if (!_passwordHasher.Verify(model.Password, user.Password))
                return Unauthorized("Неправильна пошта або пароль.");

            var token = _jwtTokenGenerator.Generate(user);
            return Ok(new
            {
                Token = token,
                TokenExpiryTime = DateTime.UtcNow.AddMinutes(60)
            });
        }
    }

}
