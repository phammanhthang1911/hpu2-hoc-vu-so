using Business.Services;
using Business.Services.Course;
using Business.Services.Lesson;
using Business.Services.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Business.Repositories;
using Models;
using Models.Entities;
using Repository.Implementation;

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
        services.AddScoped<CourseGetListService>();
        services.AddScoped<CourseGetPublicService>();
        services.AddScoped<CourseGetDetailService>();
        services.AddScoped<CourseCreateService>();
        services.AddScoped<CourseUpdateService>();
        services.AddScoped<CourseDeleteService>();
        services.AddScoped<CourseSubmitService>();
        services.AddScoped<CourseApproveService>();
        services.AddScoped<CourseRejectService>();
        services.AddScoped<LessonCreateService>();
        services.AddScoped<LessonUpdateService>();
        services.AddScoped<LessonDeleteService>();
        services.AddScoped<UserGetListService>();
        services.AddScoped<UserCreateLecturerService>();
        services.AddScoped<UserLockService>();

        return services;
    }

    public static async Task SeedAsync(AppDbContext db)
    {
       
    }
}
