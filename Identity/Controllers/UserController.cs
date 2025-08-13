using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static readonly string[] Users = new[]
        {
            "Ibrahim", "Nadeem", "Ahmed","Heba", "Mariam", "Fatima", "Ali", "Zainab", "Omar", "Hassan"
        };

        private readonly ILogger<UserController> _logger;

        public UserController(ILogger<UserController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            await Task.Delay(4000); // Simulating a delay for demonstration purposes
            return Ok(Users);
        }
    }
}
