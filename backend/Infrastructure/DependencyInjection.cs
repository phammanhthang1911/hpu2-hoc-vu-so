using Business.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Models;
using Models.Entities;
using Repository.Implementation;
using Repository.Interfaces;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAppServices(this IServiceCollection services, IConfiguration config)
    {
        var useSql = string.Equals(config["Database:Provider"], "SqlServer", StringComparison.OrdinalIgnoreCase);
        services.AddDbContext<AppDbContext>(o =>
        {
            if (useSql)
                o.UseSqlServer(config.GetConnectionString("Default"));
            else
                o.UseInMemoryDatabase(config["Database:Name"] ?? "school");
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ILessonRepository, LessonRepository>();
        services.AddScoped<AuthService>();
        services.AddScoped<CourseService>();

        return services;
    }

    public static async Task SeedAsync(AppDbContext db)
    {
       
    }
}
