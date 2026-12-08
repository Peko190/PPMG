using Microsoft.EntityFrameworkCore;
using TaskPlannerMiniData;
using TaskPlannerMiniData.Entities;
using TaskPlannerMiniServices.Contracts;
using TaskPlannerMiniServices.DTOs.Tasks;

namespace TaskPlannerMiniServices
{
    public class TaskService : ITaskService
    {
        private readonly TaskPlannerDbContext _db;

        public TaskService(TaskPlannerDbContext context)
        {
            _db = context;
        }

        public Task<List<TaskListDto>> GetAll()
        {
            return _db.Tasks
                .OrderBy(t => t.DueDate)
                .Select(t => new TaskListDto
                {
                    TaskId = t.Id,
                    Title = t.Title,
                    CategoryName = t.Category.Name,
                    UserName = t.User.Name,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status
                })
                .ToListAsync();
        }

        public Task<List<Category>> GetCategories()
        {
            return _db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public Task<List<User>> GetUsers()
        {
            return _db.Users
                .OrderBy(u => u.Name)
                .ToListAsync();
        }

        public Task<bool> TaskExists(string title, int userId)
        {
            return _db.Tasks.AnyAsync(t => t.UserId == userId && t.Title == title);
        }

        public async Task Create(TasksCreateDto dto)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Priority = dto.Priority,
                Status = dto.Status,
                CategoryId = dto.CategoryId,
                UserId = dto.UserId
            };

            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
        }
    }
}