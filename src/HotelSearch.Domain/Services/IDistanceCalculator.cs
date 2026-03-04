using System;
using System.Collections.Generic;
using System.Text;

using HotelSearch.Domain.ValueObjects;

namespace HotelSearch.Domain.Services;

public interface IDistanceCalculator
{
    /// <summary>
    /// Returns distance in kilometers between two geo locations.
    /// </summary>
    double CalculateDistanceInKilometers(GeoLocation from, GeoLocation to);
}
