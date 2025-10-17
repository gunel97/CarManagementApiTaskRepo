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
        public IActionResult GetAll()
        {
            var brands = _dbContext.Brands.ToList();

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
        public IActionResult GetById(int id)
        {
            var brand = _dbContext.Brands.FirstOrDefault(x => x.Id == id);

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
        public IActionResult Create ([FromBody] BrandCreateDto createDto)
        {
            var brand = new Brand
            {
                Name = createDto.Name,
                Country = createDto.Country!,
                CreatedAt = createDto.CreatedAt
            };

            _dbContext.Brands.Add(brand);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = brand.Id }, createDto);
        }

        [HttpPut("{id}")]
        public IActionResult Update( int id, [FromBody] BrandUpdateDto updateDto)
        {

            var brand = _dbContext.Brands.Find(id);
            if(brand == null)
                return NotFound();

            brand.Name = updateDto.Name;
            brand.Country = updateDto.Country;
            brand.CreatedAt = updateDto.CreatedAt;

            _dbContext.SaveChanges();
            return NoContent();
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] int id)
        {
            var brand = _dbContext.Brands.FirstOrDefault(b => b.Id == id);
            if (brand == null) 
                return NotFound();

            _dbContext.Brands.Remove(brand);
            _dbContext.SaveChanges();

            return NoContent();
        }
    }
}
