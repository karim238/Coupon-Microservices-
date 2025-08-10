using Mang.Services.AuthApi.models;

namespace Mang.Services.AuthApi.Repositries.Interface
{
    public interface IJWTGENRATOR
    {
        string GenerateJwtToken(ApplicationUser user);
    }
}
