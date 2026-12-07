using TaskPlannerMiniServices.DTOs.Tasks;

namespace TaskPlannerMini.Models
{
    public class TasksIndexViewModel
    {
        public List<TaskListDto> Tasks { get; set; } = new();
    }
}
