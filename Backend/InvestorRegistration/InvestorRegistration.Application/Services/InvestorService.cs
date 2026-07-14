using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using InvestorRegistration.Application.DTOs;
using InvestorRegistration.Application.Interfaces;
using InvestorRegistration.Domain.Entities;
using InvestorRegistration.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace InvestorRegistration.Application.Services;

public class InvestorService : IInvestorService
{
    private readonly IInvestorRepository _repository;
    private readonly ILogger<InvestorService> _logger;
    public InvestorService(IInvestorRepository repository, ILogger<InvestorService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task RegisterInvestorAsync(InvestorRequestDto dto)
    {
        _logger.LogInformation("InvestorService-RegisterInvestorAsync: Creating Investor Object.");
        var investor = new Investor
        {
            InvestorId= Guid.NewGuid(),
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            LastName = dto.LastName,
            Gender=dto.Gender,
            Email = dto.Email,
            CountryName=dto.CountryName,
            Mobile = dto.Mobile,
            IdentityProofType = dto.IdentityProofType,
            IdentityProofNumber = dto.IdentityProofNumber,
            DateOfBirth = dto.DateOfBirth,
            CreatedOn=DateTime.Now,
            IsActive=true
        };
        _logger.LogInformation("InvestorService-RegisterInvestorAsync: Saving Investor in database.");
        await _repository.AddAsync(investor);
        _logger.LogInformation("InvestorService-RegisterInvestorAsync: Investor saved successfully.");
    }
     
    public async Task<List<InvestorResponseDto>> GetAllAsync()
    {

        _logger.LogInformation("InvestorService-GetAllAsync: Get All Investors from database.");
        var investors = await _repository.GetAllAsync();
        _logger.LogInformation("InvestorService-GetAllAsync: Investors List: " + investors);

        return investors.Select(x => new InvestorResponseDto
        {
            InvestorId = x.InvestorId,
            FirstName = x.FirstName,
            MiddleName = x.MiddleName,
            Gender=x.Gender,
            LastName = x.LastName,
            Email = x.Email,
            CountryName=x.CountryName,
            Mobile = x.Mobile,
            IdentityProofType = x.IdentityProofType,
            IdentityProofNumber = x.IdentityProofNumber,
            DateOfBirth=x.DateOfBirth
        }).ToList();
    }

    public async Task<InvestorResponseDto?> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("InvestorService-GetByIdAsync: Get Single Investors from database.");
        var investor = await _repository.GetByIdAsync(id);
        _logger.LogInformation("InvestorService-GetByIdAsync: Investors List: " + investor);

        if (investor == null)
            return null;

        return new InvestorResponseDto
        {
            InvestorId = investor.InvestorId,
            FirstName = investor.FirstName,
            MiddleName = investor.MiddleName,
            Gender = investor.Gender,
            LastName = investor.LastName,
            Email = investor.Email,
            CountryName= investor.CountryName,
            Mobile = investor.Mobile,
            IdentityProofType = investor.IdentityProofType,
            IdentityProofNumber = investor.IdentityProofNumber,
            DateOfBirth=investor.DateOfBirth
        };
    }

    public async Task UpdateInvestorAsync(Guid id, InvestorRequestDto dto)
    {
        _logger.LogInformation("InvestorService-UpdateInvestorAsync: Get Single Investors from database.");
        var investor = await _repository.GetByIdAsync(id);
        _logger.LogInformation("InvestorService-UpdateInvestorAsync: Investors List: " + investor);

        if (investor == null)
            throw new Exception("Investor not found.");

        _logger.LogInformation("InvestorService-UpdateInvestorAsync: Creating Investor Object to Update.");
        investor.FirstName = dto.FirstName;
        investor.MiddleName = dto.MiddleName;
        investor.LastName = dto.LastName;
        investor.Gender = dto.Gender;
        investor.Email = dto.Email;
        investor.CountryName = dto.CountryName;
        investor.Mobile = dto.Mobile;
        investor.IdentityProofType = dto.IdentityProofType;
        investor.IdentityProofNumber = dto.IdentityProofNumber;
        investor.DateOfBirth = dto.DateOfBirth;
        investor.ModifiedDate = DateTime.Now;
        _logger.LogInformation("InvestorService-UpdateInvestorAsync: Updating Investor in database.");
        await _repository.UpdateAsync(investor);
        _logger.LogInformation("InvestorService-UpdateInvestorAsync: Investor Updated Successfully in Database.");
    }

    public async Task DeleteInvestorAsync(Guid id)
    {
        _logger.LogInformation("InvestorService-DeleteInvestorAsync: Deleting Investor in database.");
        await _repository.DeleteAsync(id);
        _logger.LogInformation("InvestorService-DeleteInvestorAsync: Investor deleted Successfully in Database.");
    }
}