using Digital_Banking_System.Data;
using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace Digital_Banking_System.Services
{
    public class AuthService(AppDbContext context,ITokenService tokenService,
        IRefreshTokenService refreshTokenService) : IAuthService
    {
        public async Task<UserResponseDto?> Register(UserRequestDto request)
        {
            var usernameExists = await context.Users
                .AnyAsync(x => x.Name == request.Name);

            if (usernameExists)
                return null;

            var emailExists = await context.Users
                .AnyAsync(x => x.Gmail == request.Gmail);

            if (emailExists)
                return null;
            var user = new Users();
            var passwordhashed = new PasswordHasher<Users>().HashPassword(user, request.Password);
            user.Name = request.Name;
            user.Gmail = request.Gmail;
            user.PasswordHashed = passwordhashed;
            user.CreatedAt = DateTime.UtcNow;
            context.Users.Add(user);
            
            await context.SaveChangesAsync();
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Gmail = user.Gmail
            };
        }
        public async Task<TokenResponseDto?> Login(UserRequestDto request, string? ipAddress)
        {
            var user = await context.Users.FirstOrDefaultAsync(x =>
                x.Name == request.Name || x.Gmail == request.Gmail);

            if (user is null)
                return null;

            var result = new PasswordHasher<Users>()
                .VerifyHashedPassword(user, user.PasswordHashed, request.Password);

            if (result == PasswordVerificationResult.Failed)
                return null;

            var auditLog = new AuditLogs
            {
                UserId = user.Id,
                ActionType = AuditAction.Login,
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress ?? "Unknown"
            };

            context.AuditLogs.Add(auditLog);

            var refreshToken = await refreshTokenService.CreateRefreshToken(user);

            await context.SaveChangesAsync();

            return new TokenResponseDto
            {
                AccessToken = tokenService.CreateToken(user),
                RefreshToken = refreshToken
            };
        }

        public async Task<bool> Logout(LogoutRequestDto request,int userId, string? ipAddress)
        {
            var hashtoken = refreshTokenService.HashToken(request.RefreshToken);
            var token = await context.RefreshTokens.FirstOrDefaultAsync(x => x.HashToken == hashtoken &&
            x.RevokedAt ==null);
            if (token is null) return false;
            token.RevokedAt = DateTime.UtcNow;
            var auditLog = new AuditLogs
            {
                UserId = userId,
                ActionType = AuditAction.Logout,
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress ?? "Unknown"
            };
            context.AuditLogs.Add(auditLog);
            await context.SaveChangesAsync();

            return true;
        }
    }
}
