using _29_FormatresponsesDemo.Models;

namespace _29_FormatresponsesDemo.Data
{
    public class TodoItemStore
    {
        private readonly List<TodoItem> _todoItems = new()
        {
            new TodoItem { Id = 1, Name = "Learn ASP.NET Core", IsComplete = false },
            new TodoItem { Id = 2, Name = "Build Web API", IsComplete = true },
            new TodoItem { Id = 3, Name = "Deploy to Azure", IsComplete = false }
        };

        public List<TodoItem> GetList() => _todoItems;
        public TodoItem? GetById(long id) => _todoItems.FirstOrDefault(t => t.Id == id);
    }
}
