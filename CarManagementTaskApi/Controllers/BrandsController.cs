using CarManagementTaskApi.Data;
using CarManagementTaskApi.DTos;
using CarManagementTaskApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarManagementTaskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public BrandsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var brands = await _dbContext.Brands.ToListAsync();

            var brandDtos = brands.Select(b => new
            {
                b.Id,
                b.Name,
                b.Country,
                b.CreatedAt,
                CarModels = b.Cars.Select(c => c.Model).ToList()
            }).ToList();

            return Ok(brandDtos);
        }

        [HttpGet("{id}")]
        public async Task< IActionResult> GetById(int id)
        {
            var brand = await _dbContext.Brands.FirstOrDefaultAsync(x => x.Id == id);

            if (brand == null)
                return NotFound();

            var brandDto = new
            {
                brand.Id,
                brand.Name,
                brand.Country,
                brand.CreatedAt,
                CarModels = brand.Cars.Select(c => c.Model).ToList()
            };

            return Ok(brandDto);
        }

        [HttpPost]
        public async Task< IActionResult> Create ([FromBody] BrandCreateDto createDto)
        {
            var brand = new Brand
            {
                Name = createDto.Name,
                Country = createDto.Country!,
                CreatedAt = createDto.CreatedAt
            };

            await _dbContext.Brands.AddAsync(brand);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, createDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update( int id, [FromBody] BrandUpdateDto updateDto)
        {

            var brand = await _dbContext.Brands.FindAsync(id);
            if(brand == null)
                return NotFound();

            brand.Name = updateDto.Name;
            brand.Country = updateDto.Country;
            brand.CreatedAt = updateDto.CreatedAt;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete]
        public async Task< IActionResult> Delete([FromBody] int id)
        {
            var brand = await _dbContext.Brands.FirstOrDefaultAsync(b => b.Id == id);
            if (brand == null) 
                return NotFound();

            _dbContext.Brands.Remove(brand);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
