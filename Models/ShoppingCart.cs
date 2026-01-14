
namespace EcommerceApi.Models;

public class ShoppingCart
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public User? user { get; set; }
    public List<CartItem> Items { get; set; } = new();
}
