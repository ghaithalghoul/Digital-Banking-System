using Digital_Banking_System.Models;

namespace Digital_Banking_System.Services
{
    public interface ITokenService
    {
        string CreateToken(Users user);

        string GenerateRefreshToken();
    }
}
