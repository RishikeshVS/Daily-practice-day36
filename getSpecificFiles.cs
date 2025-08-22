class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\demo";
        string[] files = Directory.GetFiles(path, "*.txt");
        Console.WriteLine("Total txt files:" +files.Length);
        foreach (string file in files)
        {
            Console.WriteLine(file);
        }
    }
}