using System;
using System.IO;

class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\zzzzzzz";
        string filepath = Path.Combine(path, "1.csv");

        Directory.CreateDirectory(path);

        string[] data = { "name,ram", "age,20", "gender,male" };

        File.WriteAllLines(filepath,data);

        string[] opdata = File.ReadAllLines(filepath);

        foreach(string eachdata in opdata)
        {
            Console.WriteLine(eachdata);
        }
    }
}
