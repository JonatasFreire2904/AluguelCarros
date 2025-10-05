using Microsoft.AspNetCore.Mvc;
using AluguelCarros.Api.Data;
using AluguelCarros.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AluguelCarros.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public RentalsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RentalDto dto)
        {
            var car = await _ctx.Cars.FindAsync(dto.CarId);
            if (car == null || !car.IsAvailable) return BadRequest(new { message = "Carro indisponível" });

            var rental = new Rental
            {
                CarId = dto.CarId,
                UserId = dto.UserId,
                StartDate = dto.StartDate,
                Days = dto.Days
            };

            car.IsAvailable = false;
            _ctx.Rentals.Add(rental);
            await _ctx.SaveChangesAsync();

            return Ok(rental);
        }

        [HttpGet("byuser/{userId}")]
        public async Task<IActionResult> ByUser(int userId)
        {
            var list = await _ctx.Rentals.Include(r => r.Car).Where(r => r.UserId == userId).ToListAsync();
            return Ok(list);
        }
    }

    public record RentalDto(int UserId, int CarId, DateTime StartDate, int Days);
}
