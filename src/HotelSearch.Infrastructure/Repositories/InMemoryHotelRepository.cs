using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Entities;
using HotelSearch.Domain.ValueObjects;

namespace HotelSearch.Infrastructure.Repositories;

public class InMemoryHotelRepository : IHotelRepository
{
    private readonly List<Hotel> _hotels;

    public InMemoryHotelRepository()
    {
        _hotels = new List<Hotel>
        {
            Hotel.Create("Valamar Parentino Hotel", 150, GeoLocation.Create(45.2270, 13.5950)),
            Hotel.Create("Hotel Lone Rovinj", 220, GeoLocation.Create(45.0800, 13.6400)),
            Hotel.Create("Park Plaza Histria Pula", 180, GeoLocation.Create(44.8460, 13.8500)),
            Hotel.Create("Hotel Dubrovnik Palace", 250, GeoLocation.Create(42.6500, 18.0700)),
            Hotel.Create("Esplanade Zagreb Hotel", 200, GeoLocation.Create(45.8070, 15.9780)),
            Hotel.Create("Falkensteiner Hotel Borik Zadar", 170, GeoLocation.Create(44.1340, 15.2200)),
            Hotel.Create("Amadria Park Hotel Jure Šibenik", 160, GeoLocation.Create(43.7000, 15.8950)),
            Hotel.Create("Le Méridien Lav Split", 230, GeoLocation.Create(43.4900, 16.5300)),
            Hotel.Create("Hotel Ambasador Opatija", 190, GeoLocation.Create(45.3370, 14.3050)),
            Hotel.Create("Hotel Bellevue Mali Lošinj", 240, GeoLocation.Create(44.5400, 14.4700))
        };
    }

    public Task<Hotel?> GetByIdAsync(Guid id)
        => Task.FromResult(_hotels.FirstOrDefault(h => h.Id == id));

    public Task<List<Hotel>> GetAllAsync()
        => Task.FromResult(_hotels.ToList());

    public Task AddAsync(Hotel hotel)
    {
        _hotels.Add(hotel);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Hotel hotel)
    {
        var index = _hotels.FindIndex(h => h.Id == hotel.Id);
        if (index != -1)
            _hotels[index] = hotel;

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        var hotel = _hotels.FirstOrDefault(h => h.Id == id);
        if (hotel != null)
            _hotels.Remove(hotel);

        return Task.CompletedTask;
    }
}