using TaskPlannerMiniData.Enums;

namespace TaskPlannerMiniServices.DTOs.Tasks
{
    public class TaskListDto
    {
        public int TaskId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatuss Status { get; set; }
    }
}