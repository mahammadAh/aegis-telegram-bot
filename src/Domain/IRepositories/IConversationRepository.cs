using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IConversationRepository
{
    Task<Guid> CreateAsync(Conversation conversation);

} 