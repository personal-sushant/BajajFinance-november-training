using amazon.application.Contracts;
using amazon.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace amazon.application.Services;

public class CartItemsService
{
    private readonly ICommonRepository<CartItem> _cartItemRepository;

    public CartItemsService(ICommonRepository<CartItem> commonRepository)
    {
        this._cartItemRepository = commonRepository;
    }
    public async Task<IEnumerable<CartItem>> GetCartItemsByCartId(int cartId)
    {
        return (await _cartItemRepository.GetAllAsync()).Where(ci => ci.CartId == cartId);
    }
    public async Task<int> AddNewCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.AddAsync(cartItem);
    }
    public async Task<int> RemoveCartItem(int cartItemId)
    {
        return await _cartItemRepository.DeleteAsync(cartItemId);
    }
    public async Task<int> UpdateCartItem(CartItem cartItem)
    {
        return await _cartItemRepository.UpdateAsync(cartItem);
    }
}
