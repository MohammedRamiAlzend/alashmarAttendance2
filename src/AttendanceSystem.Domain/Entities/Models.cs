using Microsoft.AspNetCore.Identity;

namespace AttendanceSystem.Domain.Entities;

public sealed class AppUser : IdentityUser<Guid>
{
    public string? RefreshToken { get; set; }
    public DateTimeOffset? RefreshTokenExpiry { get; set; }
}

public sealed class Course
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}

public sealed class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string QrToken { get; set; } = string.Empty;
    public DateTimeOffset QrExpiresAt { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public DateTimeOffset EndTime { get; set; }
    public Guid CourseId { get; set; }
    public Course? Course { get; set; }
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}

public sealed class Attendance
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid StudentId { get; set; }
    public AppUser? Student { get; set; }
    public Guid SessionId { get; set; }
    public Session? Session { get; set; }
    public DateTimeOffset AttendedAt { get; set; } = DateTimeOffset.UtcNow;
}
