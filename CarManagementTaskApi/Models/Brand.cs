using System.Data;

namespace CarManagementTaskApi.Models
{
    public class Brand
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Country { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public List<Car> Cars { get; set; } = [];
    }

    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; } = null!;
        public int Year { get; set; }
        public string Color { get; set; } = null!;
        public decimal Price { get; set; }
        public string? ImagePath { get; set; }
        public DateTime CreatedAt { get; set; }
        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;
    }
}
