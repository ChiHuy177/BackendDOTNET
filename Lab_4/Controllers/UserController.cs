using Lab_4.Models;
using Lab_4.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Lab_4.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly LibraryDataContext _context;
        private readonly IConfiguration _configuration;

        public UserController(LibraryDataContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<ActionResult<User>> RegisterAsync(
            [FromBody] RegisterDTO input)
        {
            if (string.IsNullOrWhiteSpace(input.FullName))
            {
                return BadRequest("Full name is required");
            }

            if (string.IsNullOrWhiteSpace(input.Email))
            {
                return BadRequest("Email is required");
            }

            if (string.IsNullOrWhiteSpace(input.Password))
            {
                return BadRequest("Password is required");
            }

            if (string.IsNullOrWhiteSpace(input.Username))
            {
                return BadRequest("Username is required");
            }

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == input.Email && !u.IsDeleted);

            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }

            var existingUsername = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == input.Username && !u.IsDeleted);

            if (existingUsername != null)
            {
                return BadRequest("Username already exists");
            }

            var memberRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == 3);

            if (memberRole == null)
            {
                return StatusCode(500, "System error: Member role not found");
            }

            var activeCode = GenerateActiveCode();
            var hashedPassword = HashPassword(input.Password);

            var user = new User
            {
                FullName = input.FullName,
                Username = input.Username,
                Email = input.Email,
                Password = hashedPassword,
                Description = input.Description,
                Phone = input.Phone,
                Address = input.Address,
                Role = memberRole.RoleName,
                ActiveCode = activeCode,
                Status = 0,
                IsActive = false,
                IsLocked = false,
                IsDeleted = false,
                CreatedDate = DateTime.UtcNow,
                UserCode = GenerateUserCode()
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = memberRole.RoleId
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            SimulateSendActivationEmail(user.Email, activeCode);

            var response = new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.UserCode,
                Message = "Registration successful. Please check your email for activation code."
            };

            return Ok(response);
        }

        [HttpGet("activate")]
        public async Task<ActionResult> ActivateAccountAsync([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest("Activation code is required");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.ActiveCode == code && !u.IsDeleted);

            if (user == null)
            {
                return NotFound("Invalid activation code");
            }

            if (user.IsActive)
            {
                return BadRequest("Account is already activated");
            }

            user.IsActive = true;
            user.Status = 1;
            user.ActiveCode = null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Account activated successfully" });
        }

        [HttpPost("activate")]
        public async Task<ActionResult> ActivateAccountPostAsync([FromBody] ActiveDTO input)
        {
            if (string.IsNullOrWhiteSpace(input.Code))
            {
                return BadRequest("Activation code is required");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.ActiveCode == input.Code && !u.IsDeleted);

            if (user == null)
            {
                return NotFound("Invalid activation code");
            }

            if (user.IsActive)
            {
                return BadRequest("Account is already activated");
            }

            user.IsActive = true;
            user.Status = 1;
            user.EmailConfirmed = true;
            user.ActiveCode = null;
            if (user.Role == "Admin")
            {
                user.CanManageCategories = true;
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Account activated successfully" });
        }

        [HttpPost("login")]
        public async Task<ActionResult> LoginAsync([FromBody] LoginDTO input)
        {
            if (string.IsNullOrWhiteSpace(input.Email) || string.IsNullOrWhiteSpace(input.Password))
            {
                return BadRequest("Email and password are required");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == input.Email && !u.IsDeleted);

            if (user == null)
            {
                return Unauthorized("Invalid email or password");
            }

            if (!VerifyPassword(input.Password, user.Password))
            {
                return Unauthorized("Invalid email or password");
            }

            if (!user.IsActive)
            {
                return BadRequest("Account is not activated. Please check your email for activation code.");
            }

            if (user.IsLocked)
            {
                return BadRequest("Account is locked. Please contact administrator.");
            }

            var response = new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.UserCode,
                user.Status,
                Message = "Login successful"
            };

            return Ok(response);
        }

        private string GenerateActiveCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }

        private string GenerateUserCode()
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var random = new Random().Next(1000, 9999);
            return $"USER{timestamp}{random}";
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hashedPassword;
        }

        private void SimulateSendActivationEmail(string email, string activeCode)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("SENDING ACTIVATION EMAIL");
            Console.WriteLine($"To: {email}");
            Console.WriteLine($"Subject: Activate Your Account");
            Console.WriteLine($"Activation Code: {activeCode}");
            Console.WriteLine($"Activation Link: {_configuration["AppUrl"]}/api/users/activate?code={activeCode}");
            Console.WriteLine("========================================");
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetMe()
        {
            var username = User.Identity?.Name;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            return Ok(new { username, role });
        }

        [HttpPut("change-role")]
        [Authorize]
        public async Task<ActionResult> ChangeUserRoleAsync([FromBody] ChangeRoleDTO input)
        {
            if (input.UserId <= 0)
            {
                return BadRequest("UserId is required and must be greater than 0");
            }

            if (input.RoleId <= 0)
            {
                return BadRequest("RoleId is required and must be greater than 0");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserId == input.UserId && !u.IsDeleted);

            if (user == null)
            {
                return NotFound("User not found");
            }

            var newRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == input.RoleId);

            if (newRole == null)
            {
                return NotFound("Role not found");
            }

            var existingUserRoles = await _context.UserRoles
                .Where(ur => ur.UserId == input.UserId)
                .ToListAsync();

            if (existingUserRoles.Any())
            {
                _context.UserRoles.RemoveRange(existingUserRoles);
            }

            user.Role = newRole.RoleName;

            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = newRole.RoleId
            };

            _context.Users.Update(user);
            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "User role updated successfully",
                UserId = user.UserId,
                Username = user.Username,
                OldRole = existingUserRoles.FirstOrDefault()?.RoleId,
                NewRole = newRole.RoleName,
                NewRoleId = newRole.RoleId
            });
        }
    }
}