using Microsoft.AspNetCore.Http.HttpResults;
using ThaiBevAssignment.Application.Common.Models;
using ThaiBevAssignment.Application.TodoItems.Queries.GetTodoItemsWithPagination;

namespace ThaiBevAssignment.WebAPI.Endpoints;

public class TodoItems : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetTodoItemsWithPagination);
        
    }

    public async Task<Ok<string>> GetTodoItemsWithPagination(ISender sender, [AsParameters] GetTodoItemsWithPaginationQuery query)
    {
        var result = await sender.Send(query);

        return TypedResults.Ok(result);
    }
    
}
