using MediatR;

namespace HotelSearch.Application.Hotels.Commands.UpdateHotel;

public record UpdateHotelCommand(
    Guid Id,
    string Name,
    decimal Price,
    double Latitude,
    double Longitude
) : IRequest;