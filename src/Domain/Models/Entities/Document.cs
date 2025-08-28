using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class Document : BaseModel
{
    public Guid UserId { get; set; }
    public string DocumentType { get; set; } // 'Passport', 'VRC'
    public string FilePath { get; set; }
    public string FileName { get; set; }
    public long FileSize { get; set; }
    public DateTime UploadDate { get; set; }
} 