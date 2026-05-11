using AttendanceSystem.Domain.Entities;

namespace AttendanceSystem.Application.DTOs;

public static class EntityMappingExtensions
{
    public static CourseDto ToDto(this Course entity) =>
        new(entity.Id, entity.Title, entity.Description, entity.CreatedAt);

    public static SessionDto ToDto(this Session entity) =>
        new(entity.Id, entity.Title, entity.StartTime, entity.EndTime, entity.CourseId, entity.QrExpiresAt);

    public static AttendanceDto ToDto(this Attendance entity) =>
        new(entity.Id, entity.StudentId, entity.SessionId, entity.AttendedAt);

    public static StudentDto ToDto(this AppUser entity) =>
        new(entity.Id, entity.UserName ?? string.Empty, entity.Email ?? string.Empty);
}
