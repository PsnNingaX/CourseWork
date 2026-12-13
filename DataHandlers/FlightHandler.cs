using System;
using Spectre.Console;
using System.Data;

namespace CourseWork.DataHandlers;


public class FlightHandler: IDataHandler
{

    private AirportHandler airportHandler => (AirportHandler)Program.DataHandlersRegistry["airports"];
    private  PlaneHandler planeHandler => (PlaneHandler)Program.DataHandlersRegistry["planes"];
    private  TicketHandler ticketHandler => (TicketHandler)Program.DataHandlersRegistry["tickets"];
    public List<Flight> items = new();

    public string filename {get;set;}

    public FlightHandler()
    {
        filename = "flights";
    }

    public void SaveToFile()
    {
        int lines_count = Count();
        string[] lines = new string[lines_count];
        int i = 0;
        foreach(Flight flight in items)
        {
            var departureAirportInfo = airportHandler.items.IndexOf(items[i].DepartureAirport) == -1 ? "-" : $"{airportHandler.items.IndexOf(items[i].DepartureAirport)}";
            var arrivalAirportInfo = airportHandler.items.IndexOf(items[i].ArrivalAirport) == -1 ? "-": $"{airportHandler.items.IndexOf(items[i].ArrivalAirport)}";
            var planeInfo = planeHandler.items.IndexOf(items[i].Plane) == -1 ? "-" : $"{planeHandler.items.IndexOf(items[i].Plane)}";
            string line = $"{arrivalAirportInfo};{departureAirportInfo};{flight.ArrivalTime};{flight.DepartureTime};{flight.RouteLenghtKilometers};{planeInfo}";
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
            var depair = splited[1] == "-" ? null: airportHandler.items[int.Parse(splited[1])];
            var arrair = splited[0] == "-" ? null: airportHandler.items[int.Parse(splited[0])];
            var plane = splited[5] == "-" ? null: planeHandler.items[int.Parse(splited[5])];
            items.Add(new Flight(arrair,depair,DateTime.Parse(splited[3]),float.Parse(splited[4]),plane));
        }
    }
    
