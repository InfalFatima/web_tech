using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Model;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoItemsController : ControllerBase
    {
        private static readonly List<TodoItem> _todoItems = new()
        {
            new TodoItem
            {
                Id=1,
                Name="Learn .NET Core",
                IsComplete=true,
                Secret="Shh!"
            },
            new TodoItem
            {
                Id=2,
                Name="Build Web App",
                IsComplete=false,
                Secret="Secret-2"
            }






        };
        private static long _nextId = 3;
        [HttpGet]
        public ActionResult<List<TodoItem>> GetTodoItems()
        {
            return _todoItems;
        }


        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetTodoItems(long id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);

            if (todoItem == null)
            {
                return NotFound();
            }
            return todoItem;
        }


        [HttpPost]
        public void PostTodoItems(TodoItem todoItem)
        {
            todoItem.Id = _nextId++;

            _todoItems.Add(todoItem);

        }

        [HttpDelete("{id}")]
        public void DeleteTodoItem(long id)
        {
            var todoItem = _todoItems.FirstOrDefault(t => t.Id == id);
            _todoItems.Remove(todoItem);
        }

        [HttpPut("{id}")]

        public IActionResult PutTodoItem(long id, TodoItem todoItem)
        {
            if(id!=todoItem.Id)
            {
                return BadRequest();
            }
            var newItem = _todoItems.FirstOrDefault(t => t.Id == id);
            newItem.Name = todoItem.Name;
            newItem.IsComplete = todoItem.IsComplete;

            return NoContent();
        }
    }

}
