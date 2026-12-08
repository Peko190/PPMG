using AutoMapper;
using TaskPlannerMini.Models;
using TaskPlannerMiniServices.DTOs.Tasks;

namespace TaskPlannerMini.Mappings
{
    public class WebProfile : Profile
    {
        public WebProfile()
        {
            CreateMap<TasksCreateDto, TasksCreateViewModel>()
                .ReverseMap();
        }
    }
}