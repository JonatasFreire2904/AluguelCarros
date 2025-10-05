using Microsoft.AspNetCore.Mvc;
using AluguelCarros.Api.Data;
using AluguelCarros.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AluguelCarros.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly AppDbContext _ctx;
        public CarsController(AppDbContext ctx) { _ctx = ctx; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _ctx.Cars.ToListAsync());

        // rota para admin adicionar carro (opcional para testes)
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Car car)
        {
            _ctx.Cars.Add(car);
            await _ctx.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = car.Id }, car);
        }
    }
}
