using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Course> Courses { get; }
    DbSet<Session> Sessions { get; }
    DbSet<Attendance> Attendances { get; }
    DbSet<AppUser> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface IJwtTokenService
{
    AuthTokensDto GenerateTokens(AppUser user, IEnumerable<string> roles);
}

public interface IQrCodeService
{
    string GenerateSecureToken();
    string GeneratePngBase64(string content);
}

public interface ICurrentUserService
{
    Guid? UserId { get; }
}
