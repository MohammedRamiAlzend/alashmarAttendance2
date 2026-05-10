using AttendanceSystem.Application.Common;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Interfaces;
using AttendanceSystem.Domain.Constants;
using AttendanceSystem.Domain.Entities;
using AttendanceSystem.Domain.Exceptions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Application.Features;

public sealed class LoginHandler(UserManager<AppUser> userManager, IJwtTokenService jwtTokenService, IApplicationDbContext dbContext)
    : IRequestHandler<LoginCommand, ApiResponse<AuthTokensDto>>
{
    public async Task<ApiResponse<AuthTokensDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Email == request.Request.Email, cancellationToken)
            ?? throw new NotFoundException("User", request.Request.Email);
        if (!await userManager.CheckPasswordAsync(user, request.Request.Password)) throw new DomainException("Invalid credentials.");

        var roles = await userManager.GetRolesAsync(user);
        var tokens = jwtTokenService.GenerateTokens(user, roles);
        user.RefreshToken = tokens.RefreshToken;
        user.RefreshTokenExpiry = tokens.RefreshTokenExpiry;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<AuthTokensDto>.Ok(tokens, "Login successful");
    }
}

public sealed class RegisterHandler(UserManager<AppUser> userManager, IJwtTokenService jwtTokenService, IApplicationDbContext dbContext)
    : IRequestHandler<RegisterCommand, ApiResponse<AuthTokensDto>>
{
    public async Task<ApiResponse<AuthTokensDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (!new[] { RoleConstants.Admin, RoleConstants.Student }.Contains(request.Request.Role)) throw new DomainException("Unsupported role.");

        var user = new AppUser { UserName = request.Request.UserName, Email = request.Request.Email, EmailConfirmed = true };
        var createResult = await userManager.CreateAsync(user, request.Request.Password);
        if (!createResult.Succeeded) throw new DomainException(string.Join("; ", createResult.Errors.Select(x => x.Description)));

        await userManager.AddToRoleAsync(user, request.Request.Role);
        var tokens = jwtTokenService.GenerateTokens(user, [request.Request.Role]);
        user.RefreshToken = tokens.RefreshToken;
        user.RefreshTokenExpiry = tokens.RefreshTokenExpiry;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<AuthTokensDto>.Ok(tokens, "Register successful");
    }
}

public sealed class RefreshTokenHandler(UserManager<AppUser> userManager, IJwtTokenService jwtTokenService, IApplicationDbContext dbContext)
    : IRequestHandler<RefreshTokenCommand, ApiResponse<AuthTokensDto>>
{
    public async Task<ApiResponse<AuthTokensDto>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == request.Request.RefreshToken, cancellationToken)
            ?? throw new NotFoundException("Refresh token", request.Request.RefreshToken);
        if (user.RefreshTokenExpiry is null || user.RefreshTokenExpiry <= DateTimeOffset.UtcNow) throw new DomainException("Refresh token expired.");

        var roles = await userManager.GetRolesAsync(user);
        var tokens = jwtTokenService.GenerateTokens(user, roles);
        user.RefreshToken = tokens.RefreshToken;
        user.RefreshTokenExpiry = tokens.RefreshTokenExpiry;
        await dbContext.SaveChangesAsync(cancellationToken);

        return ApiResponse<AuthTokensDto>.Ok(tokens, "Token refreshed");
    }
}

public sealed class LogoutHandler(UserManager<AppUser> userManager, IApplicationDbContext dbContext) : IRequestHandler<LogoutCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId.ToString()) ?? throw new NotFoundException("User", request.UserId);
        user.RefreshToken = null;
        user.RefreshTokenExpiry = null;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<string>.Ok("Logged out", "Logout successful");
    }
}

public sealed class GetCoursesHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetCoursesQuery, ApiResponse<PagedResult<CourseDto>>>
{
    public async Task<ApiResponse<PagedResult<CourseDto>>> Handle(GetCoursesQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Courses.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(request.Parameters.Search)) query = query.Where(x => x.Title.Contains(request.Parameters.Search));
        query = request.Parameters.SortBy.ToLowerInvariant() switch
        {
            "title" => request.Parameters.Desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            _ => request.Parameters.Desc ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt)
        };
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((request.Parameters.PageNumber - 1) * request.Parameters.PageSize).Take(request.Parameters.PageSize)
            .ProjectTo<CourseDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
        return ApiResponse<PagedResult<CourseDto>>.Ok(new PagedResult<CourseDto>(items, request.Parameters.PageNumber, request.Parameters.PageSize, total));
    }
}

