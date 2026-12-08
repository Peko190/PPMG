using TaskPlannerMiniData.Entities;
using TaskPlannerMiniServices.DTOs.Tasks;

namespace TaskPlannerMiniServices.Contracts
{
    public interface ITaskService
    {
        Task<List<TaskListDto>> GetAll();

        Task<List<Category>> GetCategories();

        Task<List<User>> GetUsers();

        Task<bool> TaskExists(string title, int userId);

        Task Create(TasksCreateDto dto);
    }
}