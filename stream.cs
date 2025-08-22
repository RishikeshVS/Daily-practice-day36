class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\stream";
        string filepath = Path.Combine(path, "file.txt");

        Directory.CreateDirectory(path);

        using (StreamWriter sw = new StreamWriter(filepath))
        {
            sw.WriteLine("Hi");
            sw.Write("Hello");
            sw.Write(" Everyone");
        }

        using (StreamReader sr = new StreamReader(filepath))
        {
            string data;
            while ((data = sr.ReadLine())!= null)
                Console.WriteLine(data);
        }
    }
}




