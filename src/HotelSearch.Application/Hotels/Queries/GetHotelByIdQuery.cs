using HotelSearch.Domain.Entities;
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.GetHotelById;

public record GetHotelByIdQuery(Guid Id) : IRequest<Hotel?>;