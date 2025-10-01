using Microsoft.AspNetCore.Mvc;
using tasks_manager.Context;
using tasks_manager.Models;

using Task = tasks_manager.Models.Task;

namespace tasks_manager.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly OrganizatorContext _context;

        public TaskController(OrganizatorContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var task = _context.Tasks.Find(id);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var tasks = _context.Tasks.ToList();

            if (tasks == null || tasks.Count == 0)
                return NotFound("No tasks found.");

            return Ok(tasks);
        }

        [HttpGet("GetByTitle")]
        public IActionResult GetByTitle(string title)
        {
            var task = _context.Tasks.Where(t => !string.IsNullOrEmpty(t.Title) && t.Title.Contains(title)).ToList();

            if (task == null || task.Count == 0)
                return NotFound("No tasks found with the given title.");

            return Ok(task);
        }

        [HttpGet("GetByData")]
        public IActionResult GetByData(DateTime data)
        {
            var task = _context.Tasks.Where(t => t.Data.Date == data.Date);

            if (task == null || !task.Any())
                return NotFound("No tasks found for the given date.");

            return Ok(task);
        }

        [HttpGet("GetByStatus")]
        public IActionResult GetByStatus(EnumStatusTasks status)
        {
            var task = _context.Tasks.Where(t => t.Status == status);

            if (task == null || !task.Any())
                return NotFound("No tasks found with the given status.");
        
            return Ok(task);
        }

        [HttpPost]
        public IActionResult Create(Task task)
        {
            if (task.Data == DateTime.MinValue)
                return BadRequest(new { Erro = "The data can not be empty" });

            _context.Add(task);
            _context.SaveChanges();
          
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Task task)
        {
            var bdTask = _context.Tasks.Find(id);

            if (bdTask == null)
                return NotFound();

            if (task.Data == DateTime.MinValue)
                return BadRequest(new { Error = "The task data can not be empty" });

            bdTask.Title = task.Title;
            bdTask.Description = task.Description;
            bdTask.Data = task.Data;
            bdTask.Status = task.Status;

            _context.SaveChanges();

            return Ok(bdTask);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var bdTask = _context.Tasks.Find(id);

            if (bdTask == null)
                return NotFound();

            _context.Tasks.Remove(bdTask);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
