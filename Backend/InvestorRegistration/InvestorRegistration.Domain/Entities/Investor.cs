using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvestorRegistration.Domain.Entities;

public class Investor
{
    //[Column("InvestorId")]
    public Guid InvestorId { get; set; }
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public string Gender { get; set; }
    public string Email { get; set; }
    public string CountryName { get; set; }
    public string Mobile { get; set; }
    public string IdentityProofType { get; set; }
    public string IdentityProofNumber { get; set; }
    public DateTime DateOfBirth { get; set; }
    public Boolean? IsActive { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedOn { get; set; }
    public string? ModifiedBy { get; set; } 
    public DateTime? ModifiedDate { get; set; } 
    public string? DeactivationBy { get; set; }
    public DateTime? DeactivationDate { get; set; } 

}