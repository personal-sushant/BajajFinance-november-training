using amazon.application.Contracts;
using amazon.domain;

namespace amazon.application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product> _productRepository;

    public ProductService(ICommonRepository<Product> productRepository)
    {
        _productRepository = productRepository;
    }
    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productRepository.GetAllAsync();
    }
    public async Task<Product> GetProductDetails(int productId)
    {
        return await _productRepository.GetByIdAsync(productId);
    }
}
