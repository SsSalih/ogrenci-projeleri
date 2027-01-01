namespace MasaLand.Models.Slider
{
    public class SliderGetModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int Index { get; set; }
    }
        
}
