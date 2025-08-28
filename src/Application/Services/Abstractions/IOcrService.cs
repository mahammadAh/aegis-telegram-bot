using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IOcrService
{
    Task<Passport> ExtractDataFromPassportAsync(string filePath);
    
    Task<VRC> ExtractDataFromVRCAsync(string filePath);
    
}