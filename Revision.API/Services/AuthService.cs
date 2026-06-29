using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Interfaces;
using Revision.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Revision.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }
        public async Task<AuthResponseDto> Login(LoginRequestDto request)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                throw new Exception("Invalid email or password.");
            }

            return BuildAuthResponse(user);
        }

        public async Task<AuthResponseDto> Register(RegisterRequestDto request)
        { 
            bool emailExists = await _context.Users.AnyAsync(u => u.Email == request.Email);

            if (emailExists)
                throw new Exception("Email is already in use.");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                PasswordHash = hashedPassword
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return BuildAuthResponse(user);
        }

        // ─── مشترك بين Login و Register ──────────────────────────
        private AuthResponseDto BuildAuthResponse(User user)
        {
            var token = GenerateJwtToken(user);
            var expiresAt = DateTime.UtcNow.AddDays(_config.GetValue<int>("Jwt:DurationInDays"));

            return new AuthResponseDto
            {
                Token = token,
                Name = user.Name,
                Email = user.Email,
                ExpiresAt = expiresAt
            };
        }
            
        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_config["Jwt:Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email,          user.Email),
                new Claim(ClaimTypes.Name,           user.Name),
                new Claim(ClaimTypes.Role,           user.Role.ToString())
            };

            var tokenObj = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_config.GetValue<int>("Jwt:DurationInDays")),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenObj);
        }
    }
}
