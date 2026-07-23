using Digital_Banking_System.Data;
using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Digital_Banking_System.Services
{
    public class TransactionService(AppDbContext context) : ITransactionService
    {
        public async Task<TransactionsResponseDto?> AllTransactionsWithAccount(
            int userId,
            int accountId)
        {
            var sentTransactions = await context.Transactions
                .AsNoTracking()
                .Include(x => x.SenderAccount)
                .Include(x => x.ReceiverAccount)
                .Where(x =>
                    x.SenderAccount != null &&
                    x.SenderAccount.UserId == userId &&
                    x.ReceiverAccount != null &&
                    x.ReceiverAccount.Id == accountId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();


            var receivedTransactions = await context.Transactions
                .AsNoTracking()
                .Include(x => x.SenderAccount)
                .Include(x => x.ReceiverAccount)
                .Where(x =>
                    x.ReceiverAccount != null &&
                    x.ReceiverAccount.UserId == userId &&
                    x.SenderAccount != null &&
                    x.SenderAccount.Id == accountId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();


            if (!sentTransactions.Any() && !receivedTransactions.Any())
                return null;


            return new TransactionsResponseDto
            {
                SentTransactions = sentTransactions,
                ReceivedTransactions = receivedTransactions
            };
        }


        public async Task<TransactionsResponseDto?> GetAllTransactions(int userId )
        {
            var sentTransactions = await context.Transactions
                .AsNoTracking()
                .Include(x => x.SenderAccount)
                .Include(x => x.ReceiverAccount)
                .Where(x =>
                    x.SenderAccount != null &&
                    x.SenderAccount.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();


            var receivedTransactions = await context.Transactions
                .AsNoTracking()
                .Include(x => x.SenderAccount)
                .Include(x => x.ReceiverAccount)
                .Where(x =>
                    x.ReceiverAccount != null &&
                    x.ReceiverAccount.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();


            if (!sentTransactions.Any() && !receivedTransactions.Any())
                return null;


            return new TransactionsResponseDto
            {
                SentTransactions = sentTransactions,
                ReceivedTransactions = receivedTransactions
            };
        }


        public async Task<Transactions?> SpecificTransaction(
            int userId,
            int transactionId)
        {
            var transaction = await context.Transactions
                .AsNoTracking()
                .Include(x => x.SenderAccount)
                .Include(x => x.ReceiverAccount)
                .FirstOrDefaultAsync(x => x.Id == transactionId);


            if (transaction == null)
                return null;


            bool hasAccess =
                (transaction.SenderAccount != null &&
                 transaction.SenderAccount.UserId == userId)
                ||
                (transaction.ReceiverAccount != null &&
                 transaction.ReceiverAccount.UserId == userId);


            if (!hasAccess)
                return null;


            return transaction;
        }
    }
}