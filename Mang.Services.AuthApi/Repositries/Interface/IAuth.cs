using Mang.Services.AuthApi.models.DTO;

namespace Mang.Services.AuthApi.Repositries.Interface
{
    public interface IAuth
    {
        Task<string> register(RegistrationRequestDto registrationRequestDto);
        Task<LoginResponseDto> login(LoginRequestDto loginRequestDto);
        Task<bool> Assignrole(string email,string rolename);

    }
}
