using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcommerceApi.Dtos;
using EcommerceApi.Services;

namespace EcommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    [HttpGet]
    public async Task<ActionResult<ShoppingCartDto>> GetCart()
    {
        var cart = await _cartService.GetCartAsync(GetUserId());
        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult> AddItem(AddToCartDto addToCartDto)
    {
        await _cartService.AddToCartAsync(GetUserId(), addToCartDto);
        return Ok("Item added to cart.");
    }

    [HttpDelete("items/{productId}")]
    public async Task<ActionResult> RemoveItem(int productId)
    {
        await _cartService.RemoveFromCartAsync(GetUserId(), productId);
        return Ok("Item removed from cart.");
    }

    [HttpDelete]
    public async Task<ActionResult> ClearCart()
    {
        await _cartService.ClearCartAsync(GetUserId());
        return NoContent();
    }

}
