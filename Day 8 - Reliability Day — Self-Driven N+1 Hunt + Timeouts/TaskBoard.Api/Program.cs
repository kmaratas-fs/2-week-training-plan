using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Data;
using TaskBoard.Api.Data.Repositories;
using TaskBoard.Api.Repositories;
using TaskBoard.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddScoped<QueryCountInterceptor>();

builder.Services.AddDbContext<TaskBoardContext>((sp, options) =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
           .AddInterceptors(sp.GetRequiredService<QueryCountInterceptor>())
           .LogTo(Console.WriteLine,
                  new[] { DbLoggerCategory.Database.Command.Name },
                  LogLevel.Information)
           .EnableSensitiveDataLogging());

builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
builder.Services.AddScoped<ITaskItemService, TaskItemService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// ----  Resilience: two internal services, each behind its own timed-out HttpClient ---
var internalBaseAddress = new Uri(
    builder.Configuration["InternalServices:BaseAddress"] ?? "http://localhost:5273");

var internalTimeout = TimeSpan.FromSeconds(
    builder.Configuration.GetValue<double?>("InternalServices:TimeoutSeconds") ?? 2);

// ----

builder.Services.AddHttpClient(DashboardService.TaskStatsClient, client =>
{
    client.BaseAddress = internalBaseAddress;
    client.Timeout = internalTimeout;
});

builder.Services.AddHttpClient(DashboardService.UserActivityClient, client =>
{
    client.BaseAddress = internalBaseAddress;
    client.Timeout = internalTimeout;
});

builder.Services.AddScoped<IDashboardService, DashboardService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed the database with initial data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TaskBoardContext>();
    await DbSeeder.SeedAsync(context);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
