namespace MasaLand.Data
{
    public class Product
    {
            public int ProductId { get; set; }
            public string Name { get; set; } = null!;
            public string? Description { get; set; }
            public double Price { get; set; }
            public string? ImageUrl { get; set; }
            public bool HomePage { get; set; }
            public bool FavoriProduct { get; set; }
            public bool BestSellers { get; set; }
            public int CategoryId { get; set; }
            public Category Category { get; set; } = null!;
            public int EmplooyerId { get; set; }
            public Emplooyer Emplooyer { get; set; } = null!;
    }
}
