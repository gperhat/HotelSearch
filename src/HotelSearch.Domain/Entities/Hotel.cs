using System;
using System.Collections.Generic;
using System.Text;
using HotelSearch.Domain.Common;
using HotelSearch.Domain.ValueObjects;

namespace HotelSearch.Domain.Entities;

public sealed class Hotel : Entity
{
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public GeoLocation Location { get; private set; }

    public Hotel()
    {
        // for ORM / serializers
    }

    private Hotel(Guid id, string name, decimal price, GeoLocation location) : base(id)
    {
        SetName(name);
        SetPrice(price);
        Location = location ?? throw new ArgumentNullException(nameof(location));
    }

    public static Hotel Create(string name, decimal price, GeoLocation location)
        => new(Guid.NewGuid(), name, price, location);

    public void Update(string name, decimal price, GeoLocation location)
    {
        SetName(name);
        SetPrice(price);
        Location = location ?? throw new ArgumentNullException(nameof(location));
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Hotel name is required.", nameof(name));

        if (name.Length > 200)
            throw new ArgumentException("Hotel name is too long.", nameof(name));

        Name = name.Trim();
    }

    private void SetPrice(decimal price)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");

        Price = price;
    }
}
