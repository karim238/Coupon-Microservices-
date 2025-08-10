using Microsoft.AspNetCore.Identity;

namespace Mang.Services.AuthApi.models
{
    public class ApplicationUser : IdentityUser
    {
         public string Name { get; set; }
    }
}
