using Mang.Services.AuthApi.models.DTO;
using Mang.Services.AuthApi.Repositries.Interface;
using Mango.Services.AuthApi.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mang.Services.AuthApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthAPIController : ControllerBase
    {
        private readonly IAuth IAuth;
        protected ResponseDto responseDto;
        public AuthAPIController(IAuth auth)
        {
            this.IAuth = auth;
            responseDto = new();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistrationRequestDto registerrequest)
        {
            var error = await IAuth.register(registerrequest);
            if (!string.IsNullOrEmpty(error))
            {
                responseDto.IsSuccess = false;
                responseDto.Message = error;
                return BadRequest(error);
            }
            else
            {
                return Ok(responseDto);
            }
            
        }

        [HttpPost("login")]
        public async Task<IActionResult> loginuser([FromBody] LoginRequestDto model)
        {

            var loginresposne = await IAuth.login(model);
            if (loginresposne.User == null)
            {
                responseDto.IsSuccess=false;
                responseDto.Message = "UserName or Passwork is Incorect ";
                return BadRequest(loginresposne);
            }
            responseDto.Result = loginresposne;
            return Ok(loginresposne);
            
        }
        [HttpPost("assignrole")]
        public async Task<IActionResult> assignrole([FromBody] RegistrationRequestDto model )
        {
            var assignrolesuccfull = await IAuth.Assignrole(model.Email, model.Role.ToUpper());
            if (!assignrolesuccfull)
            {
                responseDto.IsSuccess=false;
                responseDto.Message = "error encounted";
                return BadRequest(assignrolesuccfull);
            }
            responseDto.Result=assignrolesuccfull;
            return Ok(assignrolesuccfull);
        }
    }
}
