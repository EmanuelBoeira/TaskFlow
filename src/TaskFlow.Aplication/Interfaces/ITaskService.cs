using TaskFlow.Aplication.DTOs.Tasks;

namespace TaskFlow.Aplication.Interfaces;

public interface ITaskService
{
    Task<TaskResponseDTO> CreateAsync(CreateTaskDTO dto, int userId);

    Task<IEnumerable<TaskResponseDTO>> GetAllAsync(int userId);

    Task<TaskResponseDTO?> GetByIdAsync(int id, int userId);

    Task<TaskResponseDTO?> UpdateAsync(int id, UpdateTaskDTO dto, int userId);

    Task<bool> DeleteAsync(int id, int userId);

    Task<TaskResponseDTO?> SetCompletedAsync(int id, int userId);
}