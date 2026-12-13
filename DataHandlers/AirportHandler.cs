using System;
using Spectre.Console;

namespace CourseWork.DataHandlers;

public class AirportHandler: IDataHandler
{

    private  FlightHandler flightHandler => (FlightHandler)Program.DataHandlersRegistry["flights"];
    public List<Airport> items = new();

    public string filename {get;set;}

    public AirportHandler()
    {
        filename = "airports";
    }

    public void SaveToFile()
    {
        int lines_count = Count();
        string[] lines = new string[lines_count];
        int i = 0;
        foreach(Airport airport in items)
        {
            string line = $"{airport.City};";
            lines[i] = line;
            i++;
        }
        FileManager.SaveToFile(filename,lines);
    }
    public void LoadFromFile()
    {
        string[] lines = FileManager.LoadFromFile(filename);
        if (lines==null) return;
        foreach(string line in lines)
        {
            if (line.Trim() == "") continue;
            var splited = line.Split(";");
            items.Add(new Airport((Enums.City)Enum.Parse(typeof(Enums.City),splited[0])));
        }
    }

    public void Add(int update_index = -1)
    {
        
        Enums.City? CityToAdd = null;
        bool exit = false;
        while (!exit)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("city",$"[blue]Город : {(CityToAdd.HasValue ? CityToAdd.Value.ToString():"Не указано")}[/]"),
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "city":
                {
                    options = new OptionList(new List<Option>());
                    foreach(string city in Enum.GetNames(typeof(Enums.City)))
                    {
                        options.Add(new Option(city,$"[blue]{city}[/]"));
                    }

                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    choice_id_view = options.Convert(choice);
                    CityToAdd = (Enums.City)Enum.Parse(typeof(Enums.City),choice_id_view);
                    break;
                }
                case "enter":
                {
                    if (CityToAdd != null)
                    {
                        if (update_index >= 0 && update_index < items.Count())
                        {
                            items[update_index] = new Airport(CityToAdd.Value);
                            exit = true;
                        }
                        else
                        {
                            items.Add(new Airport(CityToAdd.Value)); 
                            exit = true;
                        }
                        
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red] Не все поля выбраны![/]");
                    }

                    break;
                }
                case "exit":
                {
                    exit = true;
                    break;
                }

            }

        }
    }
    public void Delete()
    {
        int index = AnsiConsole.Ask<int>("[blue]Введите номер удаляемого обьекта[/]:") - 1;
        if (index >= 0 && index < items.Count())
        {
            foreach(Flight flight in flightHandler.items)
            {
                if (flight.ArrivalAirport == items[index])
                {
                    flight.ArrivalAirport = null;
                }
                if (flight.DepartureAirport == items[index])
                {
                    flight.DepartureAirport = null;
                }
            }
            items.RemoveAt(index);
            flightHandler.SaveToFile();
        }
        
        else
        {
            AnsiConsole.MarkupLine($"[red]Такого обьекта не существует![/]");
            return;
        }
    }
    public void Update()
    {
        int index = AnsiConsole.Ask<int>("[blue]Введите номер обновляемого обьекта[/]:") - 1;
        if (index >= 0 && index < items.Count())
        {
            this.Add(index);
            return;
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]Такого обьекта не существует![/]");
            return;
        }
    }

    public int Count()
    {
        return items.Count();
    }

    public void WriteTable(int page_rows_max,int start_row)
    {
        int written_rows = 0;
        if (items.Count > 0)
        {
            var table_airports = new Table();
            table_airports.Border(TableBorder.SimpleHeavy);
            table_airports.AddColumn("№");
            table_airports.AddColumn("Город");
            for (int i = start_row - 1; i < start_row - 1 + page_rows_max; i++)
                {
                    if (i < items.Count)
                    {
                        table_airports.AddRow(Convert.ToString(i+1),Convert.ToString(items[i].City));
                        written_rows++;
                    }
                }
            AnsiConsole.MarkupLine("[lime]Аэропорты:[/]");
            AnsiConsole.Write(table_airports);
        }
        else
        {
            AnsiConsole.MarkupLine("[lime]Аэропорты:[/]");
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
        }
    }
}
