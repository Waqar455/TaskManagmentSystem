using Microsoft.EntityFrameworkCore;
using TaskManagmentSystem.Components;
using TaskManagmentSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<TaskDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Ensure database is created and seeded on startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<TaskDbContext>();
    context.Database.Migrate();

    if (!context.Employees.Any())
    {
        var emp1 = new TaskManagmentSystem.Models.Employee { Name = "Alice Johnson", Email = "alice@company.com", Department = "Engineering" };
        var emp2 = new TaskManagmentSystem.Models.Employee { Name = "Bob Smith", Email = "bob@company.com", Department = "Design" };
        var emp3 = new TaskManagmentSystem.Models.Employee { Name = "Charlie Davis", Email = "charlie@company.com", Department = "Product" };

        context.Employees.AddRange(emp1, emp2, emp3);
        context.SaveChanges();

        var tasks = new List<TaskManagmentSystem.Models.TaskItem>
        {
            new TaskManagmentSystem.Models.TaskItem
            {
                Title = "Design Database Schema",
                Description = "Create SQLite schema and setup relationships.",
                AssignedEmployeeId = emp1.Id,
                CreatedDate = DateTime.Now.AddDays(-5),
                DueDate = DateTime.Now.AddDays(2),
                Status = TaskManagmentSystem.Models.TaskItemStatus.InProgress
            },
            new TaskManagmentSystem.Models.TaskItem
            {
                Title = "Create UI Mockups",
                Description = "Draft screens for Dashboard, Tasks, and Employee list.",
                AssignedEmployeeId = emp2.Id,
                CreatedDate = DateTime.Now.AddDays(-4),
                DueDate = DateTime.Now.AddDays(-1),
                Status = TaskManagmentSystem.Models.TaskItemStatus.Delayed,
                DelayReason = "Waiting for assets and logo from client.",
                DelayDurationDays = 3
            },
            new TaskManagmentSystem.Models.TaskItem
            {
                Title = "Implement Auth flow",
                Description = "Set up role permissions and OAuth authentication.",
                AssignedEmployeeId = emp3.Id,
                CreatedDate = DateTime.Now.AddDays(-2),
                DueDate = DateTime.Now.AddDays(5),
                Status = TaskManagmentSystem.Models.TaskItemStatus.Todo
            }
        };

        context.Tasks.AddRange(tasks);
        context.SaveChanges();
    }
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
