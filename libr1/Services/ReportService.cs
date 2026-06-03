using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using libr1.Models;

namespace libr1.Services
{
    public class ReportService
    {
        public void GenerateBooksReport(List<Book> books, string filePath)
        {
            using (Document document = new Document(PageSize.A4.Rotate()))
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                // Заголовок
                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                document.Add(new Paragraph("Библиотечный отчет: Книги", titleFont));
                document.Add(new Paragraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                document.Add(new Paragraph(" "));

                // Таблица
                PdfPTable table = new PdfPTable(7);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 5f, 25f, 20f, 15f, 8f, 10f, 12f });

                // Заголовки
                AddTableHeader(table, new string[] { "ID", "Название", "Автор", "Жанр", "Год", "Всего", "Доступно" });

                // Данные
                foreach (var book in books)
                {
                    table.AddCell(book.Id.ToString());
                    table.AddCell(book.Title);
                    table.AddCell(book.Author);
                    table.AddCell(book.Genre.ToString());
                    table.AddCell(book.Year.ToString());
                    table.AddCell(book.TotalCopies.ToString());
                    table.AddCell(book.AvailableCopies.ToString());
                }

                document.Add(table);
                document.Close();
            }
        }

        public void GenerateReadersReport(List<Reader> readers, string filePath)
        {
            using (Document document = new Document(PageSize.A4))
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                document.Add(new Paragraph("Библиотечный отчет: Читатели", titleFont));
                document.Add(new Paragraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                document.Add(new Paragraph(" "));

                PdfPTable table = new PdfPTable(6);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 5f, 25f, 15f, 20f, 12f, 10f });

                AddTableHeader(table, new string[] { "ID", "ФИО", "Телефон", "Email", "Дата регистрации", "Долг" });

                foreach (var reader in readers)
                {
                    table.AddCell(reader.Id.ToString());
                    table.AddCell(reader.FullName);
                    table.AddCell(reader.Phone ?? "-");
                    table.AddCell(reader.Email ?? "-");
                    table.AddCell(reader.RegistrationDate.ToShortDateString());
                    table.AddCell($"{reader.TotalDebt:C}");
                }

                document.Add(table);
                document.Close();
            }
        }

        public void GenerateOverdueLoansReport(List<Loan> loans, List<Book> books, List<Reader> readers, string filePath)
        {
            using (Document document = new Document(PageSize.A4))
            {
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18);
                Font warningFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.Red);

                document.Add(new Paragraph("Библиотечный отчет: Просроченные книги", titleFont));
                document.Add(new Paragraph($"Сформирован: {DateTime.Now:dd.MM.yyyy HH:mm}"));
                document.Add(new Paragraph(" "));

                var overdueLoans = loans.Where(l => l.IsOverdue && !l.IsReturned).ToList();

                if (!overdueLoans.Any())
                {
                    document.Add(new Paragraph("Нет просроченных книг.", warningFont));
                }
                else
                {
                    PdfPTable table = new PdfPTable(6);
                    table.WidthPercentage = 100;
                    AddTableHeader(table, new string[] { "Книга", "Читатель", "Дата выдачи", "Срок возврата", "Дней просрочки", "Штраф" });

                    foreach (var loan in overdueLoans)
                    {
                        var book = books.FirstOrDefault(b => b.Id == loan.BookId);
                        var reader = readers.FirstOrDefault(r => r.Id == loan.ReaderId);

                        table.AddCell(book?.Title ?? "Не найдено");
                        table.AddCell(reader?.FullName ?? "Не найден");
                        table.AddCell(loan.LoanDate.ToShortDateString());
                        table.AddCell(loan.DueDate.ToShortDateString());
                        table.AddCell(loan.DaysOverdue.ToString());
                        table.AddCell($"{loan.CalculateFine():C}");
                    }
                    document.Add(table);
                }
                document.Close();
            }
        }

        private void AddTableHeader(PdfPTable table, string[] headers)
        {
            foreach (var header in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(header, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10)));
                cell.BackgroundColor = BaseColor.LightGray;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                table.AddCell(cell);
            }
        }
    }
}