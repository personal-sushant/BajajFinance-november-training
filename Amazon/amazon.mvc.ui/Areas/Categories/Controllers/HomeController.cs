using amazon.application.Services;
using amazon.domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace amazon.mvc.ui.Areas.Categories.Controllers;

[Area("Categories")]
public class HomeController : Controller
{
    private readonly CategoryService categoryService;
    private readonly IMemoryCache _memoryCache;

    

    public HomeController(CategoryService categoryService, IMemoryCache memoryCache)
    {
        this.categoryService = categoryService;
        this._memoryCache = memoryCache;
    }

    public async Task<IActionResult> Index()
    {
        IEnumerable<Category> categories = _memoryCache.Get("CategoriesCache") as IEnumerable<Category>;
        if (categories == null)
        {
            var cats = await categoryService.GetAllCategoriesAsync();
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
            {
                AbsoluteExpiration = DateTime.Now.AddMinutes(45),
                SlidingExpiration=new TimeSpan(0,5,0)

            };

            _memoryCache.Set("CategoriesCache", cats, options);
            categories = cats;
        }
        //List<Category> Categories = await categoryService.GetAllCategoriesAsync();
        return View(categories);
    }
    public IActionResult Create()
    {
        return View();
    }
    //public IActionResult Create()
    //{
    //    return View();
    //}
}
