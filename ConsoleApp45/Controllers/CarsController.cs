using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ConsoleApp45.Data;
using ConsoleApp45.DTOs;
using ConsoleApp45.Models;

namespace ConsoleApp45.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CarsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarReadDto>>> GetAll()
        {
            var cars = await _context.Cars.ToListAsync();
            return cars.Select(c => new CarReadDto
            {
                Id = c.Id,
                Brand = c.Brand,
                Model = c.Model,
                Year = c.Year,
                VIN = c.VIN
            }).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SCarReadDto>> GetById(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();
            return new CarReadDto
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Year = car.Year,
                VIN = car.VIN
            };
        }

        [HttpPost]
        public async Task<ActionResult<CarReadDto>> Create(CarCreateDto dto)
        {
            if (await _context.Cars.AnyAsync(c => c.VIN == dto.VIN))
                return BadRequest("VIN already exists");

            var car = new Car
            {
                Brand = dto.Brand,
                Model = dto.Model,
                Year = dto.Year,
                VIN = dto.VIN
            };

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = car.Id }, new CarReadDto
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Year = car.Year,
                VIN = car.VIN
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CarUpdateDto dto)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            if (await _context.Cars.AnyAsync(c => c.VIN == dto.VIN && c.Id != id))
                return BadRequest("VIN already exists");

            car.Brand = dto.Brand;
            car.Model = dto.Model;
            car.Year = dto.Year;
            car.VIN = dto.VIN;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
