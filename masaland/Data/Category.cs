namespace MasaLand.Data
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = null!;

        public string? Url { get; set; }

        public List<Product> Products { get; set; } = new();
    }
}