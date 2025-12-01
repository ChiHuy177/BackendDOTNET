using Lab_4.Data;
using Lab_4.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = "ManageActiveCategories")]
    public class CategoriesController : ControllerBase
    {
        private readonly LibraryDataContext _context;

        public CategoriesController(LibraryDataContext context)
        {
            _context = context;
        }

        // GET /api/categories?isActive=true&search=abc
        [HttpGet]
        public async Task<IActionResult> GetAll(bool? isActive, string? search)
        {
            var query = _context.Categories.Where(c => !c.IsDeleted);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(c => c.Name.Contains(search));

            var list = await query
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/categories/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null || category.IsDeleted)
                return NotFound();

            return Ok(category);
        }

        // POST /api/categories
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category model)
        {
            model.CreatedDate = DateTime.UtcNow;
            model.IsActive = true;
            model.IsDeleted = false;

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }


        // PUT /api/categories/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category model)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null || category.IsDeleted)
                return NotFound();

            category.Name = model.Name;
            category.Description = model.Description;
            category.Avatar = model.Avatar;
            category.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(category);
        }

        // PATCH /api/categories/{id}/toggle
        [HttpPatch("{id}/toggle")]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null || category.IsDeleted)
                return NotFound();

            category.IsActive = !category.IsActive;
            category.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = $"Category '{category.Name}' is now {(category.IsActive ? "Active" : "Inactive")}.",
                category
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            category.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Ok("Category deleted (soft delete).");
        }
    }
}
