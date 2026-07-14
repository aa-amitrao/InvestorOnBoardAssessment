using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using InvestorRegistration.Domain.Entities;
using InvestorRegistration.Domain.Interfaces;
using InvestorRegistration.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InvestorRegistration.Infrastructure.Repositories;

public class InvestorRepository : IInvestorRepository
{
    private readonly ApplicationDbContext _context;

    public InvestorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Investor investor)
    {
        await _context.Investors.AddAsync(investor);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Investor>> GetAllAsync()
    {
        return await _context.Investors.ToListAsync();
    }

    public async Task<Investor?> GetByIdAsync(Guid id)
    {
        return await _context.Investors
            .FirstOrDefaultAsync(x => x.InvestorId == id);
    }

    public async Task UpdateAsync(Investor investor)
    {
        _context.Investors.Update(investor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var investor = await _context.Investors.FindAsync(id);

        if (investor != null)
        {
            _context.Investors.Remove(investor);
            await _context.SaveChangesAsync();
        }
    }
}