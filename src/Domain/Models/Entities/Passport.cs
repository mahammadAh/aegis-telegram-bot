using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class Passport : BaseModel
{
    public string GivenNames { get; set; }
    public string Surname { get; set; }
    public string DateOfBirth { get; set; }
    public string PlaceOfBirth { get; set; }
    public string Gender { get; set; }
    public string IdNumber { get; set; }
    public string CountryCode { get; set; }
    public string DateOfIssue { get; set; }
    public string ExpiryDate { get; set; }
}