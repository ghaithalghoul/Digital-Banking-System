using Digital_Banking_System.Dto;

namespace Digital_Banking_System.Services
{
    public interface IAuthService
    {
        Task<UserResponseDto?> Register(UserRequestDto request);
        Task<TokenResponseDto?> Login(UserRequestDto request, string? ipAddress);
        Task<bool> Logout(LogoutRequestDto request,int userId, string? ipAddress);
    }
}
