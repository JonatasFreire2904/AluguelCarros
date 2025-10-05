using Microsoft.AspNetCore.Mvc;
using AluguelCarros.Api.Data;
using AluguelCarros.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AluguelCarros.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthController(AppDbContext ctx) { _ctx = ctx; }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserCreateDto dto)
        {
            if (await _ctx.Users.AnyAsync(u => u.Email == dto.Email)) 
                return BadRequest(new { message = "Email já cadastrado" });

            var user = new User { UserName = dto.UserName, Email = dto.Email };
            user.PasswordHash = _hasher.HashPassword(user, dto.Password);
            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();
            return Ok(new { user.Id, user.UserName, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDto dto)
        {
            var user = await _ctx.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null) return Unauthorized(new { message = "Credenciais inválidas" });

            var res = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (res == PasswordVerificationResult.Failed) return Unauthorized(new { message = "Credenciais inválidas" });

            // para simplicidade, retornamos o userId (em produção use token ou sessão)
            return Ok(new { user.Id, user.UserName, user.Email });
        }
    }

    public record UserCreateDto(string UserName, string Email, string Password);
    public record UserLoginDto(string Email, string Password);
}
