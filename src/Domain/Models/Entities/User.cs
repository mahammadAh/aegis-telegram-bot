using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class User : BaseModel
{
    public long ChatId { get; set; } 
    public string State { get; set; } = "None";
    public string PassportFilePath { get; set; }
    public string VrcFilePath { get; set; }
    
    public Guid PassportId { get; set; }
    
    public Guid VRCId { get; set; }
    
    public string PdfPath { get; set; }
}