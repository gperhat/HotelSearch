using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Services;
using HotelSearch.Domain.ValueObjects;
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.SearchHotels;

public class SearchHotelsQueryHandler
    : IRequestHandler<SearchHotelsQuery, PagedResult<HotelSearchResultDto>>
{
    private readonly IHotelRepository _repository;
    private readonly IDistanceCalculator _distanceCalculator;

    public SearchHotelsQueryHandler(
        IHotelRepository repository,
        IDistanceCalculator distanceCalculator)
    {
        _repository = repository;
        _distanceCalculator = distanceCalculator;
    }

    public async Task<PagedResult<HotelSearchResultDto>> Handle(
        SearchHotelsQuery request,
        CancellationToken cancellationToken)
    {
        var userLocation = GeoLocation.Create(request.Latitude, request.Longitude);
        var hotels = await _repository.GetAllAsync();

        var results = hotels
            .Select(hotel =>
            {
                var distance = _distanceCalculator.CalculateDistanceInKilometers(
                    userLocation, hotel.Location);

                return new HotelSearchResultDto(
                    hotel.Id,
                    hotel.Name,
                    hotel.Price,
                    Math.Round(distance, 2)
                );
            })
            .OrderBy(h => h.Price)
            .ThenBy(h => h.DistanceInKm)
            .ToList();

        var totalCount = results.Count;

        var pagedItems = results
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        return new PagedResult<HotelSearchResultDto>(
            pagedItems,
            totalCount,
            request.Page,
            request.PageSize
        );
    }
}