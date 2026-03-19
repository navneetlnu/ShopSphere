using Microsoft.IdentityModel.Tokens;
using ShopSphere.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopSphere.Services.Security
{
    /*-----Service responsible for generating JWT Token----------*/
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;

        // Iconfiguration allows us to read settings from appsettings.json
        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(User user)
        {
            /*-------------Secret key from appsettings.json------------*/

            var Key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            /*-------------Signing credentials used to sign token------------*/

            var creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);

            /*-------------Claims are pieces of information stored in token------------*/

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),

            };

            /*-----------------------------------------------Create Token--------------------------------------*/

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
                );

            // ConvertToken object to string
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
