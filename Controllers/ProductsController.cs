using Infoway.ShoeWorld.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace Infoway.ShoeWorld.UI.Controllers
{
    public class ProductsController : Controller
    {

        private readonly ProductsService _productsService;

        public ProductsController(ProductsService productsService)
                {

                _productsService = productsService;
                    
                }
        public async Task<IActionResult> Index()
        {
            ViewData["PageTitle"] = "Welcome to products list;";
            var products = await _productsService.GetAllProductsAsync();
            return View(products);
        }
    }
}
