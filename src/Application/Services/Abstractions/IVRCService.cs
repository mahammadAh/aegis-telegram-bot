using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IVRCService
{
    Task AddUserVRC(User user, VRC vrc);
}