using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.Tracing;
using System.Text;
using System.Xml.Linq;
using Spectre.Console;
using CourseWork.DataHandlers;
using Microsoft.VisualBasic;
using Microsoft.Win32;


namespace CourseWork;


public class Program
{
    static public DateTime? DateTimeSpectreInput()
    {
        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;
        int day = DateTime.Now.Day;
        int hours = DateTime.Now.Hour;
        int minutes = DateTime.Now.Minute;
        
        while (true)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("year",$"[blue]Год : {year}[/]"),
                new Option("month",$"[blue]Месяц : {month}[/]"),
                new Option("day",$"[blue]День : {day}[/]"),
                new Option("hours",$"[blue]Час : {hours}[/]"),
                new Option("minutes",$"[blue]Минута : {minutes}[/]"),
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "year":
                    {
                        try
                        {
                            int input = AnsiConsole.Ask<int>("[blue]Введите год[/]:");
                            if(input <= 0)
                            {
                                AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                                break;
                            }
                            year = input;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                        }
                        break;
                    }
                case "month":
                    {
                        try
                        {
                            int input = AnsiConsole.Ask<int>("[blue]Введите месяц[/]:");
                            if(input <= 0)
                            {
                                AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                                break;
                            }
                            if(input > 12)
                            {
                                AnsiConsole.MarkupLine("[red]Это число может быть от 1 до 12[/]:");
                                break;
                            }
                            month = input;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                        }
                        break;
                    }
                case "day":
                    {
                        try
                        {
                            int input = AnsiConsole.Ask<int>("[blue]Введите день[/]:");
                            if(input <= 0)
                            {
                                AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                                break;
                            }
                            if(input > 31 || input < 1)
                            {
                                AnsiConsole.MarkupLine("[red]Это число может быть от 1 до 31[/]:");
                                break;
                            }
                            day = input;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                        }
                        break;
                    }
                case "hours":
                    {
                        try
                        {
                            int input = AnsiConsole.Ask<int>("[blue]Введите час[/]:");
                            if(input < 0)
                            {
                                AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным.[/]:");
                                break;
                            }
                            if(input > 59)
                            {
                                AnsiConsole.MarkupLine("[red]Это число может быть от 0 до 59.[/]:");
                                break;
                            }
                            hours = input;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                        }
                        break;
                    }
                case "minutes":
                    {
                        try
                        {
                            int input = AnsiConsole.Ask<int>("[blue]Введите минуту[/]:");
                            if(input <= 0)
                            {
                                AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным или нулевым.[/]:");
                                break;
                            }
                            if(input > 59)
                            {
                                AnsiConsole.MarkupLine("[red]Это число может быть от 0 до 59.[/]:");
                                break;
                            }
                            minutes = input;
                        }
                        catch (Exception ex)
                        {
                            AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                        }
                        break;
                    }
                case "enter":
                    {
                        return new DateTime(year, month, day, hours, minutes, 0);
                    }
                case "exit":
                    {
                        return null;
                    }
            }
        }
        
    }
    

    static public Dictionary<string,IDataHandler> DataHandlersRegistry = new()
    {
      {"airports",  new AirportHandler()},
      {"tickets",  new TicketHandler()},
      {"passengers",  new PassengerHandler()},
      {"planes",  new PlaneHandler()},
      {"flights",  new FlightHandler()},
    };
    static void Main(string[] args)
    {
        List<Plane> planes = new List<Plane>();

        DataHandlersRegistry["airports"].LoadFromFile(); // порядок важен, сначала низсшие обьекты
        DataHandlersRegistry["passengers"].LoadFromFile();
        DataHandlersRegistry["planes"].LoadFromFile();
        DataHandlersRegistry["flights"].LoadFromFile();
        DataHandlersRegistry["tickets"].LoadFromFile();
        
        
        
        while (true)
        {
            
        var hello_panel = new Panel(new Markup("[blue]Добро пожаловать в систему управления Авиабилетами!\n[/]"+
        "[#14f73a]Текущее кол-во объектов в системе:[/]\n" +
        $"[#0a89ff]Аэропорты: [/][#08fcc3]{((AirportHandler)DataHandlersRegistry["airports"]).items.Count()}[/]\n"+
        $"[#0b7be3]Пассажиры: [/][#09edb8]{((PassengerHandler)DataHandlersRegistry["passengers"]).items.Count()}[/]\n"+
        $"[#0a70cf]Самолёты: [/][#0dd1a3]{((PlaneHandler)DataHandlersRegistry["planes"]).items.Count()}[/]\n"+
        $"[#075eb0]Перелёты: [/][#09b38b]{((FlightHandler)DataHandlersRegistry["flights"]).items.Count()}[/]\n"+
        $"[#0d5394]Билеты: [/][#099171]{((TicketHandler)DataHandlersRegistry["tickets"]).items.Count()}[/]\n"
        )).Header("[blue]Авиабилеты[/]",Justify.Center).HeavyBorder().BorderColor(Color.Lime);
        AnsiConsole.Write(hello_panel);
        AnsiConsole.WriteLine("\n");
        
        var options = new OptionList(new List<Option>()
        {
           new Option {id="view",display_name = "[green]Просмотреть все данные[/]"},
           new Option {id="book",display_name = "[yellow]Бронирование билетов[/]"},
           new Option {id="exit",display_name = "[red]Выход[/]"},
        });
        var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
        
        var choice_id = options.Convert(choice);
        switch (choice_id)
        {
            case "view":
            {
                while (true)
                {

                    options = new OptionList(new List<Option>()
                    {
                        new Option("tickets","[green]Билеты[/]"),
                        new Option("flights","[blue]Рейсы[/]"),
                        new Option("passengers","[yellow]Пассажиры[/]"),
                        new Option("planes","[violet]Самолёты[/]"),
                        new Option("airports","[lime]Аэропорты[/]"),
                        new Option("exit","[red]Выход[/]")
                    });
                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    
                    var choice_id_view = options.Convert(choice);
                    if (choice_id_view == "exit") break;

                    int page_rows_max = 5;
                    int current_row = 1;
                    int total_rows = 0;
                    bool table_view_enabled = true;

                    
                    while (table_view_enabled)
                    {
                        var CurrentHandler = DataHandlersRegistry[choice_id_view];

                        CurrentHandler.WriteTable(page_rows_max,current_row);
                        total_rows = CurrentHandler.Count();
                                
                            
                        options = new OptionList(new List<Option>());
                        if(total_rows >= page_rows_max + current_row)
                            {
                                options.Add(new Option("forward","Пролистать вперёд"));
                            }
                        if (current_row > page_rows_max)
                            {
                                options.Add(new Option("back","Пролистать назад"));
                            }
                        options.Add(new Option("add","[green]Добавить[/]"));
                        if (total_rows > 0)
                            {
                                options.Add(new Option("update","[blue]Изменить[/]"));
                                options.Add(new Option("delete","[#FF5733]Удалить[/]"));
                            }
                        options.Add(new Option("exit","[red]Выйти[/]"));  
                
                        choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                        string choice_id_table_view = options.Convert(choice);

                        switch (choice_id_table_view)
                        {
                            case "back":
                            {
                                current_row -= page_rows_max;
                                continue;             
                            }
                            case "forward":
                            {
                                current_row += page_rows_max;
                                continue;
                            }
                            case "add":
                                CurrentHandler.Add();
                                CurrentHandler.SaveToFile();
                                break;
                            case "update":
                                CurrentHandler.Update();
                                CurrentHandler.SaveToFile();
                                break;
                            case "delete":
                                CurrentHandler.Delete();
                                CurrentHandler.SaveToFile();
                                break;
                            case "exit":
                                table_view_enabled = false;
                                break;
                        }
                    }
                }
                break;
            }
            case "book":
            {
                while (true)
                {
                    var ticketHandler = DataHandlersRegistry["tickets"];
                    var flightHandler = DataHandlersRegistry["flights"];
                    var passengerHandler = DataHandlersRegistry["passengers"];
                    int page_rows_max = 5;
                    int current_row = 1;
                    int total_rows = 0;

                    AnsiConsole.MarkupLine("[lime]Мои Билеты:[/]");
                    ticketHandler.WriteTable(page_rows_max,current_row);

                    options = new OptionList(new List<Option>());
                    if(total_rows >= page_rows_max + current_row)
                        {
                            options.Add(new Option("forward","Пролистать вперёд"));
                        }
                    if (current_row > page_rows_max)
                        {
                            options.Add(new Option("back","Пролистать назад"));
                        }

                    options.Add(new Option("book","[green]Добавить бронь[/]"));

                    if (ticketHandler.Count() > 0) options.Add(new Option("cancel","[#ffa500]Отменить бронь[/]"));

                    options.Add(new Option("exit","[red]Выход[/]"));
                    
                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    
                    var choice_id_view = options.Convert(choice);
                    if (choice_id_view == "exit") break;

                    switch (choice_id_view)
                    {
                        case "back":
                        {
                            current_row -= page_rows_max;
                            continue;             
                        }
                        case "forward":
                        {
                            current_row += page_rows_max;
                            continue;
                        }
                        case "book":
                        {
                            if (flightHandler.Count() ==  0)
                            {
                                AnsiConsole.MarkupLine($"[red]В ближайшее время перелётов нет.[/]");
                                break;
                            }

                            bool filtering_exit = false;
                            Filter filter = new();
                            while (!filtering_exit)
                            {
                                ((FlightHandler)flightHandler).WriteFilteredTable(flightHandler.Count(),1,filter);
                                options = new OptionList(new List<Option>()
                                {
                                    new Option("pick","[green]Выбрать перелёт[/]"),
                                    new Option("filter","[blue]Отфильтровать[/]"),
                                    new Option("exit","[red]Выход[/]")
                                });
                                choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                                
                                choice_id_view = options.Convert(choice);
                                if (choice_id_view == "pick")
                                {
                                    int index = AnsiConsole.Ask<int>("[blue]Введите номер нужного перелёта[/]:") - 1;
                                    if (index >= 0 && index < flightHandler.Count())
                                    {
                                        
                                        var flightPlane = ((FlightHandler)flightHandler).items[index].Plane;
                                        var freePlaneSeats = ((TicketHandler)ticketHandler).GetFreePlaneSeats(flightPlane);
                                        var classPrices = ((FlightHandler)flightHandler).items[index].GetPricesForFlight();
                                        var table = new Table();
                                        AnsiConsole.MarkupLine("[green]Выберите класс билета:[/]");
                                        table.Border(TableBorder.SimpleHeavy);
                                        table.AddColumn("Номер");
                                        table.AddColumn("Класс");
                                        table.AddColumn("Кол-во билетов");
                                        table.AddColumn("Цена");
                                        
                                        table.AddRow("1","Первый класс",Convert.ToString(freePlaneSeats[0]),$"{classPrices[0]} Руб.");
                                        table.AddRow("2","Бизнес класс",Convert.ToString(freePlaneSeats[1]),$"{classPrices[1]} Руб.");
                                        table.AddRow("3","Комфорт класс",Convert.ToString(freePlaneSeats[2]),$"{classPrices[2]} Руб.");
                                        table.AddRow("4","Эконом класс",Convert.ToString(freePlaneSeats[3]),$"{classPrices[3]} Руб.");

                                        AnsiConsole.Write(table);

                                        int ticketClassNumber = AnsiConsole.Ask<int>("[blue]Введите номер желаемого билета[/]:");

                                        if (ticketClassNumber < 1 || ticketClassNumber > 4)
                                            {
                                                AnsiConsole.MarkupLine($"[red]Такого класса не существует![/]");
                                                continue;
                                            }
                                        if (freePlaneSeats[ticketClassNumber - 1] == 0)
                                            {
                                                AnsiConsole.MarkupLine($"[red]Билетов этого класса не осталось![/]");
                                                continue;
                                            }
                                        
                                        ((TicketHandler)ticketHandler).BookTicket(classPrices[ticketClassNumber],((FlightHandler)flightHandler).items[index],ticketClassNumber);
                                        break;
                                    }
                                    else
                                    {
                                        AnsiConsole.MarkupLine($"[red]Такого обьекта не существует![/]");
                                        continue;
                                    }
                                }
                                if (choice_id_view == "filter") 
                                {
                                    while (true)
                                    {
                                        filter.WriteCurrent();
                                        options = new OptionList(new List<Option>()
                                        {
                                            new Option("city","[#42AAFF]Выбрать города[/]"),
                                            new Option("date","[blue]Выбрать даты[/]"),
                                            new Option("reset","[white]Сбросить фильтр[/]"),
                                            new Option("done","[green]Готово[/]")
                                        });
                                        choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                                        choice_id_view = options.Convert(choice); 
                                        if (choice_id_view == "reset")
                                        {
                                            AnsiConsole.MarkupLine("[green]Фильтры успешно сброшены.[/]\n");
                                            filter = new Filter();
                                        }
                                        if (choice_id_view == "city")
                                        {
                                            options = new OptionList(new List<Option>());
                                            foreach(string city in Enum.GetNames(typeof(Enums.City)))
                                            {
                                                options.Add(new Option(city,$"[blue]{city}[/]"));
                                            }

                                            var choice_list = AnsiConsole.Prompt(new MultiSelectionPrompt<string>().Title("[green]Выберите нужные города:[/]").AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                                            foreach(string i in choice_list)
                                            {
                                                choice_id_view = options.Convert(i);
                                                var city = (Enums.City)Enum.Parse(typeof(Enums.City),choice_id_view);
                                                if (!filter.Contain(city)) filter.Add(city);
                                                
                                            }
                                        }
                                        if (choice_id_view == "date")
                                        {
                                            var now = DateTime.Now;
                                            var current_month = new Calendar(now.Year,now.Month).HighlightStyle(new Style(foreground: Color.Green, decoration: Decoration.Bold));
                                            var next_month_dt = now.AddMonths(1);
                                            var next_month = new Calendar(next_month_dt.Year,next_month_dt.Month).HighlightStyle(new Style(foreground: Color.Green, decoration: Decoration.Bold));
                                            foreach(Flight flight in ((FlightHandler)flightHandler).items)
                                            {
                                                if (filter.isEmpty())
                                                {
                                                    if (flight.DepartureTime.Month == now.Month)
                                                    {
                                                        current_month.AddCalendarEvent(flight.DepartureTime);
                                                    }
                                                    if (flight.DepartureTime.Month == next_month_dt.Month)
                                                    {
                                                        next_month.AddCalendarEvent(flight.DepartureTime);
                                                    } 
                                                }
                                                else
                                                {
                                                    if (flight.DepartureTime.Month == now.Month && filter.Destinations.Contains(flight.ArrivalAirport.City))
                                                    {
                                                        current_month.AddCalendarEvent(flight.DepartureTime);
                                                    }
                                                    if (flight.DepartureTime.Month == next_month_dt.Month && filter.Destinations.Contains(flight.ArrivalAirport.City))
                                                    {
                                                        next_month.AddCalendarEvent(flight.DepartureTime);
                                                    } 

                                                }
                                                
                                            }

                                            var columns = new Columns(current_month,next_month);
                                            AnsiConsole.Write(columns);

                                            
                                            var prompt = new MultiSelectionPrompt<string>().Title("[green]Выберите нужные даты:[/]").HighlightStyle(new Style(null,null,Decoration.Underline));
                                           
    
                                            var temp = new DateTime(next_month_dt.Year,next_month_dt.Month,DateTime.DaysInMonth(next_month_dt.Year,next_month_dt.Month));
                                            for (DateTime day = now.Date; day <= temp; day = day.AddDays(1))
                                            {
                                                prompt.AddChoice($"{day.Day}.{day.Month}");
                                            }
                                            var choice_list = AnsiConsole.Prompt(prompt);
                                            foreach(string i in choice_list)
                                            {
                                                var temp_date = new DateTime(DateTime.Now.Year,int.Parse(i.Split(".")[1]),int.Parse(i.Split(".")[0]));
                                                if (!filter.Contain(temp_date)) filter.Add(temp_date);
                                            }
                   
                                        }
                                        if (choice_id_view == "done")
                                        {
                                            break;
                                        }
                                    }
                                }
                                if (choice_id_view == "exit")
                                {
                                    break;
                                }

                               
                            }
                            break;
                        } 
                        case "cancel":
                        {
                            ticketHandler.Delete();
                            break;
                        }
                    }
                }
                break;
            }
            case "exit":
                AnsiConsole.MarkupLine($"[red]Завершение работы...[/]");
                return;
            default:
                Console.WriteLine("Неизвестная опция");
                break;
        }

        }
    }
}