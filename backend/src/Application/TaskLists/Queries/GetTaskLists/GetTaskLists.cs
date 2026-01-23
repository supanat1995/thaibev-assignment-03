
using ThaiBevAssignment.Application.Common.Interfaces;

namespace ThaiBevAssignment.Application.TaskLists.Queries.GetTaskLists;

public record GetTaskListsQuery : IRequest<List<GetTaskListDto>>{}

public class GetTaskListsQueryHandler : IRequestHandler<GetTaskListsQuery, List<GetTaskListDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    public GetTaskListsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    public async Task<List<GetTaskListDto>> Handle(GetTaskListsQuery request, CancellationToken cancellationToken)
    {
        var taskLists = await _context.TaskLists
            .AsNoTracking()
            .Include(x => x.TaskStatus)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<GetTaskListDto>>(taskLists);


    }
}