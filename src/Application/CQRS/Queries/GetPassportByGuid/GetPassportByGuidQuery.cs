using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Queries.GetPassportByGuid;


public record GetPassportByGuidQuery(Guid id) : IRequest<Passport>;