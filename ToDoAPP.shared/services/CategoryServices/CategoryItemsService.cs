using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoAPP.shared.Data;
using ToDoAPP.shared.models;

namespace ToDoAPP.shared.services
{
    public interface ITodoListService
    {
        List<ToDoItem> GetAll();
        List<ToDoItem> GetALL(int categoryId);
        ToDoItem? GetById(int categoryId, int id);
        ToDoItem Add(ToDoItemDto item);
        ToDoItem? Update(int id, ToDoItemDto item);
        bool UpdateStatus(int id, ToDoItemStatus status);
    }
    public partial class CategoryService : ITodoListService
    {
  
        public ToDoItem Add(ToDoItemDto item)
        {
            var toDoItem = new ToDoItem(item);
            var newToDoItem = _context.ToDoItems.Add(toDoItem);
            _context.SaveChanges();
            return newToDoItem.Entity;
        }

        public List<ToDoItem> GetAll()
        {
            return _context.ToDoItems.ToList();
        }

        public List<ToDoItem> GetALL(int categoryId)
        {
            return _context.ToDoItems
                .Where(i => i.CategoryId == categoryId).ToList();
        }

        public ToDoItem? GetById(int categoryId, int id)
        {
            return _context.ToDoItems
                .FirstOrDefault(i => i.CategoryId == categoryId && i.Id == id);
        }

        public ToDoItem? Update(int id, ToDoItemDto item)
        {
            var current = _context.ToDoItems
                .FirstOrDefault(i => i.Id == id);
             current.Update(item);
            _context.SaveChanges();
            return current;
        }

        public bool UpdateStatus(int id, ToDoItemStatus status)
        {
            var current = _context.ToDoItems
                .FirstOrDefault(i => i.Id == id);
            current.ChangeStatus(status);
            _context.SaveChanges();
            return _context.SaveChanges() > 0;
        }
    }
}
