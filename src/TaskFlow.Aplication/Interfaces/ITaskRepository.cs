using TaskFlow.Domain.Entities;

namespace TaskFlow.Aplication.Interfaces;

public interface ITaskRepository
{
    Task AddAsync(TaskItem task);

    Task<IEnumerable<TaskItem>> GetAllAsync(int userId);

    Task<TaskItem?> GetByIdAsync(int id, int userId);

    Task UpdateAsync(TaskItem task);

    Task DeleteAsync(TaskItem task);
}