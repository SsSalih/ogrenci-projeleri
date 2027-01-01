using MasaLand.Data;
using MasaLand.Models.FavoriteProduct; // Gerekli using
using System.Collections.Generic;

namespace MasaLand.Models
{
    public class HomeIndexViewModel
    {
        public List<Product> HomePageProducts { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<FavoriProductModel> FavoriteProducts { get; set; } = new();
    }
}
