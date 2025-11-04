using System;

using Microsoft.AspNetCore.Mvc;
using SmartTaskTracker.Core.Entities;
using SmartTaskTracker.Core.Interfaces;

namespace SmartTaskTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly IRepository<TaskItem> _repository;

        public TaskController(IRepository<TaskItem> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks() => Ok(await _repository.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return NotFound();
            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> AddTask(TaskItem task)
        {
            await _repository.AddAsync(task);
            return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskItem updated)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Title = updated.Title;
            existing.Description = updated.Description;
            existing.Status = updated.Status;
            existing.Priority = updated.Priority;

            await _repository.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            await _repository.DeleteAsync(id);
            return NoContent();
        }
    }
}


