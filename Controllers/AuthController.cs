using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Player2.Models;

namespace Player2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration
        )
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        [HttpPost("register-and-login")]
        public async Task<IActionResult> RegisterAndLogin()
        {
            // Generate random username & password
            var username = $"user{Guid.NewGuid().ToString("N").Substring(0, 8)}";
            var password = Guid.NewGuid().ToString("N").Substring(0, 12) + "aA1!"; // Identity-compliant

            var user = new ApplicationUser { UserName = username };

            // Register user
            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            // Generate JWT token
            var token = GenerateJwtToken(user);

            return Ok(
                new
                {
                    username,
                    password,
                    token,
                }
            );
        }

        private string GenerateJwtToken(ApplicationUser user)
        {
            var jwtKey =
                _configuration["Jwt:Key"]
                ?? throw new Exception("JWT Key is missing in configuration.");

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id), // user id for videos
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UserLoginModel loginModel)
        {
            // Find user by username
            var user = await _userManager.FindByNameAsync(loginModel.UserName);
            if (user == null)
                return Unauthorized("Invalid username or password.");

            // Check password
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginModel.Password);
            if (!isPasswordValid)
                return Unauthorized("Invalid username or password.");

            // Create JWT claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
            };

            // Generate token
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
        }
    }
}
