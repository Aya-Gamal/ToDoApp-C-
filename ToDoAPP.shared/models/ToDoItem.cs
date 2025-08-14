using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoAPP.shared.models
{
    public record ToDoItemDto(string Title, string Description, int CategoryId,ToDoItemStatus Status = ToDoItemStatus.New);
    public class ToDoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? UpdateDate { get; set; }

        public ToDoItemStatus Status { get; set; }

        public Category Category { get; set; }
        public int CategoryId { get; set; }
        
        private ToDoItem()
        {

        }
        public ToDoItem (ToDoItemDto dto)
        {
            Title = dto.Title;
            Description = dto.Description;
            Status = dto.Status;
            CategoryId = dto.CategoryId;
             
            CreateDate = DateTime.Now;
        }

        public void Update (ToDoItemDto dto)
        {
            Title = dto.Title;
            Description = dto.Description;
            Status = dto.Status;
            CategoryId = dto.CategoryId;
            UpdateDate = DateTime.Now;
        }
        public void ChangeStatus (ToDoItemStatus status)
        {
            Status = status;
            UpdateDate = DateTime.Now;
        }

    }
}
