using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthenticationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private static ConcurrentDictionary<string, string> UserData { get; set; } = new ConcurrentDictionary<string, string>();
        private readonly IConfiguration config;
        public AccountController(IConfiguration _config)
        {
            config = _config;
        }

        //api/account/login/{email}/{password}
        [HttpPost("login/{email}/{password}")]
        public async Task<IActionResult> Login(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e => e.Equals(email)).FirstOrDefault();
            if (!string.IsNullOrEmpty(getEmail))
            {
                UserData.TryGetValue(getEmail, out string? dbPassword);
                if (dbPassword == password)
                {
                    var jwtToken = GenerateJwtToken(getEmail);
                    return Ok(jwtToken);
                }
                else
                {
                    return Unauthorized("Invalid Password");
                }
            }
            return NotFound("Email Not Found");

        }

        [HttpPost("register/{email}/{password}")]
        public async Task<IActionResult> Register(string email, string password)
        {
            await Task.Delay(500);
            var getEmail = UserData!.Keys.Where(e => e.Equals(email)).FirstOrDefault();
            if (!string.IsNullOrEmpty(getEmail))
            {
                return BadRequest("Email already exists");
            }
            UserData[email] = password;
            return Ok("User registered successfully");
        }
        private object GenerateJwtToken(string getEmail)
        {
            var key = Encoding.UTF8.GetBytes(config.GetSection("Authentication:Key").Value!);
            var secretKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key);
            var credential = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
            var claims = new[] {
                new Claim(ClaimTypes.Email, getEmail),
            };
            var token = new JwtSecurityToken(
                issuer: config.GetSection("Authentication:Issuer").Value,
                audience: config.GetSection("Authentication:Audience").Value,
                claims: claims,
                expires: null, // Set expiration as needed
                signingCredentials: credential
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
