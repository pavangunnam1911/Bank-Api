using Bank_Api.DTOs;
using Bank_Api.Models;
using Bank_Api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/{bankId}/staff")]
public class StaffController : ControllerBase
{
    private readonly BankStore store;

    public StaffController(BankStore store)
    {
        this.store = store;
    }

    [HttpPost("create")]
    public IActionResult CreateStaff(string bankId, CreateAccountDto dto)
    {
        if (!store.AllBanks.TryGetValue(bankId, out var bank))
        {
            return NotFound("Bank not found");
        }

        if (string.IsNullOrWhiteSpace(dto.Username) || dto.Username.Length < 4)
        {
            return BadRequest("Username must be at least 4 characters long.");
        }

        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8 || !dto.Password.Any(char.IsUpper) || !dto.Password.Any(char.IsLower) || !dto.Password.Any(char.IsDigit))
        {
            return BadRequest("Password must be at least 8 characters long, contain 1 uppercase letter, 1 lowercase letter, and 1 digit.");
        }

        var service = new BankService(bank, store.AllBanks);
        var result = service.CreateStaff(dto.Username, dto.Password);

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

        return service.ValidateStaff(dto.Username, dto.Password)
            ? Ok("Login successful")
            : Unauthorized("Invalid credentials");
    }
}
