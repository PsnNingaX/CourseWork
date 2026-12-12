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

        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.Barselona));
        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.NewYork));
        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.Barselona));
        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.Beijing));
        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.Budapest));
        ((AirportHandler)DataHandlersRegistry["airports"]).items.Add(new Airport(Enums.City.Moscow));
        var test_1 = ((AirportHandler)DataHandlersRegistry["airports"]).items[0];
        var test_2 = ((AirportHandler)DataHandlersRegistry["airports"]).items[1];
        ((PlaneHandler)DataHandlersRegistry["planes"]).items.Add(new Plane(Enums.PlaneManufactorer.Airbus,"test",500,10,0,30,0));
        var test_3 = ((PlaneHandler)DataHandlersRegistry["planes"]).items[0];
        ((FlightHandler)DataHandlersRegistry["flights"]).items.Add(new Flight(test_1,test_2,DateTime.Now,500,test_3));
        
        while (true)
        {
        
        var options = new OptionList(new List<Option>()
        {
           new Option {id="view",display_name = "[green]Просмотреть все данные[/]"},
           new Option {id="book",display_name = "[yellow]Бронирование билетов[/]"},
           new Option {id="exit",display_name = "[red]Выход[/]"},
        });
        var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Добро пожаловать! Выберите опцию[/]:").AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
        //AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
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
                    //AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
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
                                break;
                            case "update":
                                CurrentHandler.Update();
                                break;
                            case "delete":
                                CurrentHandler.Delete();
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
                    //AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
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
                            //Просмотр бронирований в виде tree
                            //Фильтр и бронирование билетов (календарь, progress bar)
                            //Вывод сводки о забронированном билете и его стоимость через виджет карточку
                            bool filtering_exit = false;
                            string filter = "";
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
                                //AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
                                choice_id_view = options.Convert(choice);
                                if (choice_id_view == "pick")
                                {
                                    int index = AnsiConsole.Ask<int>("[blue]Введите номер нужного перелёта[/]:") - 1;
                                    if (index >= 0 && index < flightHandler.Count())
                                    {
                                        // Добавить выбор класса билета с отображением цены каждого класса, проверку есть ли свободные билеты у этого класса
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
                                if (choice_id_view == "filter") // реализовать фильтр по датам, по направленияем, в фильтре по датам добавить календарь, готовый фильтр передавать в filter, чтобы согласно нему отрисовывалась таблица
                                {
                                    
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