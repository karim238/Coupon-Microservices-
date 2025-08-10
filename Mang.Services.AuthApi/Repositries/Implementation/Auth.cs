using Mang.Services.AuthApi.models;
using Mang.Services.AuthApi.models.DTO;
using Mang.Services.AuthApi.Repositries.Interface;
using Mango.Services.AuthApi.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Mang.Services.AuthApi.Repositries.Implementation
{
    public class Auth : IAuth
    {
        private readonly AppDbcontext dbcontext;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly IJWTGENRATOR jwtgenrator;
        public Auth(AppDbcontext dbcontext,UserManager<ApplicationUser> userManager,RoleManager<IdentityRole>roleManager,IJWTGENRATOR jWTGENRATOR)
        {
            this.jwtgenrator = jWTGENRATOR;
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.dbcontext = dbcontext;

        }

        public async Task<bool> Assignrole(string email, string rolename)
        {
            var user =await dbcontext.ApplicationUsers.FirstOrDefaultAsync(u=>u.Email.ToLower() == email.ToLower());
            if (user != null)
            {
                if (! await roleManager.RoleExistsAsync(rolename))
                {
                    // create role if it dose not exsist
                    await roleManager.CreateAsync(new IdentityRole(rolename));
                }
                await userManager.AddToRoleAsync(user,rolename);
                return true;
            }
            return false;
        }

        public async Task<LoginResponseDto> login(LoginRequestDto loginRequestDto)
        {
            var user=await dbcontext.ApplicationUsers.FirstOrDefaultAsync(u=>u.UserName.ToLower() == loginRequestDto.UserName.ToLower());
            bool is_valid= await userManager.CheckPasswordAsync(user,loginRequestDto.Password);
            if (user == null || is_valid==false)
            {
                return new LoginResponseDto() { User=null,Token=""};
            }
            // if user wasa found we need to generate JWT Token 
            var token = jwtgenrator.GenerateJwtToken(user);
            UserDto userDto = new UserDto()
            {
                Email=user.Email,
                ID=user.Id,
                Name=user.UserName,
                PhobneNumber=user.PhoneNumber
            };
            LoginResponseDto loginResponseDto = new LoginResponseDto() { User = userDto, Token = token };
            return loginResponseDto;

        }

        public async Task<string> register(RegistrationRequestDto registrationRequestDto)
        {
            ApplicationUser user = new()
            {
                UserName = registrationRequestDto.Email,
                Email = registrationRequestDto.Email,
                NormalizedEmail = registrationRequestDto.Email.ToUpper(),
                Name = registrationRequestDto.Name,
                PhoneNumber = registrationRequestDto.PhoneNumber,


            };
            try
            {
                var result = await userManager.CreateAsync(user, registrationRequestDto.Password);
                if (result.Succeeded)
                {
                    var user_return=  dbcontext.ApplicationUsers.First(u=>u.UserName == registrationRequestDto.Email);
                    UserDto userDto = new()
                    {
                        Email=user_return.Email,
                        Name = user_return.Name,
                        PhobneNumber=user_return.PhoneNumber,
                        ID=user_return.Id
                    };
                    return "";
                }
                else
                {
                    return result.Errors.FirstOrDefault().Description;
                }

            }
            catch (Exception ex)
            {

            }
            return "Error Ecounted";
            }
    }
}
