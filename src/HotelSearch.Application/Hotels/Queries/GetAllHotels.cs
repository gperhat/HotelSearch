using HotelSearch.Domain.Entities;
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.GetAllHotels;

public record GetAllHotelsQuery() : IRequest<List<Hotel>>;