using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IPassportRepository
{
    Task<Guid> CreateAsync(Passport passport);
    
    Task<Passport> GetByIdAsync(Guid id);
    Task<Guid> UpdateAsync(Passport passport);
    Task DeleteAsync(Guid id);

}