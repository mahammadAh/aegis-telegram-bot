using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IAiChatService
{
    Task<string> AskAsync(string prompt);
    Task<string> AskAsync(string prompt, Guid? userId);
    Task<string> GeneratePolicyTextAsync(Passport passport, VRC vrc);
}