using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IPhotoService
{
    public Task UploadPhotoAsync(User user, byte[] fileBytes);
    
    public Task<string> ExtractDataFromPhotoAsync(User user);

    public Task<string> ConfirmPhoto(User user);

    public Task<string> RetryUploadPhoto(User user);
}