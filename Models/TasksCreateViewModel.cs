using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskPlannerMini.Validation.TaskValidations;
using TaskPlannerMiniData.Enums;

namespace TaskPlannerMini.Models
{
    public class TasksCreateViewModel
    {
        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Полето {0} трябва да е между {2} и {1} символа.")]
        [Display(Name = "Заглавие")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Полето {0} може да е най-много {1} символа.")]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Полето {0} е задължително.")]
        [DataType(DataType.Date)]
        [DueDateRange(5)]
        [Display(Name = "Краен срок")]
        public DateTime? DueDate { get; set; }

        [Display(Name = "Приоритет")]
        public TaskPriority Priority { get; set; }

        [Display(Name = "Статус")]
        public TaskStatuss Status { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Изберете {0}.")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Изберете {0}.")]
        [Display(Name = "Потребител")]
        public int UserId { get; set; }

        [ValidateNever]
        public List<SelectListItem> Categories { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Users { get; set; } = new();
    }
}