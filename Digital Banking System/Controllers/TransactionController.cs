using Digital_Banking_System.Dto;
using Digital_Banking_System.Extensions;
using Digital_Banking_System.Models;
using Digital_Banking_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;

namespace Digital_Banking_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(ITransactionService transactionService ) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<TransactionsResponseDto>> AllTransactions()
        {
            int userId = User.GetUserId();
            var transactions = await transactionService.GetAllTransactions(userId);
            if (transactions is null) return NotFound();
            return Ok(transactions);


        }
        [HttpGet("account/{accountId:int}")]
        [Authorize]
        public async Task<ActionResult<TransactionsResponseDto>> AllTransactionsWithAccount(int accountId)
        {
            int userId = User.GetUserId();
            var transactions = await transactionService.AllTransactionsWithAccount(userId,accountId);
            if (transactions is null) return NotFound();
            return Ok(transactions);


        }
        [HttpGet("{transactionId:int}")]
        [Authorize]
        public async Task<ActionResult<Transactions>> SpecificTransaction(int transactionId)
        {
            int userId = User.GetUserId();
            var transaction = await transactionService.SpecificTransaction(userId, transactionId);
            if (transaction is null) return NotFound();
            return Ok(transaction);


        }
    }
}
