using MasaLand.Data;
using MasaLand.Models.FavoriteProduct;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MasaLand.Controllers
{
    public class FavoriteProductController : Controller
    {
        private readonly DataContext _context;

        public FavoriteProductController(DataContext context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            // 1. Veritabanından Orijinal Entity'leri (Product) ve ilişkili Category'leri yükle
            var fav = _context.FavoriProducts
                              .Include(p => p.Category) // Product'a ait Category verisini de çek!
                              // Filtrelemeyi Include'dan sonra yapabilirsiniz
                              .Select(x => new FavoriProductModel // Veriyi ViewModel'e dönüştür
                              {
                                  Id = x.Id,
                                  Name = x.Name,
                                  Description = x.Description,
                                  Price = x.Price,
                                  ImageUrl = x.ImageUrl!,

                                  CategoryId = x.CategoryId,
                                  
                                  Category = new Category
                                  {
                                      CategoryId = x.Category.CategoryId,
                                      CategoryName = x.Category.CategoryName
                                  }
                              })
                              .ToList();

            return View(fav);
        }
    }
}