public sealed class GetCourseByIdHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetCourseByIdQuery, ApiResponse<CourseDto>>
{
    public async Task<ApiResponse<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Courses.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException("Course", request.Id);
        return ApiResponse<CourseDto>.Ok(mapper.Map<CourseDto>(entity));
    }
}

public sealed class CreateCourseHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<CreateCourseCommand, ApiResponse<CourseDto>>
{
    public async Task<ApiResponse<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = new Course { Title = request.Request.Title, Description = request.Request.Description };
        dbContext.Courses.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<CourseDto>.Ok(mapper.Map<CourseDto>(entity), "Course created");
    }
}

public sealed class UpdateCourseHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<UpdateCourseCommand, ApiResponse<CourseDto>>
{
    public async Task<ApiResponse<CourseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Courses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Course", request.Id);
        entity.Title = request.Request.Title;
        entity.Description = request.Request.Description;
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<CourseDto>.Ok(mapper.Map<CourseDto>(entity), "Course updated");
    }
}

public sealed class DeleteCourseHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteCourseCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Courses.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Course", request.Id);
        dbContext.Courses.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<string>.Ok("Deleted", "Course deleted");
    }
}

public sealed class GetSessionsHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetSessionsQuery, ApiResponse<PagedResult<SessionDto>>>
{
    public async Task<ApiResponse<PagedResult<SessionDto>>> Handle(GetSessionsQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Sessions.AsNoTracking();
        if (request.CourseId.HasValue) query = query.Where(x => x.CourseId == request.CourseId.Value);
        if (!string.IsNullOrWhiteSpace(request.Parameters.Search)) query = query.Where(x => x.Title.Contains(request.Parameters.Search));
        query = request.Parameters.SortBy.ToLowerInvariant() switch
        {
            "title" => request.Parameters.Desc ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title),
            _ => request.Parameters.Desc ? query.OrderByDescending(x => x.StartTime) : query.OrderBy(x => x.StartTime)
        };
        var total = await query.CountAsync(cancellationToken);
        var items = await query.Skip((request.Parameters.PageNumber - 1) * request.Parameters.PageSize).Take(request.Parameters.PageSize)
            .ProjectTo<SessionDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
        return ApiResponse<PagedResult<SessionDto>>.Ok(new PagedResult<SessionDto>(items, request.Parameters.PageNumber, request.Parameters.PageSize, total));
    }
}

public sealed class GetSessionByIdHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetSessionByIdQuery, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Session", request.Id);
        return ApiResponse<SessionDto>.Ok(mapper.Map<SessionDto>(entity));
    }
}

public sealed class CreateSessionHandler(IApplicationDbContext dbContext, IMapper mapper, IQrCodeService qrCodeService) : IRequestHandler<CreateSessionCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        if (!await dbContext.Courses.AnyAsync(x => x.Id == request.Request.CourseId, cancellationToken)) throw new NotFoundException("Course", request.Request.CourseId);
        var entity = new Session
        {
            Title = request.Request.Title,
            StartTime = request.Request.StartTime,
            EndTime = request.Request.EndTime,
            CourseId = request.Request.CourseId,
            QrToken = qrCodeService.GenerateSecureToken(),
            QrExpiresAt = DateTimeOffset.UtcNow.AddMinutes(request.Request.QrExpiryMinutes)
        };
        dbContext.Sessions.Add(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Ok(mapper.Map<SessionDto>(entity), "Session created");
    }
}

public sealed class UpdateSessionHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<UpdateSessionCommand, ApiResponse<SessionDto>>
{
    public async Task<ApiResponse<SessionDto>> Handle(UpdateSessionCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Sessions.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Session", request.Id);
        entity.Title = request.Request.Title;
        entity.StartTime = request.Request.StartTime;
        entity.EndTime = request.Request.EndTime;
        entity.QrExpiresAt = DateTimeOffset.UtcNow.AddMinutes(request.Request.QrExpiryMinutes);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionDto>.Ok(mapper.Map<SessionDto>(entity), "Session updated");
    }
}

