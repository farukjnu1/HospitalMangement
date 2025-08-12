using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;
using QuestPDF.Drawing;
using HospitalMangement.Models;
using DocumentFormat.OpenXml.Spreadsheet;

namespace HospitalMangement.Service
{
    public class DoctorPdfReport : IDocument
    {
        private readonly List<Doctor> _doctors;

        public DoctorPdfReport(List<Doctor> doctors)
        {
            _doctors = doctors;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(1, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(8));

                // Header
                page.Header()
                    .Row(row =>
                    {
                        row.RelativeItem()
                            .Text("Doctor Information Report")
                            .SemiBold().FontSize(12).AlignCenter();
                    });

                // Content
                page.Content()
                    .PaddingVertical(5)
                    .Table(table =>
                    {
                        
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(20);   // SL
                            columns.ConstantColumn(40);   // ID
                            columns.RelativeColumn(2);    // Name
                            columns.RelativeColumn(2);    // Specialist
                            columns.RelativeColumn(1.5f); // Phone
                            columns.RelativeColumn(2);    // Address
                            columns.ConstantColumn(40);   // Fee
                        });

                        table.Header(header =>
                        {
                            string headerBg = "#F0F0F0";
                            header.Cell().Background(headerBg).Padding(2).Text("SL").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("ID").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("Name").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("Specialist").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("Phone").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("Address").Bold();
                            header.Cell().Background(headerBg).Padding(2).Text("Fee").Bold();
                        });

                        // Data rows (each with 7 cells)
                        for (int i = 0; i < _doctors.Count; i++)
                        {
                            var doc = _doctors[i];
                            var rowStyle = i % 2 == 0 ? "#FFFFFF" : "#F9F9F9";

                            table.Cell().Background(rowStyle).Padding(2).Text((i + 1).ToString()); 
                            table.Cell().Background(rowStyle).Padding(2).Text(doc.DoctorId);     
                            table.Cell().Background(rowStyle).Padding(2).Text(doc.DoctorName ?? "N/A"); 
                            table.Cell().Background(rowStyle).Padding(2).Text(doc.Specialist?.SpecialistName ?? "N/A"); 
                            table.Cell().Background(rowStyle).Padding(2).Text(doc.Phone ?? "N/A"); 
                            table.Cell().Background(rowStyle).Padding(2).Text(doc.Addres ?? "N/A");
                            table.Cell().Background(rowStyle).Padding(2).AlignRight()
                                .Text(doc.VisitingFee.HasValue ? $"৳{doc.VisitingFee.Value:0.00}" : "N/A"); 
                        }
                    });

                // Footer
                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.CurrentPageNumber().Bold();
                        text.Span(" / ");
                        text.TotalPages().Bold();
                    });
            });
        }
    }





}
