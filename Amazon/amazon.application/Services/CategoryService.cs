using amazon.application.Contracts;
using amazon.domain;

namespace amazon.application.Services;

public class CategoryService
{
    private readonly ICommonRepository<Category> _categoryRepository;

    public CategoryService(ICommonRepository<Category> categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }
    public async Task<Category> GetCategoryDetails(int productId)
    {
        return await _categoryRepository.GetByIdAsync(productId);
    }

}
