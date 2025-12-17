using Microsoft.AspNetCore.Mvc;
using Bank_Api.DTOs;
using Bank_Api.Services;
using Bank_Api.Models;

[ApiController]
[Route("api/{bankId}/accounts")]
public class AccountController : ControllerBase
{
    private readonly BankStore store;

    public AccountController(BankStore store)
    {
        this.store = store;
    }

    [HttpPost("create")]
    public IActionResult Create(string bankId, CreateAccountDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        var service = new BankService(bank, store.AllBanks);

        var result = service.CreateAccountHolder(bank.BankName, dto.Username, dto.Password);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);
    }

    [HttpPost("login")]
    public IActionResult Login(string bankId, LoginDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }
        var service = new BankService(bank, store.AllBanks);

        return service.ValidateAccountHolder(dto.Username, dto.Password)
            ? Ok("Login successful")
            : Unauthorized("Invalid credentials");
    }

    [HttpGet("{username}/balance")]
    public IActionResult Balance(string bankId, string username)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }
        if (!bank.AccountHolders.ContainsKey(username))
        {
            return NotFound("Account not found");
        }

        return Ok(new { balance = bank.AccountHolders[username].Balance });
    }

    [HttpPatch("update")]

    public IActionResult Update(string bankId, UpdateAccountDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        var service = new BankService(bank, store.AllBanks);

        var result = service.UpdateAccount(dto.OldUsername, dto.NewUsername, dto.NewPassword);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);
    }

    [HttpDelete("Delete")]

    public IActionResult Delete(string bankId,DeleteAccountDTO dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        var service = new BankService(bank, store.AllBanks);

        var result = service.DeleteAccount(dto.username);

        return result.Item1 ? Ok(result.Item2) : BadRequest(result.Item2);

    }


    
}
