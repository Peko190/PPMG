using TaskPlannerMiniData.Enums;

namespace TaskPlannerMiniServices.DTOs.Tasks
{
    public class TasksCreateDto
    {
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime DueDate { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatuss Status { get; set; }

        public int CategoryId { get; set; }

        public int UserId { get; set; }
    }
}