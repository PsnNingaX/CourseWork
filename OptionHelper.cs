using System;

namespace CourseWork;

public struct Option
{
    public string id;
    public string display_name;
    public Option(string Id, string Display_name)
    {
        id=Id;
        display_name=Display_name;
    }
}
public struct OptionList
{
    public List<Option> Options;
    public OptionList(List<Option> Options){this.Options = Options;}

    public List<string> GetDisplayNames()
    {
        List<string> DisplayNames = new List<string>();
        foreach(Option opt in Options)
        {
            DisplayNames.Add(opt.display_name);
        }
        return DisplayNames;
    }
    public string Convert(string choice)
    {
        foreach(Option opt in Options)
    {
        if (opt.display_name == choice)
            return opt.id;
    }
        return null;
    }

    public void Add(Option option)
    {
        this.Options.Add(option);
    }
};

