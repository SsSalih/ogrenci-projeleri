using MasaLand.Data;
using MasaLand.Models;
using MasaLand.Models.FavoriteProduct;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MasaLand.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly DataContext _context;

        public HomeController(ILogger<HomeController> logger, DataContext context)
        {
            _logger = logger;
            _context = context;
        }

        public ActionResult Index()
        {
            // 1. Favori ürünleri çek ve FavoriProductModel'e dönüþtür
            var favoriteProducts = _context.Products
                                           .Where(p => p.FavoriProduct) // Favori ürünleri filtrele
                                           .Include(p => p.Category)    // Kategori bilgisini de yükle
                                           .Select(p => new FavoriProductModel
                                           {
                                               Id = p.ProductId,
                                               Name = p.Name,
                                               Description = p.Description,
                                               Price = p.Price,
                                               ImageUrl = p.ImageUrl!,
                                               CategoryId = p.CategoryId,
                                               Category = p.Category
                                           }).ToList();

            // 2. Ana ViewModel'i oluþtur ve doldur
            var viewModel = new HomeIndexViewModel
            {
                HomePageProducts = _context.Products.Where(x => x.HomePage).ToList(),
                Categories = _context.Categories.ToList(),
                FavoriteProducts = favoriteProducts // Oluþturduðumuz listeyi ata
            };

            // 3. View'a ana ViewModel'i gönder
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        
    }
}
