using Menu.Data;
using Microsoft.AspNetCore.Mvc;
using Menu.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;

namespace Menu.Controllers
{
    public class MenuController : Controller
    {
        private readonly MenuContext _context;

        public MenuController(MenuContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string SearchString)
        {
            var dishes = from d in _context.Dishes
                       select d;
            if (!string.IsNullOrEmpty(SearchString))
            {
                var search = SearchString.Trim().ToLower();
                dishes = dishes.Where(d => d.Name.ToLower().Contains(search));

            }

            return View(await dishes.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            var dish = await _context.Dishes
                .Include(di => di.DishIngredients)
                .ThenInclude(i => i.Ingredient)
                .FirstOrDefaultAsync(x => x.Id == id);
            if(dish == null)
            {
                return NotFound();
            }
            return View(dish);
        }
    }
}
