using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using System.Xml.Linq;
using Spectre.Console;


namespace CourseWork;

public class Program
{
    static private string[] _OPTIONS_MODE =
    {
      "Просмотреть все данные",
      "Поиск",
      "Бронирование билетов",
      "Выход"  
    };

   

    static void Main(string[] args)
    {

        while (true)
        {
        
        var options_main = new OptionList(new List<Option>()
        {
           new Option {id="view",display_name = "[green]Просмотреть все данные[/]"},
           new Option {id="find",display_name = "[blue]Поиск[/]"},
           new Option {id="book",display_name = "[yellow]Бронирование билетов[/]"},
           new Option {id="exit",display_name = "[red]Выход[/]"},
        });
        var choice = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Добро пожаловать! Выберите опцию[/]:").AddChoices(options_main.GetDisplayNames()).HighlightStyle(Style.Plain));
        AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
        var choice_id = options_main.Convert(choice);
        switch (choice_id)
        {
            case "view":
                choice = AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[blue]Добро пожаловать! Выберите опцию[/]:").AddChoices(
                    "[green]Билеты[/]",
                    "[blue]Рейсы[/]",
                    "[yellow]Пассажиры[/]",
                    "[violet]Самолёты[/]",
                    "[lime]Аэропорты[/]",
                    "[red]Выход[/]").HighlightStyle(Style.Plain));
                AnsiConsole.MarkupLine($"Deploying to [blue]{choice}[/]");
                continue;
                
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