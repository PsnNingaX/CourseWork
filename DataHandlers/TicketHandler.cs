using System;
using Spectre.Console;

namespace CourseWork.DataHandlers;

public class TicketHandler: IDataHandler
{

    private PassengerHandler passengerHandler => (PassengerHandler)Program.DataHandlersRegistry["passengers"];
    private  FlightHandler flightHandler => (FlightHandler)Program.DataHandlersRegistry["flights"];

    public List<Ticket> items = new();

    public string filename {get;set;}

    public TicketHandler()
    {
        filename = "tickets";
    }

    public void SaveToFile()
    {
        int lines_count = Count();
        string[] lines = new string[lines_count];
        int i = 0;
        foreach(Ticket ticket in items)
        {
            var passengerInfo = passengerHandler.items.IndexOf(items[i].Passenger) == -1 ? "-" : $"{passengerHandler.items.IndexOf(items[i].Passenger)})";
            var flightInfo = flightHandler.items.IndexOf(items[i].Flight) == -1 ? "-" : $"{flightHandler.items.IndexOf(items[i].Flight)}";
            string line = $"{passengerInfo};{ticket.Class};{flightInfo}";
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
            var passengerInfo = splited[0] == "-" ? null: passengerHandler.items[int.Parse(splited[0])];
            var flightInfo = splited[2] == "-" ? null: flightHandler.items[int.Parse(splited[2])];
            items.Add(new Ticket((Enums.TicketClass)Enum.Parse(typeof(Enums.TicketClass),splited[1]),passengerInfo,flightInfo));
        }
    }

