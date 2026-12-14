using TaskFlow.Aplication.DTOs.Tasks;

namespace TaskFlow.Aplication.Interfaces;

public interface ITaskService
{
    Task<TaskResponseDTO> CreateAsync(CreateTaskDTO dto);

    Task<IEnumerable<TaskResponseDTO>> GetAllAsync();

    Task<TaskResponseDTO?> GetByIdAsync(int id);

    Task<TaskResponseDTO?> UpdateAsync(int id, UpdateTaskDTO dto);

    Task<bool> DeleteAsync(int id);

    Task<TaskResponseDTO?> SetCompletedAsync(int id);
}