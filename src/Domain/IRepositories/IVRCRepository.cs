using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IVRCRepository
{
    Task<Guid> CreateAsync(VRC vrc);
    
    Task<VRC> GetByIdAsync(Guid id);
    Task<Guid> UpdateAsync(VRC vrc);
    Task DeleteAsync(Guid id);

}