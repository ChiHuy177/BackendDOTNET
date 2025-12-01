using Lab_4.Data;
using Lab_4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly LibraryDataContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AuthorController(LibraryDataContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Author>>> GetAllAsync([FromQuery] string? name = null)
        {
            var query = _context.Authors
                .Where(a => !a.IsDeleted && a.IsActive);

            if (!string.IsNullOrWhiteSpace(name))
            {
                query = query.Where(a =>
                    a.FirstName.Contains(name) ||
                    a.LastName.Contains(name) ||
                    (a.FirstName + " " + a.LastName).Contains(name));
            }

            var authors = await query.ToListAsync();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Author>> GetByIdAsync(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.AuthorId == id && !a.IsDeleted);

            if (author == null)
            {
                return NotFound($"Cannot find Author with id {id}");
            }
            return Ok(author);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<Author>> AddAsync(
            [FromForm] string firstName,
            [FromForm] string lastName,
            [FromForm] DateTime dateOfBirth,
            [FromForm] string email,
            [FromForm] string? biography,
            [FromForm] string? nationality,
            [FromForm] string? website,
            IFormFile? avatar)
        {
            // Validate Model
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return BadRequest("FirstName and LastName are required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Email is required.");
            }


            string? avatarPath = null;

            var author = new Author
            {
                FirstName = firstName,
                LastName = lastName,
                DateOfBirth = dateOfBirth,
                Email = email,
                Biography = biography,
                Nationality = nationality,
                Website = website,
                Avatar = avatarPath,
                CreatedDate = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();

            return Ok(author);
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateAsync(
            int id,
            [FromForm] string firstName,
            [FromForm] string lastName,
            [FromForm] DateTime dateOfBirth,
            [FromForm] string email,
            [FromForm] string? biography,
            [FromForm] string? nationality,
            [FromForm] string? website,
            [FromForm] bool? isActive,
            IFormFile? avatar)
        {
            var foundAuthor = await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorId == id && !a.IsDeleted);

            if (foundAuthor is null)
            {
                return NotFound($"Cannot find Author with id {id}");
            }

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return BadRequest("FirstName and LastName are required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Email is required.");
            }

            foundAuthor.FirstName = firstName;
            foundAuthor.LastName = lastName;
            foundAuthor.DateOfBirth = dateOfBirth;
            foundAuthor.Email = email;
            foundAuthor.Biography = biography;
            foundAuthor.Nationality = nationality;
            foundAuthor.Website = website;

            if (isActive.HasValue)
            {
                foundAuthor.IsActive = isActive.Value;
            }

            _context.Authors.Update(foundAuthor);
            await _context.SaveChangesAsync();

            return Ok(foundAuthor);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var author = await _context.Authors
                .FirstOrDefaultAsync(a => a.AuthorId == id && !a.IsDeleted);

            if (author == null)
            {
                return NotFound($"Cannot find Author with id {id}");
            }

            author.IsDeleted = true;
            author.IsActive = false;

            _context.Authors.Update(author);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}