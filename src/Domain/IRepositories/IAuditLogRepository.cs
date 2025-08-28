using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IAuditLogRepository
{
    Task<Guid> CreateAsync(AuditLog auditLog);

} 