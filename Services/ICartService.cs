using EcommerceApi.Dtos;

namespace EcommerceApi.Services;

public interface ICartService
{
    Task<ShoppingCartDto> GetCartAsync(string userId);
    Task AddToCartAsync(string userId, AddToCartDto addToCartDto);
    Task RemoveFromCartAsync(string userId, int productId);
    Task ClearCartAsync(string userId);
}

