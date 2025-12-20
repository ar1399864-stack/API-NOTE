using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTOs;
using project.MODELS;
using project.Controllers;

using System.Linq;
using System.Threading.Tasks;
using project.Data;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ToDoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(To_Do todo)
        {
            _context.To_dos.Add(todo);
            _context.SaveChanges();
            return Ok(todo);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_context.To_dos.ToList());
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, To_Do updatedTodo)
        {
            var todo = _context.To_dos.FirstOrDefault(t => t.ID == id);
            if (todo == null)
                return NotFound("ToDo not found");

            todo.Title = updatedTodo.Title;
            todo.Field = updatedTodo.Field;
            todo.Name = updatedTodo.Name;
            todo.Description = updatedTodo.Description;
            todo.DateTime = updatedTodo.DateTime;
            todo.progress = updatedTodo.progress;

            _context.SaveChanges();
            return Ok(todo);
        }

    
        [HttpPut("async/{id}")]
        public async Task<IActionResult> UpdateTask(int id, To_Do updatedTodo)
        {
            if (id != updatedTodo.ID)
            {
                return BadRequest("ID mismatch.");
            }

            var todo = await _context.To_dos.FindAsync(id);
            if (todo == null)
            {
                return NotFound("ToDo not found.");
            }

            todo.Title = updatedTodo.Title;
            todo.Field = updatedTodo.Field;
            todo.Name = updatedTodo.Name;
            todo.Description = updatedTodo.Description;
            todo.DateTime = updatedTodo.DateTime;
            todo.progress = updatedTodo.progress;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(todo);
            }
            catch (DbUpdateConcurrencyException)
            {
                return StatusCode(500, "Error updating the task. Please try again.");
            }

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProgressOnly(int id, [FromBody] UpdateProgressDto dto)
        {
            var todo = await _context.To_dos.FindAsync(id);
            if (todo == null)
                return NotFound("ToDo not found");

            todo.progress = Enum.Parse<TO_Do_Statues>(dto.progress, true);
            await _context.SaveChangesAsync();

            return Ok(todo);
        }

    }
}
