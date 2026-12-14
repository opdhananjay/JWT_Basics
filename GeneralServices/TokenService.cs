using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace WebApp.GeneralServices
{
    public class TokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string email)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");

            var secretKey = jwtSettings["key"];

            // Create Claims 
            var claims = new List<Claim> 
            {
                new Claim(ClaimTypes.Email, email)
            };

            // Create Signing Key 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
            
            // create signing credenmtial 
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create Jwt Object 
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



    }
}
