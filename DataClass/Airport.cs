using System;
using Spectre.Console;

namespace CourseWork;

public class Airport
{
    public Enums.City City {get;set;}

    public Airport(Enums.City city)
    {
        City=city;
    }
    

}
