using System;

namespace CourseWork;

public class Ticket
{
    public Passenger Passenger;
    public Enums.TicketClass Class {get;}
    public Flight Flight;

    public Ticket(Enums.TicketClass ticketClass, Passenger passenger,Flight flight)
    {
        Passenger = passenger;
        Class = ticketClass;
        flight = Flight;
    }
}
