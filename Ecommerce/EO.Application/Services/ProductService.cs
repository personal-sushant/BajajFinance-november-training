using EO.Application.Contracts;
using EO.Application.Services;
using EO.Entities;

namespace EO.Services;

public class ProductService : CommonService<Product>
{
    public ProductService(ICommonRepository<Product> productRepo)
        : base(productRepo)
    {
    }
}