using System;
using System.Numerics;
using System.Security.Authentication;
using System.Data;

namespace CourseWork;

public class Flight
{
    public Airport ArrivalAirport;
    public Airport DepartureAirport;
    public DateTime ArrivalTime; // автовычисляемое
    public DateTime DepartureTime; 

    public float RouteLenghtKilometers;
    public Plane Plane;

    public Flight(Airport arrivalAirport,Airport departureAirport,DateTime departureTime,float routeLenghtKilometers, Plane plane)
    {
        ArrivalAirport = arrivalAirport;
        DepartureAirport = departureAirport;
        DepartureTime = departureTime;
        RouteLenghtKilometers = routeLenghtKilometers;
        Plane = plane;
        ArrivalTime = departureTime.AddHours(RouteLenghtKilometers / Plane.EstimateSpeed);
    }

    public List<float> GetPricesForFlight()
    {
        return new List<float>(){RouteLenghtKilometers * Enums.PricesForKm["first"],RouteLenghtKilometers * Enums.PricesForKm["buisness"],
        RouteLenghtKilometers * Enums.PricesForKm["comfort"],RouteLenghtKilometers * Enums.PricesForKm["economy"]};
    }

    
    
}
