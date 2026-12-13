using System;
using Spectre.Console;

namespace CourseWork.DataHandlers;

public class PlaneHandler: IDataHandler
{
    private  FlightHandler flightHandler => (FlightHandler)Program.DataHandlersRegistry["flights"];
    public List<Plane> items = new();

    public string filename {get;set;}

    public PlaneHandler()
    {
        filename = "planes";
    }
    public void SaveToFile()
    {
        int lines_count = Count();
        string[] lines = new string[lines_count];
        int i = 0;
        foreach(Plane plane in items)
        {
            string line = $"{plane.Manufactorer};{plane.Model};{plane.EstimateSpeed};{plane.FirstClassSeats};{plane.BusinessSeats};{plane.ComfortSeats};{plane.EconomySeats}";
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
            items.Add(new Plane((Enums.PlaneManufactorer)Enum.Parse(typeof(Enums.PlaneManufactorer),splited[0]),splited[1],int.Parse(splited[2]),int.Parse(splited[3]),int.Parse(splited[4]),int.Parse(splited[5]),int.Parse(splited[6])));
        }
    }

    public void Add(int update_index = -1)
    {
        Enums.PlaneManufactorer? ManufactorerToAdd = null;
        string ModelToAdd = null;
        int EstimateSpeedToAdd = 0;
        int FirstToAdd = 0;
        int BuisnesstoAdd = 0;
        int ComfortToAdd = 0;
        int EconomyToAdd = 0;


        bool exit = false;
        while (!exit)
        {
            var options = new OptionList(new List<Option>()
            {
                new Option("manufactorer",$"[blue]Производитель : {(ManufactorerToAdd != null ? ManufactorerToAdd:"Не указано")}[/]"),
                new Option("model",$"[blue]Модель : {(ModelToAdd != null ? ModelToAdd:"Не указано")}[/]"),
                new Option("est",$"[blue]Средняя скорость (км/ч) : {(EstimateSpeedToAdd > 0 ? EstimateSpeedToAdd : "Не указано")}[/]"),
                new Option("first",$"[blue]Кол-во мест первого класса : {FirstToAdd}[/]"),
                new Option("buisness",$"[blue]Кол-во мест бизнесс класса : {BuisnesstoAdd}[/]"),
                new Option("comfort",$"[blue]Кол-во мест комфорт класса : {ComfortToAdd}[/]"),
                new Option("economy",$"[blue]Кол-во мест эконом класса : {EconomyToAdd}[/]"),
                new Option("enter","[green]Добавить[/]"),
                new Option("exit","[red]Отмена[/]"),
            });
            var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
            var choice_id_view = options.Convert(choice);
            switch (choice_id_view)
            {
                case "manufactorer":
                {
                    options = new OptionList(new List<Option>());
                    foreach(string country in Enum.GetNames(typeof(Enums.PlaneManufactorer)))
                    {
                        options.Add(new Option(country,$"[blue]{country}[/]"));
                    }

                    choice = AnsiConsole.Prompt(new SelectionPrompt<string>().AddChoices(options.GetDisplayNames()).HighlightStyle(new Style(null,null,Decoration.Underline)));
                    choice_id_view = options.Convert(choice);
                    ManufactorerToAdd = (Enums.PlaneManufactorer)Enum.Parse(typeof(Enums.PlaneManufactorer),choice_id_view);
                    break;
                }
                case "model":
                {
                    string model = AnsiConsole.Ask<string>("[blue]Введите модель самолёта[/]:");
                    if (String.IsNullOrWhiteSpace(model))
                    {
                        AnsiConsole.MarkupLine("[red]Это поле не может быть пустым.[/]:");
                        break;
                    }
                    ModelToAdd = model;
                    break;
                }
                case "est":
                {
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Введите среднюю скорость (км/ч)[/]:");
                        if(input <= 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть нулевым или отрицательным.[/]:");
                            break;
                        }
                        EstimateSpeedToAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "first":
                {
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Введите число мест первого класса[/]:");
                        if(input < 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным.[/]:");
                            break;
                        }
                        FirstToAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "buisness":
                {
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Введите число мест бизнесс класса[/]:");
                        if(input < 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным.[/]:");
                            break;
                        }
                        BuisnesstoAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "comfort":
                {
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Введите число мест комфорт класса[/]:");
                        if(input < 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным.[/]:");
                            break;
                        }
                        ComfortToAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }
                case "economy":
                {
                    try
                    {
                        int input = AnsiConsole.Ask<int>("[blue]Введите число мест эконом класса[/]:");
                        if(input < 0)
                        {
                            AnsiConsole.MarkupLine("[red]Это число не может быть отрицательным.[/]:");
                            break;
                        }
                        EconomyToAdd = input;
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine("[red]Некорректный ввод.[/]:");
                    }
                    break;
                }

                case "enter":
                {
                    if (ManufactorerToAdd == null && ModelToAdd == null && EstimateSpeedToAdd == 0)
                    {
                        AnsiConsole.MarkupLine($"[red] Не все поля выбраны![/]");
                        break;
                    }
                    if (FirstToAdd + BuisnesstoAdd + ComfortToAdd + EconomyToAdd <= 0)
                    {
                        AnsiConsole.MarkupLine($"[red]Кол-во мест не может быть 0.[/]");
                        break;
                    }

                    if (update_index >= 0 && update_index < items.Count())
                    {
                        items[update_index] = new Plane(ManufactorerToAdd.Value,ModelToAdd,EstimateSpeedToAdd,FirstToAdd,BuisnesstoAdd,ComfortToAdd,EconomyToAdd);
                        exit = true;
                    }
                    else
                    {
                        items.Add(new Plane(ManufactorerToAdd.Value,ModelToAdd,EstimateSpeedToAdd,FirstToAdd,BuisnesstoAdd,ComfortToAdd,EconomyToAdd)); 
                        exit = true;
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
                if (flight.Plane == items[index])
                {
                    flight.Plane = null;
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
            var table = new Table();
            table.Border(TableBorder.SimpleHeavy);
            table.AddColumn("№");
            table.AddColumn("Производитель");
            table.AddColumn("Модель");
            table.AddColumn("Средняя скорость (км/ч)");
            table.AddColumn("Места первого класса");
            table.AddColumn("Места бизнес класса");
            table.AddColumn("Места комфорт класса");
            table.AddColumn("Места эконом класса");
            for (int i = start_row - 1; i < start_row - 1 + page_rows_max; i++)
                {
                    if (i < items.Count)
                    {
                        table.AddRow(Convert.ToString(i+1),
                        Convert.ToString(items[i].Manufactorer),
                        Convert.ToString(items[i].Model),
                        Convert.ToString(items[i].EstimateSpeed),
                        Convert.ToString(items[i].FirstClassSeats),
                        Convert.ToString(items[i].BusinessSeats),
                        Convert.ToString(items[i].ComfortSeats),
                        Convert.ToString(items[i].EconomySeats));
                        written_rows++;
                    }
                }
            AnsiConsole.MarkupLine("[lime]Самолёты:[/]");
            AnsiConsole.Write(table);
        }
        else
        {
            AnsiConsole.MarkupLine("[lime]Самолёты:[/]");
            AnsiConsole.MarkupLine($"[red]Обьектов не найдено.[/]");
        }
    }
}

