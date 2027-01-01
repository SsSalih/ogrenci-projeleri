using MasaLand.Data;
using Microsoft.AspNetCore.Mvc;

namespace MasaLand.ViewComponents
{
    public class Slider : ViewComponent
    {
        private readonly DataContext _context;

        public Slider(DataContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var sliders = _context.Sliders.Where(x => x.IsActive).OrderBy(i => i.Index).ToList();
            return View(sliders);
        }
    }
}
