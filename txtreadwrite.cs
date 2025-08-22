using System;
using System.IO;

class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\zzzzzzz";
        string filepath = Path.Combine(path, "1.txt");

        Directory.CreateDirectory(path);

        File.WriteAllText(filepath, "hii hello");

        string content = File.ReadAllText(filepath);
        Console.WriteLine(content);
    }
}
