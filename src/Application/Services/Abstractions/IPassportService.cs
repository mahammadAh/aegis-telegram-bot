using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IPassportService
{
    Task AddUserPassport(User user, Passport passport);
}