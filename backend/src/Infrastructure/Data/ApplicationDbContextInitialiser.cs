using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ThaiBevAssignment.Domain.Entities;

namespace ThaiBevAssignment.Infrastructure.Data;

public static class InitialiserExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
        await initialiser.SeedAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;

    public ApplicationDbContextInitialiser(
        ILogger<ApplicationDbContextInitialiser> logger,
        ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.Database.EnsureCreatedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        try
        {
            if ( !_context.TaskListStatuses.Any())
            {
                _context.TaskListStatuses.AddRange(
                    new TaskListStatus { TaskStatusId = 1, TaskStatusDes = "รออนุมัติ" },
                    new TaskListStatus { TaskStatusId = 2, TaskStatusDes = "อนุมัติ" },
                    new TaskListStatus { TaskStatusId = 3, TaskStatusDes = "ไม่อนุมัติ" }
                );

                await _context.SaveChangesAsync();
            }

            if ( !_context.TaskLists.Any())
            {
                var tasks = new List<TaskList>
                {
                    new TaskList { TaskName = "รายการที่ 1",  Reason = "xxxxx", TaskStatusId = 1 },
                    new TaskList { TaskName = "รายการที่ 2",  Reason = "xxxxx", TaskStatusId = 2 },
                    new TaskList { TaskName = "รายการที่ 3",  Reason = "xxxxx", TaskStatusId = 3 },
                    new TaskList { TaskName = "รายการที่ 4",  Reason = "xxxxx", TaskStatusId = 1 },
                    new TaskList { TaskName = "รายการที่ 5",  Reason = "xxxxx", TaskStatusId = 2 },
                    new TaskList { TaskName = "รายการที่ 6",  Reason = "xxxxx", TaskStatusId = 3 },
                    new TaskList { TaskName = "รายการที่ 7",  Reason = "xxxxx", TaskStatusId = 1 },
                    new TaskList { TaskName = "รายการที่ 8",  Reason = "xxxxx", TaskStatusId = 1 },
                    new TaskList { TaskName = "รายการที่ 9",  Reason = "xxxxx", TaskStatusId = 1 },
                    new TaskList { TaskName = "รายการที่ 10", Reason = "xxxxx", TaskStatusId = 1 },
                };

                _context.TaskLists.AddRange(tasks);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }
}
