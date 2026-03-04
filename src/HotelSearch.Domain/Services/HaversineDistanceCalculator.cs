using System;
using System.Collections.Generic;
using System.Text;

using HotelSearch.Domain.ValueObjects;

namespace HotelSearch.Domain.Services;

public sealed class HaversineDistanceCalculator : IDistanceCalculator
{
    private const double EarthRadiusKm = 6371.0;

    public double CalculateDistanceInKilometers(GeoLocation from, GeoLocation to)
    {
        var lat1Rad = DegreesToRadians(from.Latitude);
        var lat2Rad = DegreesToRadians(to.Latitude);
        var deltaLat = DegreesToRadians(to.Latitude - from.Latitude);
        var deltaLon = DegreesToRadians(to.Longitude - from.Longitude);

        var a = Math.Sin(deltaLat / 2) * Math.Sin(deltaLat / 2) +
                Math.Cos(lat1Rad) * Math.Cos(lat2Rad) *
                Math.Sin(deltaLon / 2) * Math.Sin(deltaLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return EarthRadiusKm * c;
    }

    private static double DegreesToRadians(double degrees)
        => degrees * Math.PI / 180.0;
}