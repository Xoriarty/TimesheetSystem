using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimesheetSystem.Api.Models;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TimesheetSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        public class LoginRequest
        {
            public string Login { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Login == request.Login);

            if (user == null || user.IsBlocked)
            {
                return Unauthorized(new { message = "Неверный логин или пользователь заблокирован" });
            }

            string hashedPassword = HashPassword(request.Password);

            if (user.PasswordHash != hashedPassword)
            {
                return Unauthorized(new { message = "Неверный пароль" });
            }

            return Ok(new
            {
                id = user.Id,
                login = user.Login,
                roleId = user.RoleId
            });
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return System.Convert.ToBase64String(hashedBytes);
            }
        }
    }
}