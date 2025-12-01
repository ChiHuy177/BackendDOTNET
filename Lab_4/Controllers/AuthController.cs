using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Lab_4.Data;
using Lab_4.Models;
using Lab_4.Models.Request;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Lab_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly LibraryDataContext _libraryDataContext;
        private readonly IConfiguration _configuration;

        public AuthController(LibraryDataContext libraryDataContext, IConfiguration configuration)
        {
            _libraryDataContext = libraryDataContext;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            var hashedInputPassword = HashPassword(loginRequest.Password);
            var user = _libraryDataContext.Users.FirstOrDefault(u =>
                u.Username == loginRequest.Username && u.Password == hashedInputPassword
            );
            if (user == null)
            {
                return Unauthorized();
            }
            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("IsActive", user.IsActive ? "True" : "False"),
                new Claim("RegistrationDate", user.CreatedDate.ToString("o")),
                new Claim("CanManageCategories", user.CanManageCategories.HasValue && 
                                                 user.CanManageCategories.Value ? "True" : "False"),
                new Claim("EmailConfirmed", user.EmailConfirmed.HasValue && user.EmailConfirmed.Value ? "True" : "False")
            };
            var secretKey = _configuration["JwtSettings:SecretKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("JWT SecretKey is not configured.");
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}