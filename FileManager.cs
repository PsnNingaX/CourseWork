using System;

namespace CourseWork;

public class FileManager
{
    static public string data_dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"data");
    

    static public void EnsureDirectory(string dirPath)
    {
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }
    }

    static public void SaveToFile(string filename, string[] lines)
    {
        EnsureDirectory(data_dir);
        string file_path = Path.Combine(data_dir,$"{filename}.csv");
        
        File.WriteAllLines(file_path,lines);
    }
    static public string[] LoadFromFile(string filename)
    {
        EnsureDirectory(data_dir);
        string file_path = Path.Combine(data_dir,$"{filename}.csv");
        if (!File.Exists(file_path)) return null;
        string[] lines = File.ReadAllLines(file_path);
        
        return lines;

    }
}
