using MediatR;

namespace HotelSearch.Application.Hotels.Commands.CreateHotel;

public record CreateHotelCommand(
    string Name,
    decimal Price,
    double Latitude,
    double Longitude
) : IRequest<Guid>;