using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Repositories;
using TaskManager.Infrastructure.Data;
using TaskManager.Infrastructure.Repositories;

namespace TaskManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        // Configure database context based on connection string
        if (connectionString?.Contains("Host=") == true || connectionString?.Contains("Server=") == true)
        {
            // PostgreSQL
            services.AddDbContext<TaskManagerDbContext>(options =>
                options.UseNpgsql(connectionString));
        }
        else
        {
            // SQLite (for development)
            services.AddDbContext<TaskManagerDbContext>(options =>
                options.UseSqlite(connectionString ?? "Data Source=taskmanager.db"));
        }

        // Register repositories
        services.AddScoped<ITaskRepository, TaskRepository>();

        return services;
    }
}

