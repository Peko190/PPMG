using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskPlannerMini.Models;
using TaskPlannerMiniServices.Contracts;
using TaskPlannerMiniServices.DTOs.Tasks;

namespace TaskPlannerMini.Controllers
{
    public class TasksController : Controller
    {
        private readonly ITaskService _taskService;
        private readonly IMapper _mapper;

        public TasksController(ITaskService taskService, IMapper mapper)
        {
            _taskService = taskService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var model = new TasksIndexViewModel
            {
                Tasks = await _taskService.GetAll()
            };

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var model = new TasksCreateViewModel
            {
                DueDate = DateTime.Today
            };

            await FillLists(model);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(TasksCreateViewModel model)
        {
            if (ModelState.IsValid && await _taskService.TaskExists(model.Title.Trim(), model.UserId))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Този потребител вече има задача със същото заглавие.");
            }

            if (!ModelState.IsValid)
            {
                await FillLists(model);

                return View(model);
            }

            var dto = _mapper.Map<TasksCreateDto>(model);
            dto.Title = dto.Title.Trim();

            await _taskService.Create(dto);

            return RedirectToAction(nameof(Index));
        }

        private async Task FillLists(TasksCreateViewModel model)
        {
            var categories = await _taskService.GetCategories();
            var users = await _taskService.GetUsers();

            model.Categories = categories
                .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
                .ToList();

            model.Users = users
                .Select(u => new SelectListItem(u.Name, u.Id.ToString()))
                .ToList();
        }
    }
}