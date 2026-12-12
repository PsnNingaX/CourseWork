using System;

namespace CourseWork;

public class Enums
{
    public enum City
    {
        London,
        NewYork,
        Tokyo,
        Paris,
        Dubai,
        Beijing,
        Shanghai,
        Seoul,
        HonkKong,
        Istanbul,
        Madrid,
        Barselona,
        Lisbon,
        Rome,
        Amsterdam,
        Melbourne,
        CapeTown,
        Moscow,
        Budapest,
        Valencia
    }

    public enum PlaneManufactorer{
        Airbus,
        Boeing,
        Embraer,
        Comac
    }

    public enum AirCompany
    {
        Aeroflot,
        Emirates,
        QatarAirways,
        SingaporeAirlines
    }

    public enum Country
    {
        Australia, 
        Brazil, 
        Canada, 
        China,
        France,
        Germany, 
        India, 
        Iceland, 
        Indonesia, 
        Italy, 
        Japan, 
        Mexico, 
        Netherlands, 
        Nigeria, 
        Philippines, 
        Poland, 
        Portugal, 
        Russia, 
        Spain, 
        UnitedKingdom
    }
    public enum TicketClass
    {
        First,
        Business,
        Comfort,
        Economy
    }
    static public Dictionary<string,float> PricesForKm = new()
    {
        {"first",1200},{"buisness",400},{"comfort",200},{"economy",120}
    };
}
