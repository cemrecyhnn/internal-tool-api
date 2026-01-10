using InternalToolApi.Data;
using InternalToolApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core + SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=internaltool.db"));

var app = builder.Build();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Health check
app.MapGet("/", () => "Internal Tool API is running");

// Employee endpoints
app.MapGet("/api/employees", async (AppDbContext db) =>
    await db.Employees.ToListAsync());

app.MapPost("/api/employees", async (Employee employee, AppDbContext db) =>
{
    db.Employees.Add(employee);
    await db.SaveChangesAsync();
    return Results.Created($"/api/employees/{employee.Id}", employee);
});

app.MapDelete("/api/employees/{id:int}", async (int id, AppDbContext db) =>
{
    var employee = await db.Employees.FindAsync(id);
    if (employee == null) return Results.NotFound();

    db.Employees.Remove(employee);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();
