using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;

namespace Digital_Banking_System.Services
{
    public interface IAccountService
    {
        Task<List<Accounts>> AllAccounts(int userId);
        Task<Accounts?> GetAccountById(int userId,int id);
        Task<Accounts?> AddAccount(int userId, string? ipAddress ,AccountRequsetDto request);
        Task<Accounts?> UpdateAccount(int userId , UpdateAccountDto requset, int id);
        Task<Accounts?> DeleteAccount(int userId, string? ipAddress, int id);
        Task<bool> Deposit(int userId, string? ipAddress, DepositDto request);
        Task<bool> Withdraw(int userId, string? ipAddress, WithdrawDto request);
        Task<bool> Transfer(int userId, string? ipAddress, TransferDto request);
    }
}
