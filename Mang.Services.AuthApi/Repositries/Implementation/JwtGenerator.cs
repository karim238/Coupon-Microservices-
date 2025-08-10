using Mang.Services.AuthApi.models;
using Mang.Services.AuthApi.Repositries.Interface;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Mang.Services.AuthApi.Repositries.Implementation
{
    public class JwtGenerator : IJWTGENRATOR
    {
        private readonly JwtOptions _jwtOptions;
        public JwtGenerator(IOptions<JwtOptions> jwtOptions)
        {
            this._jwtOptions = jwtOptions.Value;
        }
        public string GenerateJwtToken(ApplicationUser user)
        {
            var tokenhandler = new JwtSecurityTokenHandler();
            var key=Encoding.ASCII.GetBytes(_jwtOptions.Secret);
            var claimslist = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Email,user.Email),
                new Claim(JwtRegisteredClaimNames.Name,user.Name),
                new Claim(JwtRegisteredClaimNames.Sub,user.Id),
            };
            var tokendescreptor = new SecurityTokenDescriptor
            {
                Audience=_jwtOptions.Audience,
                Issuer=_jwtOptions.Issuer,
                Subject=new ClaimsIdentity(claimslist),
                Expires=DateTime.UtcNow.AddDays(8),
                SigningCredentials=new SigningCredentials(new SymmetricSecurityKey(key),SecurityAlgorithms.HmacSha256Signature),
            };
            var token = tokenhandler.CreateToken(tokendescreptor);
            return tokenhandler.WriteToken(token);
        }
    }
}
