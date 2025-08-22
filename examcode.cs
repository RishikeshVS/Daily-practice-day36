using System;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

class Demo
{
    static void Main()
    {
        string folder = @"C:\LibraryForms";
        Directory.CreateDirectory(folder); 
        string path = Path.Combine(folder, "LibraryMembershipForm.pdf");

        Document doc = new Document(PageSize.A4, 50, 50, 50, 50);
        PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));

        doc.Open();

        Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
        Paragraph title = new Paragraph("Library Membership Form", titleFont);
        title.Alignment = Element.ALIGN_CENTER;
        doc.Add(title);

        doc.Add(new Paragraph("\n")); 

        Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
        doc.Add(new Paragraph("Member Details", headerFont));
        doc.Add(new Paragraph("Name: ________________________________"));
        doc.Add(new Paragraph("Address: _____________________________"));
        doc.Add(new Paragraph("Contact: _____________________________"));
        doc.Add(new Paragraph("\n"));

        doc.Add(new Paragraph("ID Proof Details", headerFont));
        doc.Add(new Paragraph("ID Type: _____________________________"));
        doc.Add(new Paragraph("ID Number: __________________________"));
        doc.Add(new Paragraph("\n"));

        doc.Add(new Paragraph("Rules Acknowledgment", headerFont));
        doc.Add(new Paragraph("I hereby agree to follow all the library rules and regulations.\n"));
        doc.Add(new Paragraph("\n"));

        PdfPTable table = new PdfPTable(2);
        table.WidthPercentage = 100;
        table.SetWidths(new float[] { 50, 50 });

        PdfPCell cell1 = new PdfPCell(new Phrase("\n\nSignature: ______________________"));
        PdfPCell cell2 = new PdfPCell(new Phrase("\n\nDate: ______________________"));

        cell1.Border = Rectangle.NO_BORDER;
        cell2.Border = Rectangle.NO_BORDER;

        table.AddCell(cell1);
        table.AddCell(cell2);

        doc.Add(table);

        doc.Close();

        Console.WriteLine("PDF created at: " + Path.GetFullPath(path));
    }
}
