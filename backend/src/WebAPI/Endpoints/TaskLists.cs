
using Microsoft.AspNetCore.Http.HttpResults;
using ThaiBevAssignment.Application.TaskLists.Commands.UpdateTaskLists;
using ThaiBevAssignment.Application.TaskLists.Queries.GetTaskLists;

namespace ThaiBevAssignment.WebAPI.Endpoints;

public class TaskLists : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.MapGet(GetTaskLists);
        groupBuilder.MapPost(UpdateTaskLists);
    }

    public async Task<Ok<List<GetTaskListDto>>> GetTaskLists(ISender sender, [AsParameters] GetTaskListsQuery query)
    {
        var result = await sender.Send(query);

        return TypedResults.Ok(result);
    }

    public static async Task<Results<NoContent, BadRequest<string[]>>> UpdateTaskLists(ISender sender, UpdateTaskListsCommand command)
    {
        var result = await sender.Send(command);

        if (result.Succeeded)
            return TypedResults.NoContent();

        return TypedResults.BadRequest(result.Errors);
    }


}