public sealed class DeleteSessionHandler(IApplicationDbContext dbContext) : IRequestHandler<DeleteSessionCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(DeleteSessionCommand request, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Sessions.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Session", request.Id);
        dbContext.Sessions.Remove(entity);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<string>.Ok("Deleted", "Session deleted");
    }
}

public sealed class GetSessionQrHandler(IApplicationDbContext dbContext, IQrCodeService qrCodeService) : IRequestHandler<GetSessionQrQuery, ApiResponse<SessionQrDto>>
{
    public async Task<ApiResponse<SessionQrDto>> Handle(GetSessionQrQuery request, CancellationToken cancellationToken)
    {
        var session = await dbContext.Sessions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Session", request.Id);
        return ApiResponse<SessionQrDto>.Ok(new SessionQrDto(session.Id, session.QrToken, qrCodeService.GeneratePngBase64(session.QrToken), session.QrExpiresAt));
    }
}

public sealed class RegenerateSessionQrHandler(IApplicationDbContext dbContext, IQrCodeService qrCodeService) : IRequestHandler<RegenerateSessionQrCommand, ApiResponse<SessionQrDto>>
{
    public async Task<ApiResponse<SessionQrDto>> Handle(RegenerateSessionQrCommand request, CancellationToken cancellationToken)
    {
        var session = await dbContext.Sessions.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken) ?? throw new NotFoundException("Session", request.Id);
        session.QrToken = qrCodeService.GenerateSecureToken();
        session.QrExpiresAt = DateTimeOffset.UtcNow.AddMinutes(request.QrExpiryMinutes);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<SessionQrDto>.Ok(new SessionQrDto(session.Id, session.QrToken, qrCodeService.GeneratePngBase64(session.QrToken), session.QrExpiresAt), "QR regenerated");
    }
}

public sealed class ScanAttendanceHandler(IApplicationDbContext dbContext, ICurrentUserService currentUserService) : IRequestHandler<ScanAttendanceCommand, ApiResponse<AttendanceResultDto>>
{
    public async Task<ApiResponse<AttendanceResultDto>> Handle(ScanAttendanceCommand request, CancellationToken cancellationToken)
    {
        var studentId = currentUserService.UserId ?? throw new DomainException("User context missing");
        var session = await dbContext.Sessions.FirstOrDefaultAsync(x => x.QrToken == request.Request.QrToken, cancellationToken)
            ?? throw new NotFoundException("Session by QR", request.Request.QrToken);
        if (session.QrExpiresAt <= DateTimeOffset.UtcNow) throw new DomainException("QR token expired");
        if (await dbContext.Attendances.AnyAsync(x => x.StudentId == studentId && x.SessionId == session.Id, cancellationToken)) throw new ConflictException("Attendance already recorded for this student and session.");

        var attendance = new Attendance { StudentId = studentId, SessionId = session.Id, AttendedAt = DateTimeOffset.UtcNow };
        dbContext.Attendances.Add(attendance);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ApiResponse<AttendanceResultDto>.Ok(new AttendanceResultDto(attendance.Id, session.Id, session.Title, attendance.AttendedAt), "Attendance recorded");
    }
}

public sealed class GetAttendanceBySessionHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetAttendanceBySessionQuery, ApiResponse<IReadOnlyCollection<AttendanceDto>>>
{
    public async Task<ApiResponse<IReadOnlyCollection<AttendanceDto>>> Handle(GetAttendanceBySessionQuery request, CancellationToken cancellationToken)
    {
        var items = await dbContext.Attendances.AsNoTracking().Where(x => x.SessionId == request.SessionId).ProjectTo<AttendanceDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
        return ApiResponse<IReadOnlyCollection<AttendanceDto>>.Ok(items);
    }
}

