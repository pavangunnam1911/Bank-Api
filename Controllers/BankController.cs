using Microsoft.AspNetCore.Mvc;
using Bank_Api.Models;
using Bank_Api.DTOs;
using Bank_Api.Services;

[ApiController]
[Route("api/banks")]
public class BankController : ControllerBase
{
    private readonly BankStore store;

    public BankController(BankStore store)
    {
        this.store = store;
    }

    [HttpPost("create")]
    public IActionResult CreateBank(CreateBankDto dto)
    {
        Bank bank = new Bank(dto.BankName, dto.BankCountry, dto.BankAddress, dto.RTGSother, dto.IMPSother);
        store.AllBanks.Add(bank.BankId, bank);

        return Ok(bank);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(store.AllBanks.Values);
    }
}
