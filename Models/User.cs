using Microsoft.AspNetCore.Identity;

namespace EcommerceApi.Models;

public class User : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
