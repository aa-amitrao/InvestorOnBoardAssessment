using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using InvestorRegistration.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvestorRegistration.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Investor> Investors { get; set; }
}
