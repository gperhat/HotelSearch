using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.GetAllHotels;

public class GetAllHotelsQueryHandler : IRequestHandler<GetAllHotelsQuery, List<Hotel>>
{
    private readonly IHotelRepository _repository;

    public GetAllHotelsQueryHandler(IHotelRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Hotel>> Handle(GetAllHotelsQuery request, CancellationToken cancellationToken)
        => _repository.GetAllAsync();
}