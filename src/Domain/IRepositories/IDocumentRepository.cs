using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IDocumentRepository
{
    Task<Guid> CreateAsync(Document document);

} 