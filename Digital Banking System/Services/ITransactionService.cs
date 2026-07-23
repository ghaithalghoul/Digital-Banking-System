using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;

namespace Digital_Banking_System.Services
{
    public interface ITransactionService
    {
        Task<TransactionsResponseDto?> GetAllTransactions(int userId);

        Task<TransactionsResponseDto?> AllTransactionsWithAccount(int userId, int accountId);

        Task<Transactions?> SpecificTransaction(int userId, int transactionId);
    }
}