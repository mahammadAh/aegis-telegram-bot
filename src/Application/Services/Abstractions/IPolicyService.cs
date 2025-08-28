using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IPolicyService
{
    Task<byte []> GeneratePdfAsync(User user);
}