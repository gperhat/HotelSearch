
using MediatR;

namespace HotelSearch.Application.Hotels.Queries.SearchHotels;

public record SearchHotelsQuery(
    double Latitude,
    double Longitude,
    int Page,
    int PageSize
) : IRequest<PagedResult<HotelSearchResultDto>>;