using System;
using System.IO;

class Program
{
    static void Main()
    {
        string basePath = @"C:\MainFolder";
        string subDir = Path.Combine(basePath, "SubFolder");

        Console.WriteLine("****************** Directory Methods ******************\n");

        // 1. CreateDirectory
        Directory.CreateDirectory(basePath);
        Directory.CreateDirectory(subDir);
        Console.WriteLine($"Created: {basePath} and {subDir}");

        // 2. Exists
        Console.WriteLine($"Does base path exist? {Directory.Exists(basePath)}");

        // 3. GetCurrentDirectory
        Console.WriteLine($"Current Directory: {Directory.GetCurrentDirectory()}");

        // 4. SetCurrentDirectory 
        Directory.SetCurrentDirectory(basePath);
        Console.WriteLine($"New Current Directory: {Directory.GetCurrentDirectory()}");

        // Create sample files
        File.WriteAllText(Path.Combine(basePath, "file1.txt"), "Hello");
        File.WriteAllText(Path.Combine(subDir, "file2.txt"), "World");

        // 5. GetDirectories
        string[] dirs = Directory.GetDirectories(basePath);
        Console.WriteLine("Subdirectories:");
        foreach (string d in dirs)
            Console.WriteLine(" - " + d);

        // 6. GetFiles
        string[] files = Directory.GetFiles(basePath);
        Console.WriteLine("Files in Base:");
        foreach (string f in files)
            Console.WriteLine(" - " + f);

        // 7. GetFileSystemEntries
        string[] entries = Directory.GetFileSystemEntries(basePath);
        Console.WriteLine("Entries (files + folders):");
        foreach (string e in entries)
            Console.WriteLine(" - " + e);

        // 8. GetParent
        DirectoryInfo parent = Directory.GetParent(subDir);
        Console.WriteLine($"Parent of {subDir} is {parent.FullName}");

        // 9. GetCreationTime
        Console.WriteLine($"Creation Time: {Directory.GetCreationTime(basePath)}");

        // 10. GetLastAccessTime
        Console.WriteLine($"Last Access Time: {Directory.GetLastAccessTime(basePath)}");

        // 11. GetLastWriteTime
        Console.WriteLine($"Last Write Time: {Directory.GetLastWriteTime(basePath)}");

        // Before moving, set working directory back to somewhere safe
        Directory.SetCurrentDirectory(@"C:\Users\Welcome");

        // 12. Move
        string movedPath = @"C:\MovedMainFolder";
        if (Directory.Exists(movedPath)) 
            Directory.Delete(movedPath, true);
        Directory.Move(basePath, movedPath);
        Console.WriteLine($"Moved {basePath} to {movedPath}");

        // 13. Delete
        Directory.Delete(movedPath, true); // delete everything inside
        Console.WriteLine($"Deleted {movedPath}");

        Console.WriteLine("\n****************** Done ******************");
    }
}
