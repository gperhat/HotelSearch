using System;
using System.Collections.Generic;
using System.Text;

public record HotelSearchResultDto(
    Guid Id,
    string Name,
    decimal Price,
    double DistanceInKm
);