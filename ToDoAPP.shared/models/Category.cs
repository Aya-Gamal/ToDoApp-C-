using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoAPP.shared.services.CategoryServices;

namespace ToDoAPP.shared.models
{
    public record CategoryDto (string Name, string Description = "", bool IsActive = true);
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public bool IsActive { get; private set; } = true;

        public List<ToDoItem> Items { get; private set; }

        private readonly List<string> forbidenCategory = ["Sex", "Not", "Class"];


        private Category()
        {

        }
        public Category (CategoryDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name) || forbidenCategory.IndexOf(dto.Name) >= 0)
            {
                throw new ArgumentException("Category Name is Invalild");
            } 
            Name = dto.Name;
            IsActive = dto.IsActive;
            Description = dto.Description;
        }

        public void Update(CategoryDto dto) {
            Name = dto.Name;
            IsActive = dto.IsActive;
            Description = dto.Description;
        }

        public CategoryReadModal ToReadModal ()
        {
            return new CategoryReadModal()
            {
                Id = Id,
                Name = Name,
                IsActive = IsActive
            };
        }
    }
}
