using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MAINCombined
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        string name;
        string address;
        string contact;
        string type;
        string num;
        string sign;
        string date;
        private void button1_Click(object sender, EventArgs e)
        {
            name = namebox.Text;
            address = addressbox.Text;
            contact = contactbox.Text;
            type = typebox.Text;
            num = numbox.Text;
            sign = signbox.Text;
            date = datebox.Text;

            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(address) ||
                string.IsNullOrEmpty(contact) ||
                string.IsNullOrEmpty(type) ||
                string.IsNullOrEmpty(num) ||
                string.IsNullOrEmpty(sign) ||
                string.IsNullOrEmpty(date))
            {

                MessageBox.Show("Please fill all boxes", "error");
                return;
            }
            if (!Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Name must contain only letters", "Input Error");
                return;
            }


            string folder = @"C:\LibraryForms";
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, $"{name}LibraryMembershipForm.pdf");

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
            doc.Add(new Paragraph("Name:" +name));
            doc.Add(new Paragraph("Address:"+address));
            doc.Add(new Paragraph("Contact:" +contact));
            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph("ID Proof Details", headerFont));
            doc.Add(new Paragraph("ID Type:" +type));
            doc.Add(new Paragraph("ID Number:" +num));
            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph("Rules Acknowledgment", headerFont));
            doc.Add(new Paragraph("I hereby agree to follow all the library rules and regulations.\n"));
            doc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 50, 50 });

            PdfPCell cell1 = new PdfPCell(new Phrase("\n\nSignature:" +sign));
            PdfPCell cell2 = new PdfPCell(new Phrase("\n\nDate:" +date));

            cell1.Border = Rectangle.NO_BORDER;
            cell2.Border = Rectangle.NO_BORDER;

            table.AddCell(cell1);
            table.AddCell(cell2);

            doc.Add(table);

            doc.Close();

            Console.WriteLine("PDF created at: " + Path.GetFullPath(path));

            MessageBox.Show("pdf generated", "success");
        }
    }
}
