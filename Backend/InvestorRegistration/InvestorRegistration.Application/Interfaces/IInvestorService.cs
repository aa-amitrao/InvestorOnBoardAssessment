using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InvestorRegistration.Application.DTOs;

namespace InvestorRegistration.Application.Interfaces;

public interface IInvestorService
{
    Task RegisterInvestorAsync(InvestorRequestDto dto);

    Task<List<InvestorResponseDto>> GetAllAsync();

    Task<InvestorResponseDto?> GetByIdAsync(Guid id);

    Task UpdateInvestorAsync(Guid id, InvestorRequestDto dto);

    Task DeleteInvestorAsync(Guid id);
}