using Microsoft.EntityFrameworkCore;
using EcommerceApi.Data;
using EcommerceApi.Dtos;
using EcommerceApi.Models;

namespace EcommerceApi.Services;

public class CartService : ICartService
{
    private readonly StoreContext _cartContext;

    public CartService(StoreContext cartContext)
    {
        _cartContext = cartContext;
    }

    public async Task<ShoppingCartDto> GetCartAsync(string userId)
    {
        var cart = await GetCartEntity(userId);

        return MapToDto(cart);
    }

    public async Task AddToCartAsync(string userId, AddToCartDto addToCartDto)
    {
        var cart = await GetCartEntity(userId);

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == addToCartDto.ProductId);

        if (existingItem != null)
        {
            existingItem.Quantity += addToCartDto.Quantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                ProductId = addToCartDto.ProductId,
                Quantity = addToCartDto.Quantity,
                ShoppingCartId = cart.Id
            });
        }

        await _cartContext.SaveChangesAsync();
    }

    public async Task RemoveFromCartAsync(string userId, int productId)
    {
        var cart = await GetCartEntity(userId);
        var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

        if (item != null)
        {
            cart.Items.Remove(item);
            await _cartContext.SaveChangesAsync();
        }
    }

    public async Task ClearCartAsync(string userId)
    {
        var cart = await GetCartEntity(userId);
        cart.Items.Clear();
        await _cartContext.SaveChangesAsync();
    }

    // --- Private helper methods ---
    private async Task<ShoppingCart> GetCartEntity(string userId)
    {
        var cart = await _cartContext.ShoppingCarts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new ShoppingCart { UserId = userId };
            _cartContext.ShoppingCarts.Add(cart);
            await _cartContext.SaveChangesAsync();
        }

        return cart;
    }

    private static ShoppingCartDto MapToDto(ShoppingCart cart)
    {
        var itemDtos = cart.Items.Select(i => new CartItemDto(
            i.Id,
            i.ProductId ?? 0,
            i.Product?.Name ?? "Unknown Product",
            i.Product?.Price ?? 0,
            i.Quantity,
            (i.Product?.Price ?? 0) * i.Quantity
        )).ToList();

        return new ShoppingCartDto(
            cart.Id,
            cart.UserId,
            itemDtos,
            itemDtos.Sum(i => i.TotalPrice)
        );
    }
}
