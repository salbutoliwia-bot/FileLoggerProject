using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Logger
{
    private readonly string filePath = "log.txt";

    public void Write(string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string line = $"[{timestamp}] {message}";
        using StreamWriter writer = new StreamWriter(filePath, append: true);
        writer.WriteLine(line);
    }

    public List<string> Search(string keyword)
    {
        if (!File.Exists(filePath))
            return new List<string>();

        return File.ReadAllLines(filePath)
                   .Where(line => line.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                   .ToList();
    }

    public void Clear()
    {
        File.WriteAllText(filePath, string.Empty);
    }
}
