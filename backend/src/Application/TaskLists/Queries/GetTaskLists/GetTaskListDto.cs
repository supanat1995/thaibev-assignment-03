

using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Application.TaskLists.Queries.GetTaskLists;

public class GetTaskListDto
{
    public int TaskId { get; set; }
    public string? TaskName { get; set; }
    public string? RequestReason { get; set; }
    public int TaskStatusId { get; set; }     
    public string? TaskStatus { get; set; }

    private class Mapping : Profile
    {
        public Mapping()
        {
            CreateMap<TaskList, GetTaskListDto>()
                .ForMember(
                    dest => dest.TaskStatus,
                    opt => opt.MapFrom(src => src.TaskStatus!.TaskStatusDes)
                );
        }
    }
}
