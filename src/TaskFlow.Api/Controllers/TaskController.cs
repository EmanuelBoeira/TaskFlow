using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Aplication.DTOs.Tasks;
using TaskFlow.Aplication.Interfaces;

namespace TaskFlow.Api.Controllers;

//this atributte requires a authentication to acess any endpoint here
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    public int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var parcedUserId))
        {
            throw new UnauthorizedAccessException("Usuário não identificado!");
        }

        return parcedUserId;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDTO dto)
    {
        var userId = GetUserId();

        var task = await _taskService.CreateAsync(dto, userId);

        return CreatedAtAction(nameof(GetById), new {id = task.Id}, task);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();

        var tasks = await _taskService.GetAllAsync(userId);

        return Ok(tasks);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();

        var task = await _taskService.GetByIdAsync(id, userId);

        if (task is null) return NotFound();

        return Ok(task);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDTO dto)
    {
        var userId = GetUserId();

        var task = await _taskService.UpdateAsync(id, dto, userId);

        if (task is null) return NotFound();

        return Ok(task);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();

        var deleted = await _taskService.DeleteAsync(id, userId);

        if (!deleted) return NotFound();

        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        var userId = GetUserId();

        var task = await _taskService.SetCompletedAsync(id, userId);

        if (task is null) return NotFound();

        return Ok(task);
    }
}