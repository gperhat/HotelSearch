
using HotelSearch.Api.Validators;
using HotelSearch.Application.Hotels.Queries.SearchHotels;

using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HotelSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator)
    {
        ArgumentNullException.ThrowIfNull(mediator);

        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchQuery query)
    {
        var result = await _mediator.Send(new SearchHotelsQuery(
            query.Latitude,
            query.Longitude,
            query.Page,
            query.PageSize
        ));

        return Ok(result);
    }
}