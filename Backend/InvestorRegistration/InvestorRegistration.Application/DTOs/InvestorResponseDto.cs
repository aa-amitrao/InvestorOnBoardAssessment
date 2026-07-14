using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvestorRegistration.Application.DTOs;

public class InvestorResponseDto
{
    public Guid InvestorId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string IdentityProofType { get; set; } = string.Empty;
    public string IdentityProofNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
}