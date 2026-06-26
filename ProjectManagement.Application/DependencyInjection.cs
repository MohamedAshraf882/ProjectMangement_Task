using Microsoft.Extensions.DependencyInjection;
using ProjectManagement.Application.DTOs.Auth;
using ProjectManagement.Application.DTOs.Categories;
using ProjectManagement.Application.DTOs.Projects;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;
using ProjectManagement.Application.Services;
using ProjectManagement.Application.Validators;

namespace ProjectManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ICategoryService, CategoryService>();

        services.AddScoped<IRequestValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IRequestValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IRequestValidator<CreateCategoryRequest>, CreateCategoryRequestValidator>();
        services.AddScoped<IRequestValidator<CreateProjectRequest>, CreateProjectRequestValidator>();
        services.AddScoped<IRequestValidator<UpdateProjectRequest>, UpdateProjectRequestValidator>();
        services.AddScoped<IRequestValidator<CreateTaskRequest>, CreateTaskRequestValidator>();
        services.AddScoped<IRequestValidator<UpdateTaskStatusRequest>, UpdateTaskStatusRequestValidator>();

        return services;
    }
}