    public void BookTicket(float price,Flight flight,int ticketClassNumber)
    {
        Dictionary<int,string> ticketClass = new()
        {
            {1,"Первый класс"},{2,"Бизнесс класс"},{3,"Комфорт класс"},{4,"Эконом класс"}
        };
        string FirstName;
        string LastName;


        FirstName = AnsiConsole.Ask<string>($"[blue]Введите ваше имя: [/]");
        LastName = AnsiConsole.Ask<string>($"[blue]Введите вашу фамилию: [/]");
        int age = AnsiConsole.Ask<int>($"[blue]Введите ваш возраст: [/]");
        if (age < 0)
        {
            AnsiConsole.MarkupLine("[red]Возраст не может быть отрицательным[/]");
            return;
        }
        AnsiConsole.MarkupLine($"[blue]Выберите вашу страну: [/]");
        var options = new OptionList(new List<Option>());
        foreach(string country in Enum.GetNames(typeof(Enums.Country)))
        {
            options.Add(new Option(country,$"[#00BFFF]{country}[/]"));
        }
        var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
        var choice_id_view = options.Convert(choice);
        var Country = (Enums.Country)Enum.Parse(typeof(Enums.Country),choice_id_view);


        var panel = new Panel($"[#00BFFF]{flight.DepartureAirport.City} {flight.DepartureTime} - {flight.ArrivalAirport.City} {flight.ArrivalTime}\n\nИмя: {FirstName}\nФамилия: {LastName}\nСтрана проживания: {Country}\nКласс: {ticketClass[ticketClassNumber]}\nЦена: {price} руб.[/]")
        .Header("[blue]Авиабилет[/]", Justify.Center);

        AnsiConsole.Write(panel);

        if (AnsiConsole.Confirm("[blue]Подтвердить бронь?[/]"))
        {
            AnsiConsole.MarkupLine("[green]Бронь успешно создана.[/]");
            var passenger = new Passenger(FirstName,LastName,age,Country);
            passengerHandler.items.Add(passenger);
            passengerHandler.SaveToFile();
            this.items.Add(new Ticket((Enums.TicketClass)Enum.GetValues(typeof(Enums.TicketClass)).GetValue(ticketClassNumber - 1),passenger,flight));
            this.SaveToFile();
            return;
        }
        else
        {
            return;
        }

    }
    public List<int> GetFreePlaneSeats(Plane plane)
    {
        int FC_occ = 0;
        int BC_occ = 0;
        int CC_occ = 0;
        int EC_occ = 0;
        foreach(Ticket ticket in items)
        {
            if(ticket.Flight.Plane == plane)
            {
                switch (ticket.Class)
                {
                    case Enums.TicketClass.First:
                    {
                        FC_occ++;
                        break;
                    }
                    case Enums.TicketClass.Business:
                        {
                            BC_occ++;
                            break;
                        }
                    case Enums.TicketClass.Comfort:
                        {
                            CC_occ++;
                            break;
                        }
                    case Enums.TicketClass.Economy:
                        {
                            EC_occ++;
                            break;
                        }
                }
            }
        }
        int FC_free = plane.FirstClassSeats - FC_occ;
        int BC_free = plane.BusinessSeats - BC_occ;
        int CC_free = plane.ComfortSeats - CC_occ;
        int EC_free = plane.EconomySeats - EC_occ;
        return new List<int>() {FC_free,BC_free,CC_free,EC_free};


    }
    public void Add(int update_index = -1)
    {
        Enums.TicketClass? ClassToAdd = null;
        Passenger PassengerToAdd = null;
        Flight FlightToAdd = null;
        
        bool exit = false;
        while (!exit)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("class",$"[blue]Класс билета : {(ClassToAdd.HasValue ? ClassToAdd.ToString():"Не указано")}[/]"),
                new Option("passenger",$"[blue]Пассажир : {(PassengerToAdd != null ?
                 $"№{passengerHandler.items.IndexOf(PassengerToAdd)+1}({PassengerToAdd.LastName} {PassengerToAdd.FirstName[..1]}.)":"Не указано")}[/]"),
                new Option("flight",$"[blue]Перелёт : {(FlightToAdd != null ?
                 $"№{flightHandler.items.IndexOf(FlightToAdd)+1}({FlightToAdd.DepartureAirport.City} - {FlightToAdd.ArrivalAirport.City})":"Не указано")}[/]"),
                
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "сlass":
                {
                    options = new OptionList(new List<Option>());
                    foreach(string tClass in Enum.GetNames(typeof(Enums.TicketClass)))
                    {
                        options.Add(new Option(tClass,$"[blue]{tClass}[/]"));
                    }

                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    choice_id_view = options.Convert(choice);
                    ClassToAdd = (Enums.TicketClass)Enum.Parse(typeof(Enums.TicketClass),choice_id_view);
                    break;
                }

                case "passenger":
                {
                    
                    passengerHandler.WriteTable(passengerHandler.Count(),1);
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Выберите номер нужного пассажира[/]:");
                        if(input <= 0 || input > passengerHandler.Count())
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        PassengerToAdd = passengerHandler.items[input - 1];
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "flight":
                {
                    flightHandler.WriteTable(flightHandler.Count(),1);
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Выберите номер нужного рейса[/]:");
                        if(input <= 0 || input > flightHandler.Count())
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                            break;
                        }
                        FlightToAdd = flightHandler.items[input - 1];
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                

                
        
                case "enter":
                {
                    if (FlightToAdd != null && PassengerToAdd != null && ClassToAdd.HasValue)
                    {
                        if (update_index >= 0 && update_index < items.Count())
                        {
                            items[update_index] = new Ticket(ClassToAdd.Value,PassengerToAdd,FlightToAdd);
                            exit = true;
                        }
                        else
                        {
                            items.Add(new Ticket(ClassToAdd.Value,PassengerToAdd,FlightToAdd)); 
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
        if (index >= 0 && index < items.Count()) items.RemoveAt(index);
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
        if (items.Count > 0)
        {
            var table = new Table();
            table.Border(TableBorder.SimpleHeavy);
            table.AddColumn("№");
            table.AddColumn("Класс");
            table.AddColumn("Пассажир");
            table.AddColumn("Перелёт");
            for (int i = start_row - 1; i < start_row - 1 + page_rows_max; i++)
                {
                    if (i < items.Count)
                    {
                        var passengerInfo = passengerHandler.items.IndexOf(items[i].Passenger) == -1 ? "-" : $"№{passengerHandler.items.IndexOf(items[i].Passenger)+1}({items[i].Passenger.LastName} {items[i].Passenger.FirstName[..1]}.)";
                        var flightInfo = flightHandler.items.IndexOf(items[i].Flight) == -1 ? "-" : $"№{flightHandler.items.IndexOf(items[i].Flight)+1}({items[i].Flight.DepartureAirport.City} - {items[i].Flight.ArrivalAirport.City})";

                        table.AddRow(Convert.ToString(i+1),
                        Convert.ToString(items[i].Class),
                        passengerInfo,
                        flightInfo
                        );
                    }
                }
            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
        }
    }
}

