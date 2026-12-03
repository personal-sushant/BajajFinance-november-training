using amazon.application.Services;
using amazon.domain;
using amazon.mvc.ui.Areas.Products.Models;
using amazon.mvc.ui.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics;

namespace amazon.mvc.ui.Controllers
{
   
    public class HomeController : Controller
    {
        private readonly ProductService _productService;
        private readonly IMemoryCache _memoryCache;

        public HomeController(ProductService productService, IMemoryCache memoryCache)
        {
            _productService = productService;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index()
        {
            if (!_memoryCache.TryGetValue("ProductsCache", out List<Product>? products))
            {
                products = await _productService.GetAllProductsAsync();

                _memoryCache.Set("ProductsCache", products, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(45),
                    SlidingExpiration = TimeSpan.FromMinutes(5)
                });
            }

            return View("~/Areas/Products/Views/Home/Index.cshtml", new ProductListViewModel
            {
                Products = products,
                TotalItems = products.Count,
                Page = 1
            });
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
