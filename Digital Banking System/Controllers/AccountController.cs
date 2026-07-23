using Digital_Banking_System.Dto;
using Digital_Banking_System.Extensions;
using Digital_Banking_System.Models;
using Digital_Banking_System.Services;
using Digital_Banking_System.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Digital_Banking_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(IAccountService accountService , 
        IValidator<DepositDto> validator,IValidator<TransferDto> transfervalidator
        ) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<List<Accounts>>> GetAllAccounts()
        {
            int userId = User.GetUserId();
            var accounts = await accountService.AllAccounts(userId);
            if (accounts.Count == 0)
                return NotFound();
            return Ok(new ApiResponse<List<Accounts>>
            {
                Success = true,
                Message= "Accounts retrieved successfull",
                Data = accounts
            });
        }
        [HttpGet("{id:int}")]
        [Authorize]
        public async Task<ActionResult<Accounts>> GetAccountById(int id)
        {
            int userId = User.GetUserId();
            var account =await accountService.GetAccountById(userId, id);
            if(account == null) return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "No accounts found",
                Errors = new List<string>
                            {
                                "User does not have any accounts"
                            }
            });
            return Ok(new ApiResponse<Accounts>
            {
                Success = true,
                Message= "Account retrieved successfull",
                Data = account
            });
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddAccount(AccountRequsetDto request)
        {
            int userId = User.GetUserId();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var account = await accountService.AddAccount(userId,ipAddress, request);
            if (account is null) return BadRequest();
            return Ok(new ApiResponse<AccountResponseDto>
            {
                Success = true,
                Message = "Account created successfully",
                Data = new AccountResponseDto
                {
                    Id = account.Id,
                    AccountNumber = account.AccountNumber,
                    Nickname = account.Nickname,
                    Balance = account.Balance,
                    Currency = account.Currency,
                    Status = account.Status
                }
            });
        }
        [HttpPut("{id:int}")]
        [Authorize]
        public async Task<ActionResult<Accounts>> UpdateAccount(int id, [FromBody] UpdateAccountDto request)
        {
            int userId = User.GetUserId();
            var result = await accountService.UpdateAccount(userId, request,id);
            if (result is null) return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message="Failed to update Account"
            });
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Account Updated successfuly"
            });

        }
        [HttpDelete("{id:int}")]
        [Authorize]
        public async Task<ActionResult<Accounts>> DeleteAccount(int id)
        {
            int userId = User.GetUserId();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await accountService.DeleteAccount(userId,ipAddress, id);
            if (result is null) return NotFound();
            return Ok(new ApiResponse<Accounts>
            {
                Success = true,
                Message = "Account Deleted Successfuly",
                Data = result
            });
        }
        [HttpPost("deposit")]
        [Authorize]
        public async Task<IActionResult> Deposit(DepositDto request) 
        {
            var resultvalid = await validator.ValidateAsync(request);

            if (!resultvalid.IsValid)
                return BadRequest(resultvalid.Errors);
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            int userId = User.GetUserId();
            var result = await accountService.Deposit(userId,ipAddress, request);
            if (result is false) return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "Validation failed",
                Errors = resultvalid.Errors
                        .Select(x => x.ErrorMessage)
                        .ToList()
            });
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "money deposit successfuly"
            });
        }
        [HttpPost("withdraw")]
        [Authorize]
        public async Task<IActionResult> Withdraw(WithdrawDto request)
        {
            int userId = User.GetUserId();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await accountService.Withdraw(userId,ipAddress, request);
            if (result is false) return BadRequest(new ApiResponse<object>
            {
                Success = false,
                Message = "money withdraw falid"
            });
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "money withdraw successfuly"
            });
        }
        [HttpPost("transfer")]
        [Authorize]
        public async Task<IActionResult> Transfer(TransferDto request)
        {
            var resultvalid = await transfervalidator.ValidateAsync(request);

            if (!resultvalid.IsValid)
                return BadRequest(resultvalid.Errors);
            int userId = User.GetUserId();
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
            var result = await accountService.Transfer(userId,ipAddress, request);
            if (result is false) return BadRequest();
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Transfer completed successfully"
            });
        }

    }
}
