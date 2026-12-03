using amazon.application.Contracts;
using amazon.domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace amazon.application.Services;

public class CartService
{

    private readonly ICommonRepository<Cart> _cartRepository;

    public CartService(ICommonRepository<Cart>  cartRepository)
    {
        _cartRepository = cartRepository;
    }
    public async Task<List<Cart>> GetAllCartsAsync()
    {
        return await _cartRepository.GetAllAsync();
    }
    public async Task<Cart> GetCartDetailsAsync(int cartId)
    {
        return await _cartRepository.GetByIdAsync(cartId);
    }
    public async Task<int> CreateNewCart(Cart cart)
    {
        return await _cartRepository.AddAsync(cart);
        
    }

}
