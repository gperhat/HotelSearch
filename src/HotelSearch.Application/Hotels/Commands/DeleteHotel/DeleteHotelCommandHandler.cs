using HotelSearch.Application.Interfaces;
using MediatR;

namespace HotelSearch.Application.Hotels.Commands.DeleteHotel;

public class DeleteHotelCommandHandler : IRequestHandler<DeleteHotelCommand>
{
    private readonly IHotelRepository _repository;

    public DeleteHotelCommandHandler(IHotelRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteHotelCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.Id);
        return Unit.Value;
    }

    Task IRequestHandler<DeleteHotelCommand>.Handle(DeleteHotelCommand request, CancellationToken cancellationToken)
    {
        return Handle(request, cancellationToken);
    }
}