using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WinITTask.Data;
using WinITTask.Entity;
using WinITTask.Model.RequestBody;

namespace WinITTask.Services
{
    public class AuthenticationService
    {
        private readonly IConfiguration _configuration;
        private readonly Appdb appdb;

        public AuthenticationService(IConfiguration configuration,Appdb _appdb)
        {
            _configuration = configuration;
            appdb = _appdb;
        }

        public string signup(SignupRequest request)
        {
            var User = new User
            {
                Username = request.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Email = request.Email
            };
            var token = generatetoken(request);

            appdb.users.Add(User);
            appdb.SaveChanges();
            return token;    

        }
        public string generatetoken(SignupRequest request)
        {
            var jwtSection = _configuration.GetSection("JwtSettings");
            var issuer = jwtSection["Issuer"];
            var audience = jwtSection["Audience"];
            var secret = jwtSection["SecretKey"];
            var expiryMinutes = int.Parse(jwtSection["ExpiryMinutes"] ?? "60");

            var claims = new[]
            {
                new Claim(ClaimTypes.Name,request.Username),
                new Claim(ClaimTypes.Email, request.Email)
                // add ClaimTypes.Role if you need roles
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(expiryMinutes);


            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires  );



             return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
