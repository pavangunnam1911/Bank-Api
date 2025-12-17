using Bank_Api.DTOs;
using Bank_Api.Models;
using Bank_Api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/{bankId}/transactions")]
public class TransactionController : ControllerBase
{
    private readonly BankStore store;

    public TransactionController(BankStore store)
    {
        this.store = store;
    }

    [HttpPost("deposit")]
    public IActionResult Deposit(string bankId, DepositDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        if (dto.Amount <= 0)
        {
            return BadRequest("Deposit amount must be greater than 0.");
        }

        BankService service = new(bank, store.AllBanks);
        var result = service.Deposit(dto.Username, dto.Currency, dto.Amount);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);
    }

    [HttpPost("withdraw")]
    public IActionResult Withdraw(string bankId, WithdrawDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        if (dto.Amount <= 0)
        {
            return BadRequest("Withdrawal amount must be greater than 0.");
        }

        BankService service = new(bank, store.AllBanks);
        var result = service.Withdraw(dto.Username, dto.Amount);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);
    }

    [HttpPost("transfer")]
    public IActionResult Transfer(string bankId, TransferDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        if (dto.Amount <= 0)
        {
            return BadRequest("Transfer amount must be greater than 0.");
        }

        var service = new BankService(bank, store.AllBanks);
        var result = service.Transfer(dto.Sender, dto.Receiver, dto.Amount, dto.TransferType);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);
    }

    [HttpGet("{username}")]
    public IActionResult UserTransactions(string bankId, string username)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        var service = new BankService(bank, store.AllBanks);

        return Ok(service.GetUserTransactions(username));
    }
}
