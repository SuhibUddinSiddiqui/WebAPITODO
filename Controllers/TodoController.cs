using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using TodoBackend.Model;
using TodoBackend.Repositories;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoRepository _repository;

    public TodoController()
    {
        _repository = new TodoRepository();
        _repository.InitializeDatabase(); // Create table if not exists
    }

    // GET: api/Todo
    [HttpGet]
    public ActionResult<List<TodoItem>> GetAll()
    {
        try
        {
            var todos = _repository.GetAll();
            return Ok(todos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }

    // GET: api/Todo/5
    [HttpGet("{id}")]
    public ActionResult<TodoItem> GetById(int id)
    {
        try
        {
            var todo = _repository.GetById(id);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }

    // POST: api/Todo
    [HttpPost]
    public ActionResult<TodoItem> Create([FromBody] TodoItem todo)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(todo.Title) || todo.Title.Length < 10)
            {
                return BadRequest("Task must be longer than 10 characters");
            }

            var createdTodo = _repository.Create(todo);
            return CreatedAtAction(nameof(GetById), new { id = createdTodo.Id }, createdTodo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }

    // PUT: api/Todo/5
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] TodoItem todo)
    {
        try
        {
            if (id != todo.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return NotFound();
            }

            _repository.Update(todo);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }

    // DELETE: api/Todo/5
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var existing = _repository.GetById(id);
            if (existing == null)
            {
                return NotFound();
            }

            _repository.Delete(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error: {ex.Message}");
        }
    }
}