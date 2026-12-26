using Infoway.ShoeWorld.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Infoway.ShoeWorld.UI.Controllers
{
    public class CategoriesController : Controller
    {
        public readonly CategoriesService _categoriesService;

        public CategoriesController(CategoriesService categoriesService)
        {

            _categoriesService = categoriesService;                   
         }
        public  async Task<IActionResult> Index()
        {
            var categories = await _categoriesService.GetAllCategoriesAsync();
            return View(categories);
        }
    }
}
