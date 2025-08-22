class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\demo\mainfile.txt";
        if (File.Exists(path))
        {
            Console.WriteLine("File is already exists");
            File.Delete(path);
            Console.WriteLine("File Deleted succesfully");
        }
        else
        {
            File.Create(path);
            Console.WriteLine("File created succesfully");
        }
      
    }
}