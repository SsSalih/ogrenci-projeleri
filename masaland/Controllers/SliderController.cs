using MasaLand.Data;
using MasaLand.Models.Slider;
using Microsoft.AspNetCore.Mvc;

namespace MasaLand.Controllers
{
    public class SliderController : Controller
    {
        private readonly DataContext _context;

        public SliderController(DataContext context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            var entity = _context.Sliders.Select(x => new SliderGetModel 
            {
                Id = x.Id,
                Title = x.Title,
                ImageUrl = x.ImageUrl,
                Index = x.Index,
                IsActive = x.IsActive
            }).ToList();

            return View(entity);
        }
    }
}