    public void Add(int update_index = -1)
    {
        Airport DepartureAirportToAdd = null;
        Airport ArrivalAirportToAdd = null;
        DateTime? DepartureTimeToAdd = null;
        float LenghtToAdd = 0;
        Plane PlaneToAdd = null;


        bool exit = false;
        while (!exit)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("depair",$"[blue]Аэропорт отбытия : {(DepartureAirportToAdd != null ?
                 $"№{airportHandler.items.IndexOf(DepartureAirportToAdd)+1}({DepartureAirportToAdd.City})":"Не указано")}[/]"),
                new Option("arrair",$"[blue]Аэропорт прибытия : {(ArrivalAirportToAdd != null ?
                 $"№{airportHandler.items.IndexOf(ArrivalAirportToAdd)+1}({ArrivalAirportToAdd.City})":"Не указано")}[/]"),
                new Option("deptime",$"[blue]Время отбытия : {(DepartureTimeToAdd.HasValue ? DepartureTimeToAdd.ToString():"Не указано")}[/]"),
                new Option("length",$"[blue]Протяжённость полёта (км) : {(LenghtToAdd > 0 ? LenghtToAdd : "Не указано")}[/]"),
                new Option("plane",$"[blue]Самолёт : {(PlaneToAdd != null ?
                 $"№{planeHandler.items.IndexOf(PlaneToAdd)+1}({PlaneToAdd.Manufactorer} {PlaneToAdd.Model})":"Не указано")}[/]"),
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "depair":
                {
                    airportHandler.WriteTable(airportHandler.Count(),1);
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Выберите номер нужного аэропорта[/]:");
                        if(input <= 0 || input > airportHandler.Count())
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        DepartureAirportToAdd = airportHandler.items[input - 1];
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "arrair":
                {
                    airportHandler.WriteTable(airportHandler.Count(),1);
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Выберите номер нужного аэропорта[/]:");
                        if(input <= 0 || input > airportHandler.Count())
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        ArrivalAirportToAdd = airportHandler.items[input - 1];
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "deptime":
                {
                    var input = Program.DateTimeSpectreInput();
                    if (input != null) DepartureTimeToAdd = input;
                    break;
                }
                case "arrtime":
                {
                    var input = Program.DateTimeSpectreInput();
                    if (input != null) DepartureTimeToAdd = input;
                    break;
                }
                case "length":
                {
                    try
                    {
                        float input = AnsiConsole.Ask<float>("[blue]Введите протяжённость полёта (км)[/]:");
                        if(input <= 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        LenghtToAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "plane":
                {
                    planeHandler.WriteTable(planeHandler.Count(),1);
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Выберите номер нужного самолёт[/]:");
                        if(input <= 0 || input > airportHandler.Count())
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        PlaneToAdd = planeHandler.items[input - 1];
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "enter":
                {
                    if (DepartureAirportToAdd != null && ArrivalAirportToAdd != null && DepartureTimeToAdd.HasValue && PlaneToAdd != null && LenghtToAdd != 0)
                    {
                        if (update_index >= 0 && update_index < items.Count())
                        {
                            items[update_index] = new Flight(ArrivalAirportToAdd,DepartureAirportToAdd,DepartureTimeToAdd.Value,LenghtToAdd,PlaneToAdd);
                            exit = true;
                        }
                        else
                        {
                            items.Add(new Flight(ArrivalAirportToAdd,DepartureAirportToAdd,DepartureTimeToAdd.Value,LenghtToAdd,PlaneToAdd)); 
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
            foreach(Ticket ticket in ticketHandler.items)
            {
                if (ticket.Flight == items[index])
                {
                    ticket.Flight = null;
                }
            }
            items.RemoveAt(index);
            ticketHandler.SaveToFile();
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
            var table = new Table();
            table.Border(TableBorder.SimpleHeavy);
            table.AddColumn("№");
            table.AddColumn("Аэропорт отбытия");
            table.AddColumn("Аэропорт прибытия");
            table.AddColumn("Время отбытия");
            table.AddColumn("Время прибытия");
            table.AddColumn("Протяжённость (км)");
            table.AddColumn("Самолёт");
            for (int i = start_row - 1; i < start_row - 1 + page_rows_max; i++)
                {
                    if (i < items.Count)
                    {
                        var departureAirportInfo = airportHandler.items.IndexOf(items[i].DepartureAirport) == -1 ? "-" : $"№{airportHandler.items.IndexOf(items[i].DepartureAirport)+1}({items[i].DepartureAirport.City})";
                        var arrivalAirportInfo = airportHandler.items.IndexOf(items[i].ArrivalAirport) == -1 ? "-" : $"№{airportHandler.items.IndexOf(items[i].ArrivalAirport)+1}({items[i].ArrivalAirport.City})";
                        var planeInfo = planeHandler.items.IndexOf(items[i].Plane) == -1 ? "-" : $"№{planeHandler.items.IndexOf(items[i].Plane)+1}({items[i].Plane.Manufactorer} {items[i].Plane.Model})";
                        table.AddRow(Convert.ToString(i+1),
                        departureAirportInfo,
                        arrivalAirportInfo,
                        Convert.ToString(items[i].DepartureTime),
                        Convert.ToString(items[i].ArrivalTime),
                        Convert.ToString(items[i].RouteLenghtKilometers),
                        planeInfo
                        );
                        written_rows++;
                    }
                }
            AnsiConsole.MarkupLine("[lime]Рейсы:[/]");
            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine("[lime]Рейсы:[/]");
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
        }
    }
    public int WriteFilteredTable(int page_rows_max,int start_row,Filter filter = null)
    {

        int written_rows = 0;
        if (items.Count == 0)
        {
            AnsiConsole.MarkupLine("[lime]Рейсы:[/]");
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
            return written_rows;
        }
        var table = new Table();
        table.Border(TableBorder.SimpleHeavy);
        table.AddColumn("№");
        table.AddColumn("Аэропорт отбытия");
        table.AddColumn("Аэропорт прибытия");
        table.AddColumn("Время отбытия");
        table.AddColumn("Время прибытия");
        table.AddColumn("Протяжённость (км)");
        table.AddColumn("Самолёт");
        table.AddColumn("Свободных мест %");
        for (int i = start_row - 1; written_rows < page_rows_max && i < items.Count; i++)
        {
            bool passed_dest = false;
            bool passed_date = false;
            if (!filter.isEmpty())
            {
                if(filter.Destinations.Count != 0)
                {
                    passed_dest = filter.Destinations.Contains(items[i].ArrivalAirport.City);
                }
                else passed_dest = true;

                if(filter.Dates.Count != 0)
                {
                    foreach(var date in filter.Dates)
                    {
                        if (date.Day == items[i].DepartureTime.Day && date.Month == items[i].DepartureTime.Month) passed_date = true;
                    }
                }
                else passed_date = true;
            }
            else
            {
                passed_dest = true;
                passed_date = true;
            }

            if(!passed_dest || !passed_date) continue;
            
            if(items[i].ArrivalAirport == null || items[i].DepartureAirport == null || items[i].Plane == null) continue;
            int entries = 0;
            foreach(var ticket in ticketHandler.items)
            {
                if (items[i].Equals(ticket.Flight)) entries++;
            }

            int totalSeats = items[i].Plane.BusinessSeats + items[i].Plane.FirstClassSeats + items[i].Plane.ComfortSeats + items[i].Plane.EconomySeats;
            int SeatsOccupiedPercent = (int)Math.Round(((float)entries / totalSeats) * 100);
            int SeatsFreePercent = 100 - SeatsOccupiedPercent;
            int totalWidth = 20;
            int filled = (int)Math.Round(SeatsFreePercent / 100.0 * totalWidth);
            int empty = totalWidth - filled;
            
            string progress_bar;
            if (SeatsFreePercent > 75)
            {
                 progress_bar = $"[green]{new string('█', filled)}[/][grey]{new string('░', empty)}[/]";
            }
            else if (SeatsFreePercent > 50)
            {
                 progress_bar = $"[yellow]{new string('█', filled)}[/][grey]{new string('░', empty)}[/]";
            }
            else if (SeatsFreePercent > 25)
            {
                 progress_bar = $"[#FFA500]{new string('█', filled)}[/][grey]{new string('░', empty)}[/]";
            }
            else
            {
                 progress_bar = $"[red]{new string('█', filled)}[/][grey]{new string('░', empty)}[/]";
            }
           
            table.AddRow(Convert.ToString(i+1),
            $"№{airportHandler.items.IndexOf(items[i].DepartureAirport)+1}({items[i].DepartureAirport.City})",
            $"№{airportHandler.items.IndexOf(items[i].ArrivalAirport)+1}({items[i].ArrivalAirport.City})",
            Convert.ToString(items[i].DepartureTime),
            Convert.ToString(items[i].ArrivalTime),
            Convert.ToString(items[i].RouteLenghtKilometers),
            $"№{planeHandler.items.IndexOf(items[i].Plane)+1}({items[i].Plane.Manufactorer} {items[i].Plane.Model})",
            progress_bar
            );

            written_rows++;
        }
        AnsiConsole.MarkupLine("[lime]Рейсы:[/]");
        AnsiConsole.Write(table);
        return written_rows;
    }
}
