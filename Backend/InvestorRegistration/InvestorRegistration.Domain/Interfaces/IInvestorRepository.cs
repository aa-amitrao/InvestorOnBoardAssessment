using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using InvestorRegistration.Domain.Entities;

namespace InvestorRegistration.Domain.Interfaces;

public interface IInvestorRepository
{
    Task AddAsync(Investor investor);

    Task<List<Investor>> GetAllAsync();

    Task<Investor?> GetByIdAsync(Guid id);

    Task UpdateAsync(Investor investor);

    Task DeleteAsync(Guid id);
}