using System;
using Spectre.Console;

namespace CourseWork;

public class Filter
{
    public List<Enums.City> Destinations = new();

    public List<DateTime> Dates = new();

    public void WriteCurrent()
    {
        AnsiConsole.Markup($"[blue]Выбранные города:[/]");
        foreach(Enums.City city in Destinations)
        {
            AnsiConsole.Markup(" ");
            AnsiConsole.Markup($"[blue]{city.ToString()}[/]");
        }
        AnsiConsole.WriteLine("\n");
        AnsiConsole.Markup($"[blue]Выбранные даты:[/]");
        foreach(DateTime date in Dates)
        {
            AnsiConsole.Markup(" ");
            AnsiConsole.Markup($"[blue]{date.Day}[/]");
        }
        AnsiConsole.WriteLine("\n");

    }

    public bool isEmpty()
    {
        return Destinations.Count == 0 && Dates.Count == 0;
    }

    public void Add(Enums.City city)
    {
        Destinations.Add(city);
        
    }
    public void Add(DateTime date)
    {
        Dates.Add(date);
    }
    public bool Contain(DateTime date)
    {
        return Dates.Contains(date);
    }
    public bool Contain(Enums.City city)
    {
        return Destinations.Contains(city);
    }
}
