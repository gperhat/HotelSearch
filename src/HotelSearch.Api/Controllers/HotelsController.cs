using HotelSearch.Application.Hotels.Commands.CreateHotel;
using HotelSearch.Application.Hotels.Commands.DeleteHotel;
using HotelSearch.Application.Hotels.Commands.UpdateHotel;
using HotelSearch.Application.Hotels.Queries.GetAllHotels;
using HotelSearch.Application.Hotels.Queries.GetHotelById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HotelSearch.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly IMediator _mediator;

    public HotelsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var hotels = await _mediator.Send(new GetAllHotelsQuery());
        return Ok(hotels);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var hotel = await _mediator.Send(new GetHotelByIdQuery(id));
        return hotel is null ? NotFound() : Ok(hotel);
    }

    public record CreateHotelRequest(string Name, decimal Price, double Latitude, double Longitude);

    [HttpPost]
    public async Task<IActionResult> Create(CreateHotelRequest request)
    {
        var id = await _mediator.Send(new CreateHotelCommand(
            request.Name,
            request.Price,
            request.Latitude,
            request.Longitude
        ));

        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    public record UpdateHotelRequest(string Name, decimal Price, double Latitude, double Longitude);

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateHotelRequest request)
    {
        await _mediator.Send(new UpdateHotelCommand(
            id,
            request.Name,
            request.Price,
            request.Latitude,
            request.Longitude
        ));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _mediator.Send(new DeleteHotelCommand(id));
        return NoContent();
    }
}