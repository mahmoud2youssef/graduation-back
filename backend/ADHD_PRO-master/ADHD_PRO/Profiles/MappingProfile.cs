// Profiles/MappingProfile.cs
using AutoMapper;
using ADHD_PRO.Api.DTOs;
using ADHD_PRO.Api.Models;
using Task = ADHD_PRO.Api.Models.Task;

namespace ADHD_PRO.Api.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<RegisterDto, User>();
            
            // User mapping
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.HasChildProfile, opt => opt.MapFrom(src => src.Children.Any()))
                .ForMember(dest => dest.ChildId, opt => opt.MapFrom(src => src.Children.FirstOrDefault() != null ? src.Children.FirstOrDefault()!.Id : (int?)null))
                .ForMember(dest => dest.ChildName, opt => opt.MapFrom(src => src.Children.FirstOrDefault() != null ? src.Children.FirstOrDefault()!.Name : null));
            
            CreateMap<AddChildDto, Child>();
            CreateMap<Child, ChildDto>();
            CreateMap<UpdateChildDto, Child>().ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));
            
            // Task mappings with new fields
            CreateMap<CreateTaskDto, Task>();
            CreateMap<Task, TaskDto>()
                .ConstructUsing(t => new TaskDto(
                    t.Id,
                    t.ChildId,
                    t.Title,
                    t.Description,
                    t.DueDate,
                    t.Priority,
                    t.Status,
                    t.Type,
                    t.ProofImageUrl,
                    t.AiResponse,
                    t.RobotAction,
                    t.CreatedAt,
                    t.CompletedAt,
                    t.TaskSteps.Select(s => new TaskStepDto(
                        s.Id, 
                        s.StepNumber, 
                        s.Description, 
                        s.Status, 
                        s.DurationSeconds
                    )).ToList()
                ));
            
            CreateMap<CreateInteractionDto, Interaction>();
            CreateMap<Report, ReportDto>();
        }
    }
}