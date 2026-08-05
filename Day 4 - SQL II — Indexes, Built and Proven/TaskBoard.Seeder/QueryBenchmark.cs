using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.Models;

namespace TaskBoard.Seeder;

public static class QueryBenchmark
{
    public static async Task RunAsync(TaskBoardContext context, int? assignedUserId)
    {

        IQueryable<TaskItem> query = context.TaskItems.Where(t => t.AssignedUserId != 1);

        Console.WriteLine($"[INFO] Querying TaskItems where AssignedUserId not equal to = {1}...");

        var stopwatch = Stopwatch.StartNew();
        var tasks = await query.ToListAsync();
        stopwatch.Stop();

        Console.WriteLine(
            $"[INFO] Retrieved {tasks.Count:N0} rows in {stopwatch.ElapsedMilliseconds:N0} ms " +
            $"({stopwatch.Elapsed.TotalSeconds:N2}s).");
    }
}