public sealed class GetAttendanceByStudentHandler(IApplicationDbContext dbContext, IMapper mapper) : IRequestHandler<GetAttendanceByStudentQuery, ApiResponse<IReadOnlyCollection<AttendanceDto>>>
{
    public async Task<ApiResponse<IReadOnlyCollection<AttendanceDto>>> Handle(GetAttendanceByStudentQuery request, CancellationToken cancellationToken)
    {
        var items = await dbContext.Attendances.AsNoTracking().Where(x => x.StudentId == request.StudentId).ProjectTo<AttendanceDto>(mapper.ConfigurationProvider).ToListAsync(cancellationToken);
        return ApiResponse<IReadOnlyCollection<AttendanceDto>>.Ok(items);
    }
}

public sealed class GetStudentsHandler(UserManager<AppUser> userManager, IMapper mapper) : IRequestHandler<GetStudentsQuery, ApiResponse<PagedResult<StudentDto>>>
{
    public async Task<ApiResponse<PagedResult<StudentDto>>> Handle(GetStudentsQuery request, CancellationToken cancellationToken)
    {
        var roleUsers = await userManager.GetUsersInRoleAsync(RoleConstants.Student);
        var query = roleUsers.AsQueryable();
        if (!string.IsNullOrWhiteSpace(request.Parameters.Search)) query = query.Where(x => x.UserName!.Contains(request.Parameters.Search) || x.Email!.Contains(request.Parameters.Search));
        query = request.Parameters.SortBy.ToLowerInvariant() switch
        {
            "email" => request.Parameters.Desc ? query.OrderByDescending(x => x.Email) : query.OrderBy(x => x.Email),
            _ => request.Parameters.Desc ? query.OrderByDescending(x => x.UserName) : query.OrderBy(x => x.UserName)
        };
        var total = query.Count();
        var items = query.Skip((request.Parameters.PageNumber - 1) * request.Parameters.PageSize).Take(request.Parameters.PageSize).Select(mapper.Map<StudentDto>).ToList();
        return ApiResponse<PagedResult<StudentDto>>.Ok(new PagedResult<StudentDto>(items, request.Parameters.PageNumber, request.Parameters.PageSize, total));
    }
}

public sealed class GetStudentByIdHandler(UserManager<AppUser> userManager, IMapper mapper) : IRequestHandler<GetStudentByIdQuery, ApiResponse<StudentDto>>
{
    public async Task<ApiResponse<StudentDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString()) ?? throw new NotFoundException("Student", request.Id);
        if (!await userManager.IsInRoleAsync(user, RoleConstants.Student)) throw new NotFoundException("Student", request.Id);
        return ApiResponse<StudentDto>.Ok(mapper.Map<StudentDto>(user));
    }
}

public sealed class CreateStudentHandler(UserManager<AppUser> userManager, IMapper mapper) : IRequestHandler<CreateStudentCommand, ApiResponse<StudentDto>>
{
    public async Task<ApiResponse<StudentDto>> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
    {
        var student = new AppUser { UserName = request.Request.UserName, Email = request.Request.Email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(student, request.Request.Password);
        if (!result.Succeeded) throw new DomainException(string.Join("; ", result.Errors.Select(x => x.Description)));
        await userManager.AddToRoleAsync(student, RoleConstants.Student);
        return ApiResponse<StudentDto>.Ok(mapper.Map<StudentDto>(student), "Student created");
    }
}

public sealed class UpdateStudentHandler(UserManager<AppUser> userManager, IMapper mapper) : IRequestHandler<UpdateStudentCommand, ApiResponse<StudentDto>>
{
    public async Task<ApiResponse<StudentDto>> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString()) ?? throw new NotFoundException("Student", request.Id);
        user.UserName = request.Request.UserName;
        user.Email = request.Request.Email;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) throw new DomainException(string.Join("; ", result.Errors.Select(x => x.Description)));
        return ApiResponse<StudentDto>.Ok(mapper.Map<StudentDto>(user), "Student updated");
    }
}

public sealed class DeleteStudentHandler(UserManager<AppUser> userManager) : IRequestHandler<DeleteStudentCommand, ApiResponse<string>>
{
    public async Task<ApiResponse<string>> Handle(DeleteStudentCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.Id.ToString()) ?? throw new NotFoundException("Student", request.Id);
        var result = await userManager.DeleteAsync(user);
        if (!result.Succeeded) throw new DomainException(string.Join("; ", result.Errors.Select(x => x.Description)));
        return ApiResponse<string>.Ok("Deleted", "Student deleted");
    }
}
