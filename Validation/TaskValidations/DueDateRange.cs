using System.ComponentModel.DataAnnotations;

namespace TaskPlannerMini.Validation.TaskValidations
{
    public class DueDateRange : ValidationAttribute
    {
        private readonly int _maxYearsAhead;

        public DueDateRange(int maxYearsAhead)
        {
            _maxYearsAhead = maxYearsAhead;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if (value is DateTime dueDate)
            {
                var today = DateTime.Today;
                var lastDate = today.AddYears(_maxYearsAhead);

                if (dueDate.Date >= today && dueDate.Date <= lastDate)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult(
                    $"Полето {validationContext.DisplayName} трябва да е между {today:dd.MM.yyyy} и {lastDate:dd.MM.yyyy}.");
            }

            return new ValidationResult(
                $"Полето {validationContext.DisplayName} не е валидна дата.");
        }
    }
}