using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using HotelSearch.Domain.ValueObjects;
using MediatR;

namespace HotelSearch.Application.Hotels.Commands.CreateHotel;

public class CreateHotelCommandHandler : IRequestHandler<CreateHotelCommand, Guid>
{
    private readonly IHotelRepository _repository;

    public CreateHotelCommandHandler(IHotelRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(CreateHotelCommand request, CancellationToken cancellationToken)
    {
        var location = GeoLocation.Create(request.Latitude, request.Longitude);
        var hotel = Hotel.Create(request.Name, request.Price, location);

        await _repository.AddAsync(hotel);

        return hotel.Id;
    }
}