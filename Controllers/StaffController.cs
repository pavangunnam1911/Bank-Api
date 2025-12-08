using Microsoft.AspNetCore.Mvc;
using Bank_Api.Models;
using Bank_Api.Services;
using Bank_Api.DTOs;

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