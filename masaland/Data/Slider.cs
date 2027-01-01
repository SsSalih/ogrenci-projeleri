namespace MasaLand.Data
{
    public class Slider
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int Index { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
