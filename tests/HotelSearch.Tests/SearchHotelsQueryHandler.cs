using HotelSearch.Application.Hotels.Queries.SearchHotels;
using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using HotelSearch.Domain.Services;
using HotelSearch.Domain.ValueObjects;
using Moq;

public class SearchHotelsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnPagedResults()
    {
        var repo = new Mock<IHotelRepository>();
        var distance = new HaversineDistanceCalculator();

        repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Hotel>
        {
            Hotel.Create("A", 50, GeoLocation.Create(45, 15)),
            Hotel.Create("B", 100, GeoLocation.Create(46, 16))
        });

        var handler = new SearchHotelsQueryHandler(repo.Object, distance);

        var query = new SearchHotelsQuery(45, 15, 1, 10);

        var result = await handler.Handle(query, default);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.NotEmpty(result.Items);
    }
}