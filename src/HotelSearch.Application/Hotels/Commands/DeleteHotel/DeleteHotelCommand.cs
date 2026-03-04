using MediatR;

namespace HotelSearch.Application.Hotels.Commands.DeleteHotel;

public record DeleteHotelCommand(Guid Id) : IRequest;
