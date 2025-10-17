namespace CarManagementTaskApi.DTos
{
    public class BrandDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> CarModels { get; set; } = [];
    }

    public class BrandCreateDto
    {
        public required string Name { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BrandUpdateDto
    {
        public  string Name { get; set; }
        public  string Country { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
