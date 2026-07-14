using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using InvestorRegistration.Application.DTOs;
using InvestorRegistration.Application.Interfaces;

namespace InvestorRegistration.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvestorController : ControllerBase
{
    private readonly IInvestorService _investorService;
    private readonly ILogger<InvestorController> _logger;
    public InvestorController(IInvestorService investorService, ILogger<InvestorController> logger)
    {
        _investorService = investorService;
        _logger = logger;
    }


    [HttpPost]
    public async Task<IActionResult> RegisterInvestor(InvestorRequestDto dto)
    {
        _logger.LogInformation("InvestorController-RegisterInvestor:Investor registration started. Email: {Email}", dto.Email);
        try
        {
            await _investorService.RegisterInvestorAsync(dto);
            _logger.LogInformation("InvestorController-RegisterInvestor: Investor registered successfully. Email: {Email}", dto.Email);
            return Ok(new
            {
                message = "Investor Registered Successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while registering investor. Email: {Email}", dto.Email);

            return Ok(new
            {
                message = "Exception Occured. " + ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        _logger.LogInformation("InvestorController-GetAll: Get All Investors API called.");
        var investors = await _investorService.GetAllAsync();
        _logger.LogInformation("InvestorController-GetAll: Get All Investors API called successfully: " + investors);

        return Ok(investors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        _logger.LogInformation("InvestorController-GetById: Get Single Investors API called.");
        var investor = await _investorService.GetByIdAsync(id);
        _logger.LogInformation("InvestorController-GetById: Get Single Investors API called successfully: " + investor);

        if (investor == null)
            return NotFound(new
            {
                Message = $"Investor with Id: {id} not found."
            });

        return Ok(investor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvestor(Guid id, [FromBody] InvestorRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);
        _logger.LogInformation("InvestorController-UpdateInvestor: Get Single Investors service called.");
        var investor = await _investorService.GetByIdAsync(id);
        _logger.LogInformation("InvestorController-UpdateInvestor: Get Single Investors service called successfully: " + investor);

        if (investor == null)
            return NotFound(new
            {
                success = true,
                Message = $"Investor with Id: {id} not found."
            });

        _logger.LogInformation("InvestorController-UpdateInvestor: Update Investor service called.");
        await _investorService.UpdateInvestorAsync(id, dto);
        _logger.LogInformation("InvestorController-UpdateInvestor: Update Investor service called successfully.");

        return Ok(new
        {
            success = true,
            message = "Investor Updated Successfully"
        });
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvestor(Guid id)
    {
        _logger.LogInformation("InvestorController-DeleteInvestor: Get Single Investors service called.");
        var investor = await _investorService.GetByIdAsync(id);
        _logger.LogInformation("InvestorController-DeleteInvestor: Get Single Investors service called successfully: " + investor);


        if (investor == null)
            return NotFound(new
            {
                Message = $"Investor with Id: {id} not found."
            });

        _logger.LogInformation("InvestorController-DeleteInvestor: Delete Investor service called.");
        await _investorService.DeleteInvestorAsync(id);
        _logger.LogInformation("InvestorController-DeleteInvestor: Delete Investor service called successfully.");

        return Ok(new
        {
            Message = "Investor deleted successfully."
        });
    }
}
