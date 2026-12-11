using System;
using System.Numerics;
using System.Security.Authentication;
using System.Data;

namespace CourseWork;

public class Flight
{
    public Airport ArrivalAirport;
    public Airport DepartureAirport;
    public DateTime ArrivalTime;
    public DateTime DepartureTime;
    public Plane Plane;

    public Flight(Airport arrivalAirport,Airport departureAirport,DateTime arrivalTime, DateTime departureTime, Plane plane)
    {
        ArrivalAirport = arrivalAirport;
        DepartureAirport = departureAirport;
        ArrivalTime = arrivalTime;
        DepartureTime = departureTime;
        Plane = plane;
    }

    public string GetShortInfo()
    {
        return $"{DepartureAirport.City} {DepartureTime.ToString("MM/dd/yyyy HH:mm")} - {DepartureAirport.City} {ArrivalTime.ToString("MM/dd/yyyy HH:mm")}";
    }


    
}
