using ClosedXML.Excel;
using HospitalMangement.Models;
using Xceed.Document.NET;
using Xceed.Words.NET;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HospitalMangement.Service
{
    public class ReportService
    {
        private readonly HospitalbContext _context;

        public ReportService(HospitalbContext context)
        {
            _context = context;
            QuestPDF.Settings.License = LicenseType.Community;
        }
        //Excel Report
        public byte[] GenerateExcelReport(List<Doctor> doctors)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Doctors");

                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(1, 1).Value = "SL";
                worksheet.Cell(1, 2).Value = "Doctor ID";
                worksheet.Cell(1, 3).Value = "Name";
                worksheet.Cell(1, 4).Value = "Specialist";
                worksheet.Cell(1, 5).Value = "Phone";
                worksheet.Cell(1, 6).Value = "Visiting Fee";
                worksheet.Cell(1, 7).Value = "Joining Date";

                for (int i = 0; i < doctors.Count; i++)
                {
                    var row = i + 2;
                    worksheet.Cell(row, 1).Value = i + 1; 
                    worksheet.Cell(row, 2).Value = doctors[i].DoctorId;
                    worksheet.Cell(row, 3).Value = doctors[i].DoctorName;
                    worksheet.Cell(row, 4).Value = doctors[i].Specialist?.SpecialistName ?? "N/A";
                    worksheet.Cell(row, 5).Value = doctors[i].Phone;
                    worksheet.Cell(row, 6).Value = doctors[i].VisitingFee;
                    worksheet.Cell(row, 7).Value = doctors[i].JoiningDate?.ToString("yyyy-MM-dd");
                }


                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }

        // PDF Report 
        public byte[] GeneratePdfReport(List<Doctor> doctors)
        {
            var document = new DoctorPdfReport(doctors);
            return document.GeneratePdf();
        }


        // Word Report 
        public byte[] GenerateWordReport(List<Doctor> doctors)
        {
            using (var stream = new MemoryStream())
            {
                using (var doc = DocX.Create(stream))
                {
                    // Title
                    var title = doc.InsertParagraph("Doctor Report");
                    title.Bold().FontSize(16).Alignment = Alignment.center;

                    // Create table
                    var table = doc.AddTable(doctors.Count + 1, 5); 
                    table.Design = TableDesign.LightShading;

                    // Header row
                    table.Rows[0].Cells[0].Paragraphs.First().Append("SL").Bold();
                    table.Rows[0].Cells[1].Paragraphs.First().Append("ID").Bold();
                    table.Rows[0].Cells[2].Paragraphs.First().Append("Name").Bold();
                    table.Rows[0].Cells[3].Paragraphs.First().Append("Specialist").Bold();
                    table.Rows[0].Cells[4].Paragraphs.First().Append("Phone").Bold();

                    // Data rows
                    for (int i = 0; i < doctors.Count; i++)
                    {
                        table.Rows[i + 1].Cells[0].Paragraphs.First().Append((i + 1).ToString()); 
                        table.Rows[i + 1].Cells[1].Paragraphs.First().Append(doctors[i].DoctorId);
                        table.Rows[i + 1].Cells[2].Paragraphs.First().Append(doctors[i].DoctorName);
                        table.Rows[i + 1].Cells[3].Paragraphs.First().Append(doctors[i].Specialist?.SpecialistName ?? "N/A");
                        table.Rows[i + 1].Cells[4].Paragraphs.First().Append(doctors[i].Phone ?? "N/A");
                    }


                    doc.InsertTable(table);
                    doc.Save();
                }
                return stream.ToArray();
            }
        }
    }
}