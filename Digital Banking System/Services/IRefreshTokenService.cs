using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;

namespace Digital_Banking_System.Services
{
    public interface IRefreshTokenService
    {
        Task<string> CreateRefreshToken(Users user);

        Task<RefreshTokens?> ValidateRefreshToken(
            int userId,
            string token);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto requst);
        string HashToken(string token);
    }
}
