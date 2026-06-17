using AttendanceSystem.Domain.Constants;
using AttendanceSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AttendanceSystem.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var qr = scope.ServiceProvider.GetRequiredService<Services.QrCodeService>();

        await context.Database.MigrateAsync();

        foreach (var role in new[] { RoleConstants.Admin, RoleConstants.Student })
        {
            if (!await roleManager.RoleExistsAsync(role)) await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        if (await userManager.FindByEmailAsync("admin@attendance.local") is null)
        {
            var admin = new AppUser { UserName = "admin", Email = "admin@attendance.local", EmailConfirmed = true };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, RoleConstants.Admin);
        }

        if (await userManager.FindByEmailAsync("student@attendance.local") is null)
        {
            var student = new AppUser { UserName = "student1", Email = "student@attendance.local", EmailConfirmed = true };
            await userManager.CreateAsync(student, "Student@123");
            await userManager.AddToRoleAsync(student, RoleConstants.Student);
        }

        if (!await context.Courses.AnyAsync())
        {
            var course = new Course { Title = "Sample Course", Description = "Sample seeded course" };
            context.Courses.Add(course);
            context.Sessions.Add(new Session
            {
                Title = "Session 1",
                Course = course,
                StartTime = DateTimeOffset.UtcNow,
                EndTime = DateTimeOffset.UtcNow.AddHours(2),
                QrToken = qr.GenerateSecureToken(),
                QrExpiresAt = DateTimeOffset.UtcNow.AddMinutes(30)
            });
            await context.SaveChangesAsync();
        }
    }
}
