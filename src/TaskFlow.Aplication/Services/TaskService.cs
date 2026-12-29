using System.Threading.Tasks.Dataflow;
using TaskFlow.Aplication.DTOs.Tasks;
using TaskFlow.Aplication.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Aplication.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<TaskResponseDTO> CreateAsync(CreateTaskDTO dto, int userId)
    {
        var task = new TaskItem(
            dto.Title,
            dto.Description
        );

        task.AssignToUser(userId);

        await _taskRepository.AddAsync(task);

        return MapToResponse(task);
    }

    public async Task<IEnumerable<TaskResponseDTO>> GetAllAsync(int userId)
    {
        var tasks = await _taskRepository.GetAllAsync(userId);

        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponseDTO?> GetByIdAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id, userId);

        return task is null ? null : MapToResponse(task);
    }

    public async Task<TaskResponseDTO?> UpdateAsync(
        int id,
        UpdateTaskDTO dto,
        int userId
    )
    {
        var task = await _taskRepository.GetByIdAsync(id, userId);

        if (task is null) return null;

        task.Update(dto.Title, dto.Description);

        await _taskRepository.UpdateAsync(task);

        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id, userId);

        if (task is null) return false;

        await _taskRepository.DeleteAsync(task);

        return true;
    }

    public async Task<TaskResponseDTO?> SetCompletedAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id, userId);

        if (task is null) return null;

        task.Complete();

        await _taskRepository.UpdateAsync(task);

        return MapToResponse(task);
    }

    private static TaskResponseDTO MapToResponse(TaskItem task)
    {
        return new TaskResponseDTO
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}