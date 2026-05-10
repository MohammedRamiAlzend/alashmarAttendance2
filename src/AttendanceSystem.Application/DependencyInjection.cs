using AttendanceSystem.Application.Behaviors;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Domain.Entities;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace AttendanceSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Course, CourseDto>();
            cfg.CreateMap<Session, SessionDto>();
            cfg.CreateMap<Attendance, AttendanceDto>();
            cfg.CreateMap<AppUser, StudentDto>();
        }, null);
        services.AddSingleton<IMapper>(mapperConfig.CreateMapper());

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        return services;
    }
}
