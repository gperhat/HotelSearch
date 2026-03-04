using HotelSearch.Application.Hotels.Commands.CreateHotel;
using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using HotelSearch.Domain.ValueObjects;
using Moq;

public class CreateHotelCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateHotel()
    {
        var repo = new Mock<IHotelRepository>();
        var handler = new CreateHotelCommandHandler(repo.Object);

        var command = new CreateHotelCommand("Test", 100, 45.0, 15.0);

        var id = await handler.Handle(command, default);

        repo.Verify(r => r.AddAsync(It.IsAny<Hotel>()), Times.Once);
        Assert.NotEqual(Guid.Empty, id);
    }
}