using CarManagementTaskApi.Data;
using CarManagementTaskApi.DTos;
using CarManagementTaskApi.DTOs;
using CarManagementTaskApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CarManagementTaskApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public CarsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var cars = _dbContext.Cars.Include(x => x.Brand).ToList() ;

            var carDtos = cars.Select(c => new
            {
                c.Id,
                c.Model,
                c.Year,
                c.Color,
                c.Price,
                BrandName = c.Brand != null ? c.Brand.Name : null,
                c.BrandId,
                c.ImagePath,
                c.CreatedAt
            });

            return Ok(carDtos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var car = _dbContext.Cars.Include(x => x.Brand).FirstOrDefault(x=>x.Id==id);
            
            if (car == null)
                return NotFound();

            var carDto = new
            {
                car.Id,
                car.Model,
                car.Year,
                car.Color,
                car.Price,
                BrandName = car.Brand != null ? car.Brand.Name : null,
                car.BrandId,
                car.ImagePath,
                car.CreatedAt
            };

            return Ok(carDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CarCreateDto createDto)
        {
            string filePath="";
            if (createDto.ImageFile != null && createDto.ImageFile.Length != 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                filePath = Path.Combine(uploadsFolder, createDto.ImageFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await createDto.ImageFile.CopyToAsync(stream);
                }
            }

            var car = new Car
            {
                Model = createDto.Model,
                Color = createDto.Color!,
                CreatedAt = createDto.CreatedAt,
                Year = createDto.Year,
                Price = createDto.Price,
                ImagePath=filePath,
                BrandId=createDto.BrandId,
            };

            _dbContext.Cars.Add(car);
            _dbContext.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = car.Id }, createDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CarUpdateDto updateDto)
        {
            var car = _dbContext.Cars.Find(id);
            if (car == null)
                return NotFound();

            var oldFilePath = car.ImagePath;

            string filePath = "";
            if (updateDto.ImageFile != null && updateDto.ImageFile.Length != 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                filePath = Path.Combine(uploadsFolder, updateDto.ImageFile.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await updateDto.ImageFile.CopyToAsync(stream);
                }

                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);
            }
            else
                filePath = oldFilePath!;


            car.Model = updateDto.Model;
            car.Color = updateDto.Color;
            car.CreatedAt = updateDto.CreatedAt;
            car.Price = updateDto.Price;
            car.Year = updateDto.Year;
            car.ImagePath = filePath;
            car.BrandId = updateDto.BrandId;

            _dbContext.SaveChanges();
            return NoContent();
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] int id)
        {
            var car = _dbContext.Cars.FirstOrDefault(c => c.Id == id);
            if (car == null)
                return NotFound();

            var oldFilePath = car.ImagePath;
            if (System.IO.File.Exists(oldFilePath))
                System.IO.File.Delete(oldFilePath);

            _dbContext.Cars.Remove(car);
            _dbContext.SaveChanges();

            return NoContent();
        }

    }
}
