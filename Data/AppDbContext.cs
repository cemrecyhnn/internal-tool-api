using InternalToolApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InternalToolApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Employee> Employees => Set<Employee>();
}

