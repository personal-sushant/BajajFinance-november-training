using EO.Application.Contracts;
using EO.Application.Services;
using EO.Entities;

namespace EO.Services;

public class CategoryService : CommonService<Category>
{
    public CategoryService(ICommonRepository<Category> categoryRepo)
        : base(categoryRepo)
    {
    }
}