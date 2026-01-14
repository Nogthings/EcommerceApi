using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.Dtos;


public record AddToCartDto(
    [Required] int ProductId,
    [Required, Range(1, 100)] int Quantity
);

public record CartItemDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal Price,
    int Quantity,
    decimal TotalPrice
);

public record ShoppingCartDto(
    int Id,
    string UserId,
    List<CartItemDto> Items,
    decimal GrandTotal
);
