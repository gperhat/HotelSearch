using System;
using System.Collections.Generic;
using System.Text;
using HotelSearch.Application.Interfaces;
using HotelSearch.Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using HotelSearch.Infrastructure.Repositories;

namespace HotelSearch.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IHotelRepository, InMemoryHotelRepository>();
        services.AddSingleton<IDistanceCalculator, HaversineDistanceCalculator>();

        return services;
    }
}