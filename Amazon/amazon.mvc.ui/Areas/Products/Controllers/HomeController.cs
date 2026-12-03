using amazon.application.Services;
using amazon.domain;
using amazon.mvc.ui.Areas.Products.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace amazon.mvc.ui.Areas.Products.Controllers
{

    [Area("Products")]
    public class HomeController : Controller
    {

        private readonly ProductService _productService;
       
        private readonly IMemoryCache _memoryCache;

        public HomeController(ProductService productService, IMemoryCache memoryCache)
        {
            _productService = productService;
            _memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index(ProductListViewModel filters)
        {
            HttpContext.Session.SetString("Initialized", "true");

            var products = await GetCachedProductsAsync();
            IEnumerable<Product> query = products;

            if (!string.IsNullOrWhiteSpace(filters.Search))
            {
                var search = filters.Search.Trim();
                query = query.Where(product =>
                    Contains(product.ProductName, search) ||
                    Contains(product.Description, search) ||
                    Contains(product.MadeIn, search) ||
                    Contains(product.ShoeType, search) ||
                    Contains(product.Gender, search) ||
                    Contains(product.WarrantyPeriod, search) ||
                    Contains(product.ReturnPolicy, search) ||
                    product.ProductId.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.UnitPrice.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.ManufacturingDate.ToString("yyyy-MM-dd").Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.Quantity.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.Discount.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    product.CategoryId.ToString().Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            query = FilterText(query, filters.ProductName, product => product.ProductName);
            query = FilterText(query, filters.Description, product => product.Description);
            query = FilterText(query, filters.MadeIn, product => product.MadeIn);
            query = FilterText(query, filters.ShoeType, product => product.ShoeType);
            query = FilterText(query, filters.Gender, product => product.Gender);
            query = FilterText(query, filters.WarrantyPeriod, product => product.WarrantyPeriod);
            query = FilterText(query, filters.ReturnPolicy, product => product.ReturnPolicy);

            if (filters.CategoryId.HasValue)
                query = query.Where(product => product.CategoryId == filters.CategoryId.Value);
            if (filters.MinPrice.HasValue)
                query = query.Where(product => product.UnitPrice >= filters.MinPrice.Value);
            if (filters.MaxPrice.HasValue)
                query = query.Where(product => product.UnitPrice <= filters.MaxPrice.Value);
            if (filters.MinQuantity.HasValue)
                query = query.Where(product => product.Quantity >= filters.MinQuantity.Value);
            if (filters.MaxQuantity.HasValue)
                query = query.Where(product => product.Quantity <= filters.MaxQuantity.Value);
            if (filters.MinDiscount.HasValue)
                query = query.Where(product => product.Discount >= filters.MinDiscount.Value);
            if (filters.MaxDiscount.HasValue)
                query = query.Where(product => product.Discount <= filters.MaxDiscount.Value);
            if (filters.ManufacturedFrom.HasValue)
                query = query.Where(product => product.ManufacturingDate.Date >= filters.ManufacturedFrom.Value.Date);
            if (filters.ManufacturedTo.HasValue)
                query = query.Where(product => product.ManufacturingDate.Date <= filters.ManufacturedTo.Value.Date);

            query = filters.Sort switch
            {
                "name-desc" => query.OrderByDescending(product => product.ProductName),
                "price-asc" => query.OrderBy(product => product.UnitPrice),
                "price-desc" => query.OrderByDescending(product => product.UnitPrice),
                "quantity-asc" => query.OrderBy(product => product.Quantity),
                "quantity-desc" => query.OrderByDescending(product => product.Quantity),
                "discount-desc" => query.OrderByDescending(product => product.Discount),
                "date-desc" => query.OrderByDescending(product => product.ManufacturingDate),
                "date-asc" => query.OrderBy(product => product.ManufacturingDate),
                _ => query.OrderBy(product => product.ProductName)
            };

            filters.PageSize = Math.Clamp(filters.PageSize, 1, 48);
            filters.TotalItems = query.Count();
            filters.Page = Math.Clamp(filters.Page, 1, filters.TotalPages);
            filters.Products = query
                .Skip((filters.Page - 1) * filters.PageSize)
                .Take(filters.PageSize)
                .ToList();

            return View(filters);
        }
        //public async Task<IActionResult> CatWiseProducts(int Id)
        //{
        //    var products =( await _productService.GetAllProductsAsync()).Where(product=>product.CategoryId==Id);
        //    return View("Index",products.ToList());
        //}
        public async Task<IActionResult> CatWiseProducts(int Id)
        {
            return await Index(new ProductListViewModel { CategoryId = Id });
        }

        private async Task<List<Product>> GetCachedProductsAsync()
        {
            if (_memoryCache.TryGetValue("ProductsCache", out List<Product>? products) && products != null)
                return products;

            products = await _productService.GetAllProductsAsync();
            _memoryCache.Set("ProductsCache", products, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(45),
                SlidingExpiration = TimeSpan.FromMinutes(5)
            });
            return products;
        }

        private static IEnumerable<Product> FilterText(
            IEnumerable<Product> products,
            string? value,
            Func<Product, string?> selector)
        {
            if (string.IsNullOrWhiteSpace(value))
                return products;

            var filter = value.Trim();
            return products.Where(product => Contains(selector(product), filter));
        }

        private static bool Contains(string? value, string search) =>
            !string.IsNullOrEmpty(value) && value.Contains(search, StringComparison.OrdinalIgnoreCase);
        public async Task<IActionResult> Details(int Id)
        {
            var product = await _productService.GetProductDetails(Id);
            return View(product);

        }
    }

}
