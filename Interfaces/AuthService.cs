using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.IdentityModel.Tokens;
using ParkingLotAPI.Application.DTOs.Requests;
using ParkingLotAPI.Application.DTOs.Responses;


namespace parking_lot_system.Interfaces
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;

        public AuthService(IConfiguration config)
        {
            _config = config;
        }

        public LoginResponse? Login(LoginRequest request)
        {
            if (!ValidateCredentials(request.Username, request.Password))
                return null;

            var expiresAt = DateTime.UtcNow.AddHours(2);

            var claims = new[]
            {
            new Claim(ClaimTypes.Name, request.Username)
        };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: expiresAt,
                signingCredentials: creds);

            return new LoginResponse
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt
            };
        }

        private static bool ValidateCredentials(string username, string password)
        {
            return username == "admin" && password == "admin123";
        }
    }
}
