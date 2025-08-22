using iTextSharp.text;
using iTextSharp.text.pdf;

class Demo
{
    static void Main()
    {
        string mainpath = @"C:\pdfpdfpdf";
        string path = Path.Combine(mainpath, "main.pdf");

        Directory.CreateDirectory(mainpath);

        Document doc = new Document();
        PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));

        doc.Open();
        doc.Add(new Paragraph("Hello from iTextSharp!"));
        doc.Close();

        Console.WriteLine("PDF created: " +Path.GetFullPath(path));
    }
}
