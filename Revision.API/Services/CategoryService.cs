using Microsoft.EntityFrameworkCore;
using Revision.API.Data;
using Revision.API.DTOs;
using Revision.API.Helpers;
using Revision.API.Interfaces;
using Revision.API.Models;

namespace Revision.API.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext db)
        {
            _context = db;
        }

        public async Task<IEnumerable<ResponseCategoryDto>> GetAll()
        {
            return await _context.Categories
                .Include(c => c.Products)
                .Select(c => MappingEntities.MapCategoryToCategoryDto(c))
                .ToListAsync();
        }

        public async Task<ResponseCategoryDto> GetById(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null)
                throw new Exception("Category not found");

            return MappingEntities.MapCategoryToCategoryDto(category);
        }

        public async Task Add(AddCategoryDto dto)
        {
            // Prevent duplicate category names
            bool nameExists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name);

            if (nameExists)
                throw new Exception("A category with this name already exists");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task Update(int id, UpdateCategoryDto dto)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null)
                throw new Exception("Category not found");

            // Prevent renaming to an existing category name (excluding itself)
            bool nameExists = await _context.Categories
                .AnyAsync(c => c.Name == dto.Name && c.Id != id && !c.IsDeleted);

            if (nameExists)
                throw new Exception("A category with this name already exists");

            category.Name = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (category == null)
                throw new Exception("Category not found");

            category.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
    }
}