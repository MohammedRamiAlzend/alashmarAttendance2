using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AttendanceSystem.Application.DTOs;
using AttendanceSystem.Application.Interfaces;
using AttendanceSystem.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using QRCoder;

namespace AttendanceSystem.Infrastructure.Services;

public sealed class JwtTokenService(IConfiguration configuration) : IJwtTokenService
{
    public AuthTokensDto GenerateTokens(AppUser user, IEnumerable<string> roles)
    {
        var jwt = configuration.GetSection("Jwt");
        var secret = jwt["Key"] ?? throw new InvalidOperationException("JWT key missing.");
        var issuer = jwt["Issuer"]!;
        var audience = jwt["Audience"]!;
        var accessMinutes = int.Parse(jwt["AccessTokenMinutes"] ?? "30");
        var refreshDays = int.Parse(jwt["RefreshTokenDays"] ?? "7");

        var accessExpiry = DateTimeOffset.UtcNow.AddMinutes(accessMinutes);
        var refreshExpiry = DateTimeOffset.UtcNow.AddDays(refreshDays);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty)
        };
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var credentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(issuer, audience, claims, expires: accessExpiry.UtcDateTime, signingCredentials: credentials);
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        return new AuthTokensDto(new JwtSecurityTokenHandler().WriteToken(token), refreshToken, accessExpiry, refreshExpiry);
    }
}

public sealed class QrCodeService : IQrCodeService
{
    public string GenerateSecureToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)).Replace('+', '-').Replace('/', '_').Replace("=", string.Empty);

    public string GeneratePngBase64(string content)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(data);
        return Convert.ToBase64String(qrCode.GetGraphic(20));
    }
}

public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public Guid? UserId
    {
        get
        {
            var value = accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }
}
