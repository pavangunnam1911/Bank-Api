using Bank_Api.DTOs;
using Bank_Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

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
        if (string.IsNullOrWhiteSpace(dto.BankName) || dto.BankName.Length < 3 || !Regex.IsMatch(dto.BankName, @"^[a-zA-Z]+$"))
        {
            return BadRequest("Bank name must be at least 3 characters and contain only alphabetic characters.");
        }

        if (string.IsNullOrWhiteSpace(dto.BankCountry) || dto.BankCountry.Length < 3 || !Regex.IsMatch(dto.BankCountry, @"^[a-zA-Z]+$"))
        {
            return BadRequest("Country name must be at least 3 characters and contain only alphabetic characters.");
        }

        if (string.IsNullOrWhiteSpace(dto.BankAddress))
        {
            return BadRequest("Bank address cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(dto.RTGSother) || !int.TryParse(dto.RTGSother, out var rtgs) || rtgs < 0 || rtgs > 100)
        {
            return BadRequest("RTGS must be a number between 0 and 100.");
        }

        if (string.IsNullOrWhiteSpace(dto.IMPSother) || !int.TryParse(dto.IMPSother, out var imps) || imps < 0 || imps > 100)
        {
            return BadRequest("IMPS must be a number between 0 and 100.");
        }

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
