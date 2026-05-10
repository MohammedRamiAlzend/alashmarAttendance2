namespace AttendanceSystem.Application.DTOs;

public sealed record LoginRequestDto(string Email, string Password);
public sealed record RegisterRequestDto(string UserName, string Email, string Password, string Role);
public sealed record RefreshTokenRequestDto(string RefreshToken);
public sealed record AuthTokensDto(string AccessToken, string RefreshToken, DateTimeOffset AccessTokenExpiry, DateTimeOffset RefreshTokenExpiry);

public sealed record CourseDto(Guid Id, string Title, string Description, DateTimeOffset CreatedAt);
public sealed record CreateCourseDto(string Title, string Description);
public sealed record UpdateCourseDto(string Title, string Description);

public sealed record SessionDto(Guid Id, string Title, DateTimeOffset StartTime, DateTimeOffset EndTime, Guid CourseId, DateTimeOffset QrExpiresAt);
public sealed record CreateSessionDto(string Title, DateTimeOffset StartTime, DateTimeOffset EndTime, Guid CourseId, int QrExpiryMinutes = 30);
public sealed record UpdateSessionDto(string Title, DateTimeOffset StartTime, DateTimeOffset EndTime, int QrExpiryMinutes = 30);
public sealed record SessionQrDto(Guid SessionId, string QrToken, string QrImageBase64, DateTimeOffset QrExpiresAt);

public sealed record AttendanceScanRequestDto(string QrToken);
public sealed record AttendanceResultDto(Guid AttendanceId, Guid SessionId, string SessionTitle, DateTimeOffset AttendedAt);
public sealed record AttendanceDto(Guid Id, Guid StudentId, Guid SessionId, DateTimeOffset AttendedAt);

public sealed record StudentDto(Guid Id, string UserName, string Email);
public sealed record CreateStudentDto(string UserName, string Email, string Password);
public sealed record UpdateStudentDto(string UserName, string Email);
