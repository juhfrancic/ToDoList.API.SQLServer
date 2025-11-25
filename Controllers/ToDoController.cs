using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDo.API.Data;
using ToDo.API.Models;

namespace ToDo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private AppDbContext _context = new AppDbContext();

        [HttpGet]
        public List<ToDoModel> GetTodos()
        {
            return _context.Todos.ToList();
        }

        [HttpPost]
        public ActionResult AddTodo([FromBody] ToDoModel todo)
        {
            _context.Todos.Add(todo);
            _context.SaveChanges();

            return Created();
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteTodo(Guid id)  //com o ActionResult ele tem um controle maior dos erros
        {
            var todo = _context.Todos.FirstOrDefault(t => t.Id == id);

            if (todo is null)
            {
                return NotFound();
            }
            _context.Todos.Remove(todo);
            _context.SaveChanges();

            return NoContent();  //Delete sempre com NoContent
        }

        [HttpPut("{id}")]
        public ActionResult<ToDoModel> UpdateTodo(Guid id)
        {
            var todo = _context.Todos.FirstOrDefault(t => t.Id == id);

            if (todo is null)
            {
                return NotFound();
            }

            todo.IsCompleted = !todo.IsCompleted;
            _context.SaveChanges();

            return todo;
        }

        [HttpGet("{id}")]
        public ActionResult<ToDoModel> GetWithId(Guid id)
        {
            var todoEncontrado = _context.Todos.FirstOrDefault(t => t.Id == id);

            if ( todoEncontrado is null)
            {
                return NotFound();
            }

            return todoEncontrado;
        }
    }
}
