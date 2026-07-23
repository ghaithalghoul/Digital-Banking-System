
using Azure.Core;
using Digital_Banking_System.Data;
using Digital_Banking_System.Dto;
using Digital_Banking_System.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;

namespace Digital_Banking_System.Services
{
    public class AccountService(AppDbContext context) : IAccountService
    {
        public async Task<Accounts> AddAccount(int userId,string? ipAddress, AccountRequsetDto request)
        {
            var account = new Accounts
            {
                UserId = userId,
                Nickname = request.Nickname,
                AccountNumber = await GenerateAccountNumberAsync(),
                Balance = 0,
                Currency = request.Currency,
                Status = "Active"
            };
            context.Accounts.Add(account);
            var audiLog = new AuditLogs
            {
                UserId = userId,
                ActionType = AuditAction.CreateAccount,
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress ?? "Unknown"
            };
            context.AuditLogs.Add(audiLog);
            await context.SaveChangesAsync();
            return account;

        }

        public async Task<List<Accounts?>> AllAccounts(int userId)
        {
            var accounts = await context.Accounts.Where(x => x.UserId == userId).ToListAsync();
            
            return accounts;
        }

        public async Task<Accounts?> DeleteAccount(int userId, string? ipAddress, int id)
        {
            var account = await context.Accounts.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (account is null) return null;
            if (account.Balance > 0)
                return null;
            account.Status = "Closed";
            account.IsDeleted = true;
            var audiLog = new AuditLogs
            {
                UserId = userId,
                ActionType = AuditAction.DeleteAccount,
                CreatedAt = DateTime.UtcNow,
                IpAddress = ipAddress ?? "Unknown"
            };
            context.AuditLogs.Add(audiLog);
            await context.SaveChangesAsync();
            return account;
        }

        public async Task<bool> Deposit(int userId, string? ipAddress, DepositDto request)
        {
            var account = await context.Accounts.FirstOrDefaultAsync(x => x.Id == request.AccountId
            && x.UserId == userId && !x.IsDeleted);
            if(account is null) return false;
            if (request.Amount <= 0)
                return false;
            var balance = account.Balance;
            account.Balance += request.Amount;
            var transection = new Transactions
            {
                ReceiverAccountId = account.Id,
                Amount = request.Amount,
                Type = TransactionType.Deposit,
                CreatedAt = DateTime.UtcNow,
                Description = "Cash Deposit"
            };
            var audiLog = new AuditLogs
            {
                UserId = userId,
                ActionType = AuditAction.Deposit,
                CreatedAt = DateTime.UtcNow,
                OldValue = balance.ToString(),
                NewValue = account.Balance.ToString(),
                IpAddress = ipAddress ?? "Unknown"
            };
            context.AuditLogs.Add(audiLog);
            context.Transactions.Add(transection);
            await context.SaveChangesAsync();
            return true;


        }

        public async Task<Accounts?> GetAccountById(int userId, int id)
        {
            var account = await context.Accounts.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId
            && !x.IsDeleted);
            if (account is null) return null;
            return account;

        }

        public async Task<bool> Transfer(int userId, string? ipAddress, TransferDto request)
        {
            var sender = await context.Accounts
                .FirstOrDefaultAsync(x =>
                    x.Id == request.SenderAccountId &&
                    x.UserId == userId &&
                    !x.IsDeleted);


            var receiver = await context.Accounts
                .FirstOrDefaultAsync(x =>
                    x.Id == request.ReceiverAccountId &&
                    !x.IsDeleted);


            if (sender == null || receiver == null)
                return false;


            if (request.Amount <= 0)
                return false;


            if (sender.Balance < request.Amount)
                return false;

            if (sender.Currency != receiver.Currency)
                return false;

            if (request.SenderAccountId == request.ReceiverAccountId)
                return false;


            await using var dbTransaction =
                await context.Database.BeginTransactionAsync();


            try
            {
                var balance = sender.Balance;
                sender.Balance -= request.Amount;

                receiver.Balance += request.Amount;


                var transaction = new Transactions
                {
                    SenderAccountId = sender.Id,
                    ReceiverAccountId = receiver.Id,
                    CreatedAt = DateTime.UtcNow,
                    Type = TransactionType.Transfer,
                    Amount = request.Amount,
                    Description = "Transfer Money"
                };
                var audiLog = new AuditLogs
                {
                    UserId = userId,
                    ActionType = AuditAction.Transfer,
                    CreatedAt = DateTime.UtcNow,
                    OldValue = balance.ToString(),
                    NewValue = sender.ToString(),
                    IpAddress = ipAddress ?? "Unknown"
                };
                context.AuditLogs.Add(audiLog);


                context.Transactions.Add(transaction);


                await context.SaveChangesAsync();


                await dbTransaction.CommitAsync();


                return true;
            }
            catch
            {
                await dbTransaction.RollbackAsync();

                return false;
            }
        }

        public async Task<Accounts?> UpdateAccount(int userId, UpdateAccountDto request, int id)
        {
            var account = await context.Accounts.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId
            && !x.IsDeleted);
            if (account is null) return null;
            account.Status = request.Status;
            account.Nickname = request.Nickname;
            await context.SaveChangesAsync();
            return account;
        }

        public async Task<bool> Withdraw(int userId, string? ipAddress, WithdrawDto request)
        {
            var account = await context.Accounts.FirstOrDefaultAsync(x => x.Id == request.AccountId &&
            x.UserId == userId && !x.IsDeleted);
            if (account is null) return false;
            if (request.Amount <= 0)
                return false;
            if (account.Balance < request.Amount) return false;
            var balance = account.Balance;
            account.Balance -= request.Amount;
            var transiction = new Transactions
            {
                SenderAccountId = account.Id,
                Amount = request.Amount,
                Type = TransactionType.Withdraw,
                CreatedAt = DateTime.UtcNow,
                Description = "Cash Withdraw"
            };
            var audiLog = new AuditLogs
            {
                UserId = userId,
                ActionType = AuditAction.Withdraw,
                CreatedAt = DateTime.UtcNow,
                OldValue = balance.ToString(),
                NewValue = account.Balance.ToString(),
                IpAddress = ipAddress ?? "Unknown"
            };
            context.AuditLogs.Add(audiLog);
            context.Transactions.Add(transiction);
            await context.SaveChangesAsync();
            return true;
        }

        private string GenerateAccountNumber()
        {
            var bytes = RandomNumberGenerator.GetBytes(8);

            var number = BitConverter.ToUInt64(bytes);

            return (number % 1000000000000000)
                .ToString("000000000000000");
        }
        private async Task<string> GenerateAccountNumberAsync()
        {
            string accountNumber;

            do
            {
                accountNumber = GenerateAccountNumber();

            } while (await context.Accounts
                .AnyAsync(x => x.AccountNumber == accountNumber));


            return accountNumber;
        }
    }
}
