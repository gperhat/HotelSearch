using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.GetHotelById;

public class GetHotelByIdQueryHandler : IRequestHandler<GetHotelByIdQuery, Hotel?>
{
    private readonly IHotelRepository _repository;

    public GetHotelByIdQueryHandler(IHotelRepository repository)
    {
        _repository = repository;
    }

    public Task<Hotel?> Handle(GetHotelByIdQuery request, CancellationToken cancellationToken)
        => _repository.GetByIdAsync(request.Id);
}