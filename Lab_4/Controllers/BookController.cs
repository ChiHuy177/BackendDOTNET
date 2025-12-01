using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Lab_4.Models;
using Lab_4.Data;
using Microsoft.AspNetCore.Authorization;

namespace Lab_4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryDataContext _context;
        private readonly IWebHostEnvironment _env;

        public BooksController(LibraryDataContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: api/books?search=abc&categoryId=1&page=1&pageSize=5
        [HttpGet]
        public async Task<IActionResult> GetAll(string? search, int? categoryId, int? authorId, int page = 1, int pageSize = 10)
        {
            var query = _context.Books.Where(b => !b.IsDeleted);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(b => b.Title.Contains(search));

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId);

            if (authorId.HasValue)
                query = query.Where(b => b.AuthorId == authorId);

            var total = await query.CountAsync();
            var data = await query
                .OrderByDescending(b => b.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new { total, data });
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null || book.IsDeleted) return NotFound();
            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        [Authorize(Policy = "VerifiedEmailOnly")]
        public async Task<IActionResult> Create(Book model)
        {
            model.Avatar = "/";
            model.Pdf = "/";
            _context.Books.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // PUT: api/books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Book model, IFormFile? avatarFile, IFormFile? pdfFile)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null || book.IsDeleted) return NotFound();

            book.Title = model.Title;
            book.Description = model.Description;
            book.BookCode = model.BookCode;
            book.Publisher = model.Publisher;
            book.PublishedYear = model.PublishedYear;
            book.CategoryId = model.CategoryId;
            book.AuthorId = model.AuthorId;
            book.TotalCopies = model.TotalCopies;
            book.AvailableCopies = model.AvailableCopies;

            if (avatarFile != null)
            {
                var filePath = Path.Combine(_env.WebRootPath, "uploads", avatarFile.FileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                using var stream = new FileStream(filePath, FileMode.Create);
                await avatarFile.CopyToAsync(stream);
                book.Avatar = "/uploads/" + avatarFile.FileName;
            }

            if (pdfFile != null)
            {
                var filePath = Path.Combine(_env.WebRootPath, "uploads", pdfFile.FileName);
                Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
                using var stream = new FileStream(filePath, FileMode.Create);
                await pdfFile.CopyToAsync(stream);
                book.Pdf = "/uploads/" + pdfFile.FileName;
            }

            await _context.SaveChangesAsync();
            return Ok(book);
        }

        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            book.IsDeleted = true;
            await _context.SaveChangesAsync();
            return Ok("Book deleted successfully (soft delete).");
        }
        //exercise 10
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeletedBooks()
        {
            var books = await _context.Books
                .Where(b => b.IsDeleted)
                .OrderByDescending(b => b.CreatedDate)
                .ToListAsync();

            return Ok(books);
        }

        // PATCH /api/books/{id}/restore
        [HttpPatch("{id}/restore")]
        public async Task<IActionResult> RestoreBook(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound("Book not found.");

            if (!book.IsDeleted)
                return BadRequest("Book is already active.");

            book.IsDeleted = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Book '{book.Title}' has been restored.", book });
        }

        // DELETE /api/books/{id}/hard
        [HttpDelete("{id}/hard")]
        public async Task<IActionResult> HardDelete(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
                return NotFound("Book not found.");

            // Xóa file PDF và ảnh nếu có
            if (!string.IsNullOrEmpty(book.Avatar))
            {
                var avatarPath = Path.Combine(_env.WebRootPath, book.Avatar.TrimStart('/').Replace("/", "\\"));
                if (System.IO.File.Exists(avatarPath))
                    System.IO.File.Delete(avatarPath);
            }

            if (!string.IsNullOrEmpty(book.Pdf))
            {
                var pdfPath = Path.Combine(_env.WebRootPath, book.Pdf.TrimStart('/').Replace("/", "\\"));
                if (System.IO.File.Exists(pdfPath))
                    System.IO.File.Delete(pdfPath);
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Book '{book.Title}' has been permanently deleted." });
        }
    }
}
