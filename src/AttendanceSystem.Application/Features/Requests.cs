using AttendanceSystem.Application.Common;
using AttendanceSystem.Application.DTOs;
using MediatR;

namespace AttendanceSystem.Application.Features;

public sealed record LoginCommand(LoginRequestDto Request) : IRequest<ApiResponse<AuthTokensDto>>;
public sealed record RegisterCommand(RegisterRequestDto Request) : IRequest<ApiResponse<AuthTokensDto>>;
public sealed record RefreshTokenCommand(RefreshTokenRequestDto Request) : IRequest<ApiResponse<AuthTokensDto>>;
public sealed record LogoutCommand(Guid UserId) : IRequest<ApiResponse<string>>;

public sealed record GetCoursesQuery(QueryParameters Parameters) : IRequest<ApiResponse<PagedResult<CourseDto>>>;
public sealed record GetCourseByIdQuery(Guid Id) : IRequest<ApiResponse<CourseDto>>;
public sealed record CreateCourseCommand(CreateCourseDto Request) : IRequest<ApiResponse<CourseDto>>;
public sealed record UpdateCourseCommand(Guid Id, UpdateCourseDto Request) : IRequest<ApiResponse<CourseDto>>;
public sealed record DeleteCourseCommand(Guid Id) : IRequest<ApiResponse<string>>;

public sealed record GetSessionsQuery(QueryParameters Parameters, Guid? CourseId) : IRequest<ApiResponse<PagedResult<SessionDto>>>;
public sealed record GetSessionByIdQuery(Guid Id) : IRequest<ApiResponse<SessionDto>>;
public sealed record CreateSessionCommand(CreateSessionDto Request) : IRequest<ApiResponse<SessionDto>>;
public sealed record UpdateSessionCommand(Guid Id, UpdateSessionDto Request) : IRequest<ApiResponse<SessionDto>>;
public sealed record DeleteSessionCommand(Guid Id) : IRequest<ApiResponse<string>>;
public sealed record GetSessionQrQuery(Guid Id) : IRequest<ApiResponse<SessionQrDto>>;
public sealed record RegenerateSessionQrCommand(Guid Id, int QrExpiryMinutes) : IRequest<ApiResponse<SessionQrDto>>;

public sealed record ScanAttendanceCommand(AttendanceScanRequestDto Request) : IRequest<ApiResponse<AttendanceResultDto>>;
public sealed record GetAttendanceBySessionQuery(Guid SessionId) : IRequest<ApiResponse<IReadOnlyCollection<AttendanceDto>>>;
public sealed record GetAttendanceByStudentQuery(Guid StudentId) : IRequest<ApiResponse<IReadOnlyCollection<AttendanceDto>>>;

public sealed record GetStudentsQuery(QueryParameters Parameters) : IRequest<ApiResponse<PagedResult<StudentDto>>>;
public sealed record GetStudentByIdQuery(Guid Id) : IRequest<ApiResponse<StudentDto>>;
public sealed record CreateStudentCommand(CreateStudentDto Request) : IRequest<ApiResponse<StudentDto>>;
public sealed record UpdateStudentCommand(Guid Id, UpdateStudentDto Request) : IRequest<ApiResponse<StudentDto>>;
public sealed record DeleteStudentCommand(Guid Id) : IRequest<ApiResponse<string>>;
