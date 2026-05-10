using AttendanceSystem.Application.DTOs;
using FluentValidation;

namespace AttendanceSystem.Application.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequestDto>
{ public LoginRequestValidator() { RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Password).NotEmpty().MinimumLength(6); } }

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{ public RegisterRequestValidator() { RuleFor(x => x.UserName).NotEmpty().MinimumLength(3); RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Password).NotEmpty().MinimumLength(6); RuleFor(x => x.Role).NotEmpty(); } }

public sealed class RefreshTokenRequestValidator : AbstractValidator<RefreshTokenRequestDto>
{ public RefreshTokenRequestValidator() { RuleFor(x => x.RefreshToken).NotEmpty(); } }

public sealed class CreateCourseValidator : AbstractValidator<CreateCourseDto>
{ public CreateCourseValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.Description).NotEmpty().MaximumLength(2000); } }

public sealed class UpdateCourseValidator : AbstractValidator<UpdateCourseDto>
{ public UpdateCourseValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.Description).NotEmpty().MaximumLength(2000); } }

public sealed class CreateSessionValidator : AbstractValidator<CreateSessionDto>
{ public CreateSessionValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.CourseId).NotEmpty(); RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime); RuleFor(x => x.QrExpiryMinutes).InclusiveBetween(1,120); } }

public sealed class UpdateSessionValidator : AbstractValidator<UpdateSessionDto>
{ public UpdateSessionValidator() { RuleFor(x => x.Title).NotEmpty().MaximumLength(200); RuleFor(x => x.EndTime).GreaterThan(x => x.StartTime); RuleFor(x => x.QrExpiryMinutes).InclusiveBetween(1,120); } }

public sealed class AttendanceScanValidator : AbstractValidator<AttendanceScanRequestDto>
{ public AttendanceScanValidator() { RuleFor(x => x.QrToken).NotEmpty().MinimumLength(20); } }

public sealed class CreateStudentValidator : AbstractValidator<CreateStudentDto>
{ public CreateStudentValidator() { RuleFor(x => x.UserName).NotEmpty().MinimumLength(3); RuleFor(x => x.Email).NotEmpty().EmailAddress(); RuleFor(x => x.Password).NotEmpty().MinimumLength(6); } }

public sealed class UpdateStudentValidator : AbstractValidator<UpdateStudentDto>
{ public UpdateStudentValidator() { RuleFor(x => x.UserName).NotEmpty().MinimumLength(3); RuleFor(x => x.Email).NotEmpty().EmailAddress(); } }
