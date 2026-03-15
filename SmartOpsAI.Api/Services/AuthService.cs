using Microsoft.IdentityModel.Tokens;//creating secruity key and signing token
using SmartOpsAI.Api.Models;
using System.IdentityModel.Tokens.Jwt;//create jwt token and seialize the token
using System.Security.Claims;//store the all the details of claims
using System.Text;
namespace SmartOpsAI.Api.Services
{
    public class AuthService//service class 
    {
        private readonly IConfiguration _config;
        public AuthService(IConfiguration config) { _config = config; }
        public string GenerateToken(User user) 
        { 
            var jwtKey = _config["Jwt:Key"]!; 
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)); //converting string to bytes-create secuirty key
            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.Username), 
                                           new Claim(ClaimTypes.Email, user.Email) };//data stored in to token//claims beacuse api can later access them
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);//create signing credentials
            var token = new JwtSecurityToken(claims: claims, 
                expires: DateTime.UtcNow.AddHours(2), 
                signingCredentials: creds);//this build acutal token
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        //public string HashPassword(string password) { return BCrypt.Net.BCrypt.HashPassword(password); }
        //public bool VerifyPassword(string password, string hash) { return BCrypt.Net.BCrypt.Verify(password, hash); }
    }
}
