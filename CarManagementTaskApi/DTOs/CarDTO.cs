namespace CarManagementTaskApi.DTOs
{
    public class CarDTO
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public string? BrandName { get; set; }
        public int BrandId { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CarCreateDto
    {
        public required string Model { get; set; }
        public int Year { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public IFormFile? ImageFile { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BrandId { get; set;  }
    }

    public class CarUpdateDto
    {
        public required string Model { get; set; }
        public int Year { get; set; }
        public required string Color { get; set; }
        public decimal Price { get; set; }
        public IFormFile? ImageFile { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BrandId { get; set; }
    }
}
