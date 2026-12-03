using amazon.application.Contracts;
using amazon.dal;
using amazon.domain.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace amazon.infrastructure;

public class CommonQueriesRepository : ICommonQueriesRepository
{

    private readonly AmazonDbContext _amazonDbContext;

    public CommonQueriesRepository(AmazonDbContext amazonDbContext)
    {
        this._amazonDbContext = amazonDbContext;
    }

    public async Task<List<YourCartVM>> GetAllCartItemsAsync(int cartId)
    {
        var YourCartItems = from cart in _amazonDbContext.Carts
                            join
                            cartItem in _amazonDbContext.CartItems
                            on cart.CartId equals cartItem.CartId
                            join
                            product in _amazonDbContext.Products
                            on cartItem.ProductId equals product.ProductId
                            join
                            category in _amazonDbContext.Categories
                            on product.CategoryId equals category.CategoryId
                            where cart.CartId == cartId
                            select new YourCartVM
                            {
                                CartId = cart.CartId,
                                CartItemId = cartItem.CartItemId,
                                ProductId = cartItem.ProductId,

                                ProductName = product.ProductName,
                                CategoryName = category.CategoryName,
                                Price=product.UnitPrice,
                                Discount = product.Discount,
                                Quantity = cartItem.Quantity,
                                Size = cartItem.Size,
                                Picture = product.Picture,
                                

                            };
        return await YourCartItems.ToListAsync<YourCartVM>();
    }

    
}
 