using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoAPP.shared.Data;
using ToDoAPP.shared.models;
using ToDoAPP.shared.services.CategoryServices;

namespace ToDoAPP.shared.services
{
    public interface ICategoryService
    {
        List<Category> GetCategories();
        Category? GetCategory(int id);
        Category Add(CategoryDto dto);
        Category? Update(int id, CategoryDto dto);

        Category? Delete(int id);

    }
    public partial class CategoryService : ICategoryService
    {

        private readonly AppDbContext _context;

       
        public CategoryService(AppDbContext context)
        {
            _context = context;
        }
        public Category Add(CategoryDto dto)
        {
            var category = new Category(dto);
            var newCategory = _context.Categories.Add(category);
            _context.SaveChanges();
            return newCategory.Entity;
        }

   

        public List<Category> GetCategories()
        {
            return _context.Categories
                .Include(c=> c.Items)
                .ToList();
        }

        public Category? GetCategory(int id)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == id);
        }

        public Category? Update(int id, CategoryDto dto)
        {
            var current = _context.Categories.FirstOrDefault(c => c.Id == id);
            current?.Update(dto);
            _context.SaveChanges();
            return current;
        }
        public Category? Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c=> c.Id == id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return category;
        }

    }
}
