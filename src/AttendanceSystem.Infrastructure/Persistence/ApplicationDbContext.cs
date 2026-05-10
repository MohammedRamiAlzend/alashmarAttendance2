using AttendanceSystem.Application.Interfaces;
using AttendanceSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AttendanceSystem.Infrastructure.Persistence;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options), IApplicationDbContext
{
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Attendance> Attendances => Set<Attendance>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Course>(ConfigureCourse);
        builder.Entity<Session>(ConfigureSession);
        builder.Entity<Attendance>(ConfigureAttendance);
        builder.Entity<AppUser>(ConfigureUser);
    }

    private static void ConfigureCourse(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Courses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000).IsRequired();
        builder.HasIndex(x => x.Title);
    }

    private static void ConfigureSession(EntityTypeBuilder<Session> builder)
    {
        builder.ToTable("Sessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.QrToken).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => x.QrToken).IsUnique();
        builder.HasOne(x => x.Course).WithMany(x => x.Sessions).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureAttendance(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.StudentId, x.SessionId }).IsUnique();
        builder.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Session).WithMany(x => x.Attendances).HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureUser(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(x => x.RefreshToken).HasMaxLength(512);
        builder.HasIndex(x => x.Email).IsUnique();
    }
}
