using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.ValueObjects;
using MediatR;

namespace HotelSearch.Application.Hotels.Commands.UpdateHotel;

public class UpdateHotelCommandHandler : IRequestHandler<UpdateHotelCommand>
{
    private readonly IHotelRepository _repository;

    public UpdateHotelCommandHandler(IHotelRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
    {
        var hotel = await _repository.GetByIdAsync(request.Id);
        if (hotel is null)
            throw new KeyNotFoundException("Hotel not found.");

        var location = GeoLocation.Create(request.Latitude, request.Longitude);
        hotel.Update(request.Name, request.Price, location);

        await _repository.UpdateAsync(hotel);

        return Unit.Value;
    }

    Task IRequestHandler<UpdateHotelCommand>.Handle(UpdateHotelCommand request, CancellationToken cancellationToken)
    {
        return Handle(request, cancellationToken);
    }
}