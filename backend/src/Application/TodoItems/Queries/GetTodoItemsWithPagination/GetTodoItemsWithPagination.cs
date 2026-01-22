using ThaiBevAssignment.Application.Common.Interfaces;

namespace ThaiBevAssignment.Application.TodoItems.Queries.GetTodoItemsWithPagination;

public record GetTodoItemsWithPaginationQuery : IRequest<string>
{
    public int ListId { get; init; }
}

public class GetTodoItemsWithPaginationQueryHandler : IRequestHandler<GetTodoItemsWithPaginationQuery, string>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetTodoItemsWithPaginationQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<string> Handle(GetTodoItemsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        string Hello = "Hello world";
        return await Task.FromResult(Hello);
    }
}
