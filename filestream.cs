using System.Text;

class Demo
{
    static void Main(string[] args)
    {
        string path = @"C:\ZZZZZ\1.txt";
        Directory.CreateDirectory(@"C:\ZZZZZ");

        using (FileStream fs = new FileStream(path, FileMode.Create))
        {
            string msg = "hai na dhan da LEO LEODAS!!";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            fs.Write(data, 0, data.Length);
            Console.WriteLine("Data is written into file successfully");
        }
        using (FileStream fs=new FileStream(path,FileMode.Open))
        {
            byte[] op = new byte[fs.Length];
            fs.Read(op, 0, op.Length);
            string content = Encoding.UTF8.GetString(op);
            Console.WriteLine("File Content:" + content);
        }
    }
}