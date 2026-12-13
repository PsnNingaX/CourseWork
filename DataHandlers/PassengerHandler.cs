using System;
using System.Linq.Expressions;
using Spectre.Console;

namespace CourseWork.DataHandlers;

public class PassengerHandler: IDataHandler
{
    private  TicketHandler ticketHandler => (TicketHandler)Program.DataHandlersRegistry["tickets"];
    public List<Passenger> items = new();

    public string filename {get;set;}

    public PassengerHandler()
    {
        filename = "passengers";
    }

    public void SaveToFile()
    {
        int lines_count = Count();
        string[] lines = new string[lines_count];
        int i = 0;
        foreach(Passenger passenger in items)
        {
            string line = $"{passenger.FirstName};{passenger.LastName};{passenger.Age};{passenger.Country}";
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
            items.Add(new Passenger(splited[0],splited[1],int.Parse(splited[2]),(Enums.Country)Enum.Parse(typeof(Enums.Country),splited[3])));
        }
    }

    public void Add(int update_index = -1)
    {
        string FirstnameToAdd = null;
        string LastnameToAdd = null;
        int AgeToAdd = -1;
        Enums.Country? CountryToAdd = null;
        

        bool exit = false;
        while (!exit)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("firstname",$"[blue]Имя : {(FirstnameToAdd != null ? FirstnameToAdd:"Не указано")}[/]"),
                new Option("lastname",$"[blue]Фамилия : {(LastnameToAdd != null ? LastnameToAdd:"Не указано")}[/]"),
                new Option("age",$"[blue]Возраст : {(AgeToAdd >= 0 ? AgeToAdd:"Не указано")}[/]"),
                new Option("country",$"[blue]Страна проживания : {(CountryToAdd.HasValue ? CountryToAdd.Value.ToString():"Не указано")}[/]"),
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "firstname":
                {
                    string firstname = AnsiConsole.Ask<string>("[blue]Введите имя[/]:");
                    if (String.IsNullOrWhiteSpace(firstname))
                    {
                        AnsiConsole.MarkupLine("[red]Это поле не может быть пустым.[/]:");
                        break;
                    }
                    FirstnameToAdd = firstname;
                    break;
                }
                case "lastname":
                {
                    string lastname = AnsiConsole.Ask<string>("[blue]Введите фамилию[/]:");
                    if (String.IsNullOrWhiteSpace(lastname))
                    {
                        AnsiConsole.MarkupLine("[red]Это поле не может быть пустым.[/]:");
                        break;
                    }
                    LastnameToAdd = lastname;
                    break;
                }
                case "age":
                {
                    try
                    {
                        int age = AnsiConsole.Ask<int>("[blue]Введите возраст[/]:");
                        AgeToAdd = age;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "country":
                {
                    options = new OptionList(new List<Option>());
                    foreach(string country in Enum.GetNames(typeof(Enums.Country)))
                    {
                        options.Add(new Option(country,$"[blue]{country}[/]"));
                    }

                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    choice_id_view = options.Convert(choice);
                    CountryToAdd = (Enums.Country)Enum.Parse(typeof(Enums.Country),choice_id_view);
                    break;
                }

                case "enter":
                {
                    if (FirstnameToAdd != null && LastnameToAdd != null  && AgeToAdd != -1 && CountryToAdd != null)
                    {
                        if (update_index >= 0 && update_index < items.Count())
                        {
                            items[update_index] = new Passenger(FirstnameToAdd,LastnameToAdd,AgeToAdd,CountryToAdd.Value);
                            exit = true;
                        }
                        else
                        {
                            items.Add(new Passenger(FirstnameToAdd,LastnameToAdd,AgeToAdd,CountryToAdd.Value)); 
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
                if (ticket.Passenger == items[index])
                {
                    ticket.Passenger = null;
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
            table.AddColumn("Имя");
            table.AddColumn("Фамилия");
            table.AddColumn("Возраст");
            table.AddColumn("Страна");
            for (int i = start_row - 1; i < start_row - 1 + page_rows_max; i++)
                {
                    if (i < items.Count)
                    {
                        table.AddRow(Convert.ToString(i+1),Convert.ToString(items[i].FirstName),Convert.ToString(items[i].LastName),Convert.ToString(items[i].Age),Convert.ToString(items[i].Country));
                        written_rows++;
                    }
                }
            AnsiConsole.MarkupLine("[lime]Пассажиры:[/]");
            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine("[lime]Пассажиры:[/]");
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
        }
    }
}
