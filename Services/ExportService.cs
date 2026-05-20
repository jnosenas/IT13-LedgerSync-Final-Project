using System.Data;
using ClosedXML.Excel;
using LedgerSync.Data;
using LedgerSync.Data.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace LedgerSync.Services
{
    public class ExportService
    {
        private readonly AppDbContext _context;

        public ExportService(AppDbContext context)
        {
            _context = context;
        }

        private string GetDownloadsPath()
        {
            var downloadsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!Directory.Exists(downloadsPath))
            {
                Directory.CreateDirectory(downloadsPath);
            }
            System.Diagnostics.Debug.WriteLine($"Downloads folder: {downloadsPath}");
            return downloadsPath;
        }

        public async Task<string> ExportReportsToPdfAsync(string storeName, DateTime from, DateTime to, 
            IEnumerable<dynamic> salesByDate, IEnumerable<dynamic> salesByCategory, 
            IEnumerable<dynamic> topProducts, IEnumerable<dynamic> paymentMethods,
            decimal totalRevenue, int totalTransactions, decimal avgTransaction, decimal totalExpenses)
        {
            var fileName = $"Reports_{from:yyyyMMdd}_to_{to:yyyyMMdd}.pdf";
            var filePath = Path.Combine(GetDownloadsPath(), fileName);

            await Task.Run(() => 
            {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("LedgerSync Report").FontSize(20).SemiBold().FontColor("#0f2d52");
                            col.Item().Text(storeName).FontSize(14).Medium();
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().AlignRight().Text($"Period: {from:MMM dd, yyyy} - {to:MMM dd, yyyy}");
                            col.Item().AlignRight().Text($"Generated: {DateTime.Now:MMM dd, yyyy HH:mm}");
                        });
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Summary Section
                        col.Item().PaddingBottom(10).Text("Summary Totals").FontSize(14).SemiBold().FontColor("#0f2d52");
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Total Revenue");
                                header.Cell().Element(CellStyle).Text("Transactions");
                                header.Cell().Element(CellStyle).Text("Avg Transaction");
                                header.Cell().Element(CellStyle).Text("Total Expenses");

                                static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
                                }
                            });

                            table.Cell().PaddingVertical(5).Text($"PHP {totalRevenue:N2}");
                            table.Cell().PaddingVertical(5).Text(totalTransactions.ToString());
                            table.Cell().PaddingVertical(5).Text($"PHP {avgTransaction:N2}");
                            table.Cell().PaddingVertical(5).Text($"PHP {totalExpenses:N2}");
                        });

                        col.Item().PaddingVertical(15).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten3);

                        // Sales Over Time
                        col.Item().PaddingBottom(5).Text("Sales Over Time").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Date");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Total Amount");
                            });
                            foreach (var item in salesByDate)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text(((DateTime)item.Date).ToString("MMM dd, yyyy"));
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"PHP {((decimal)item.Total):N2}");
                            }
                        });

                        // Sales By Category
                        col.Item().PaddingTop(20).PaddingBottom(5).Text("Sales By Category").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Category");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Total Amount");
                            });
                            foreach (var item in salesByCategory)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text((string)item.Category);
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"PHP {((decimal)item.Total):N2}");
                            }
                        });

                        // Top Products
                        col.Item().PageBreak();
                        col.Item().PaddingBottom(5).Text("Top Selling Products").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Product");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Quantity Sold");
                            });
                            foreach (var item in topProducts)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text((string)item.ProductName);
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text(((int)item.QuantitySold).ToString());
                            }
                        });

                        // Payment Methods
                        col.Item().PaddingTop(20).PaddingBottom(5).Text("Payment Methods Breakdown").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Method");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Total Amount");
                            });
                            foreach (var item in paymentMethods)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text((string)item.Method);
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"PHP {((decimal)item.Total):N2}");
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(filePath);
            });

            if (File.Exists(filePath))
                System.Diagnostics.Debug.WriteLine($"File successfully saved to: {filePath}");
            else
                throw new Exception($"File was not found at path after generation: {filePath}");

            return filePath;

            static QuestPDF.Infrastructure.IContainer TableHeaderStyle(QuestPDF.Infrastructure.IContainer container)
            {
                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Black);
            }

            static QuestPDF.Infrastructure.IContainer TableCellStyle(QuestPDF.Infrastructure.IContainer container)
            {
                return container.PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten3);
            }
        }

        public async Task<string> ExportShiftToPdfAsync(string storeName, Shift shift)
        {
            var fileName = $"ShiftReport_#{shift.ShiftId}_{shift.OpenedAt:yyyyMMdd}.pdf";
            var filePath = Path.Combine(GetDownloadsPath(), fileName);

            var transactions = await _context.Transactions
                .Include(t => t.Cashier)
                .Where(t => t.ShiftId == shift.ShiftId)
                .OrderBy(t => t.TransactionDate)
                .ToListAsync();

            await Task.Run(() => 
            {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Shift Report").FontSize(20).SemiBold().FontColor("#0f2d52");
                            col.Item().Text(storeName).FontSize(14).Medium();
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().AlignRight().Text($"Shift ID: #{shift.ShiftId}");
                            col.Item().AlignRight().Text($"Cashier: {shift.Cashier?.FullName}");
                        });
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Cell().PaddingVertical(2).Text("Opened At:").SemiBold();
                            table.Cell().PaddingVertical(2).AlignRight().Text(shift.OpenedAt.ToString("MMM dd, yyyy HH:mm"));

                            table.Cell().PaddingVertical(2).Text("Closed At:").SemiBold();
                            table.Cell().PaddingVertical(2).AlignRight().Text(shift.ClosedAt?.ToString("MMM dd, yyyy HH:mm") ?? "N/A");

                            table.Cell().PaddingVertical(2).Text("Opening Cash:").SemiBold();
                            table.Cell().PaddingVertical(2).AlignRight().Text($"PHP {shift.OpeningCash:N2}");

                            table.Cell().PaddingVertical(2).Text("Closing Cash:").SemiBold();
                            table.Cell().PaddingVertical(2).AlignRight().Text($"PHP {shift.ClosingCash:N2}");

                            table.Cell().PaddingVertical(5).Text("Total Sales:").SemiBold().FontSize(12);
                            table.Cell().PaddingVertical(5).AlignRight().Text($"PHP {shift.TotalSales:N2}").SemiBold().FontSize(12).FontColor("#1d9e75");

                            table.Cell().PaddingVertical(2).Text("Variance:").SemiBold();
                            table.Cell().PaddingVertical(2).AlignRight().Text($"PHP {shift.Variance:N2}").FontColor(shift.Variance < 0 ? "#dc2626" : "#1d9e75");

                            if (!string.IsNullOrEmpty(shift.VarianceReason))
                            {
                                table.Cell().PaddingVertical(2).Text("Variance Reason:").SemiBold();
                                table.Cell().PaddingVertical(2).AlignRight().Text(shift.VarianceReason);
                            }
                        });

                        col.Item().PaddingVertical(15).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten3);

                        col.Item().PaddingBottom(5).Text("Shift Transactions").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn(2);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("ID");
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Date/Time");
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Method");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Total");

                                static QuestPDF.Infrastructure.IContainer TableHeaderStyle(QuestPDF.Infrastructure.IContainer container)
                                {
                                    return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Black);
                                }
                            });

                            foreach (var t in transactions)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text($"#{t.TransactionId}");
                                table.Cell().Element(c => TableCellStyle(c)).Text(t.TransactionDate.ToString("HH:mm"));
                                table.Cell().Element(c => TableCellStyle(c)).Text(t.PaymentMethod);
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"PHP {t.TotalAmount:N2}");

                                static QuestPDF.Infrastructure.IContainer TableCellStyle(QuestPDF.Infrastructure.IContainer container)
                                {
                                    return container.PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten3);
                                }
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(filePath);
            });

            if (File.Exists(filePath))
                System.Diagnostics.Debug.WriteLine($"Shift report saved: {filePath}");
            else
                throw new Exception($"Failed to verify shift report at: {filePath}");

            return filePath;
        }

        public async Task<string> ExportAccountsPayableToExcelAsync(IEnumerable<AccountsPayable> payables)
        {
            var fileName = $"AccountsPayable_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
            var filePath = Path.Combine(GetDownloadsPath(), fileName);

            using (var workbook = new XLWorkbook())
            {
                // Sheet 1: Payables
                var wsPayables = workbook.Worksheets.Add("All Payables");
                
                // Headers
                var headers = new[] { "Supplier", "Description", "Total Amount", "Amount Paid", "Balance", "Due Date", "Status", "Aging" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = wsPayables.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f2d52");
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Font.Bold = true;
                }

                int row = 2;
                foreach (var ap in payables)
                {
                    wsPayables.Cell(row, 1).Value = ap.SupplierName;
                    wsPayables.Cell(row, 2).Value = ap.Description;
                    wsPayables.Cell(row, 3).Value = ap.TotalAmount;
                    wsPayables.Cell(row, 4).Value = ap.AmountPaid;
                    wsPayables.Cell(row, 5).Value = ap.TotalAmount - ap.AmountPaid;
                    wsPayables.Cell(row, 6).Value = ap.DueDate.ToShortDateString();
                    wsPayables.Cell(row, 7).Value = ap.Status;
                    
                    string aging = "On Track";
                    if (ap.Status != "Paid" && ap.DueDate.Date < DateTime.Today) aging = "Overdue";
                    else if (ap.Status != "Paid" && ap.DueDate.Date <= DateTime.Today.AddDays(7)) aging = "Due Soon";
                    wsPayables.Cell(row, 8).Value = aging;

                    // Alternating Row Colors
                    if (row % 2 == 1)
                    {
                        wsPayables.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8f9fa");
                    }
                    row++;
                }

                // Formatting
                wsPayables.Columns(3, 5).Style.NumberFormat.Format = "\"PHP\" #,##0.00";
                wsPayables.Columns().AdjustToContents();

                // Sheet 2: Payment History
                var wsHistory = workbook.Worksheets.Add("Payment History");
                var historyHeaders = new[] { "Payable ID", "Supplier", "Payment Date", "Amount Paid", "Notes" };
                for (int i = 0; i < historyHeaders.Length; i++)
                {
                    var cell = wsHistory.Cell(1, i + 1);
                    cell.Value = historyHeaders[i];
                    cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0f2d52");
                    cell.Style.Font.FontColor = XLColor.White;
                    cell.Style.Font.Bold = true;
                }

                var allPayments = await _context.PayablePayments
                    .Include(p => p.AccountsPayable)
                    .Where(p => payables.Select(x => x.PayableId).Contains(p.PayableId))
                    .OrderByDescending(p => p.PaymentDate)
                    .ToListAsync();

                row = 2;
                foreach (var p in allPayments)
                {
                    wsHistory.Cell(row, 1).Value = p.PayableId;
                    wsHistory.Cell(row, 2).Value = p.AccountsPayable?.SupplierName ?? "N/A";
                    wsHistory.Cell(row, 3).Value = p.PaymentDate.ToShortDateString();
                    wsHistory.Cell(row, 4).Value = p.AmountPaid;
                    wsHistory.Cell(row, 5).Value = p.Notes;

                    if (row % 2 == 1)
                    {
                        wsHistory.Row(row).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8f9fa");
                    }
                    row++;
                }
                wsHistory.Column(4).Style.NumberFormat.Format = "\"PHP\" #,##0.00";
                wsHistory.Columns().AdjustToContents();

                workbook.SaveAs(filePath);
            }

            return filePath;
        }

        public async Task<string> ExportDashboardToPdfAsync(string storeName, string periodName, 
            dynamic pnl, decimal cashSales, decimal digitalSales, IEnumerable<dynamic> topExpenseCategories)
        {
            var fileName = $"Dashboard_{periodName}_{DateTime.Now:yyyyMMdd}.pdf";
            var filePath = Path.Combine(GetDownloadsPath(), fileName);

            await Task.Run(() => 
            {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(QuestPDF.Helpers.Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Financial Dashboard").FontSize(20).SemiBold().FontColor("#0f2d52");
                            col.Item().Text(storeName).FontSize(14).Medium();
                        });

                        row.RelativeItem().Column(col =>
                        {
                            col.Item().AlignRight().Text($"Period: {periodName}");
                            col.Item().AlignRight().Text($"Generated: {DateTime.Now:MMM dd, yyyy}");
                        });
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // P&L Table
                        col.Item().PaddingBottom(10).Text("Profit & Loss Summary").FontSize(14).SemiBold().FontColor("#0f2d52");
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Cell().PaddingVertical(3).Text("Gross Revenue").SemiBold();
                            table.Cell().PaddingVertical(3).AlignRight().Text($"PHP {pnl.Revenue:N2}");

                            table.Cell().PaddingVertical(3).Text("Total Expenses").SemiBold();
                            table.Cell().PaddingVertical(3).AlignRight().Text($"PHP {pnl.Expenses:N2}").FontColor(QuestPDF.Helpers.Colors.Red.Medium);

                            table.Cell().PaddingVertical(3).Text("Total Payables Paid").SemiBold();
                            table.Cell().PaddingVertical(3).AlignRight().Text($"PHP {pnl.PayablesPaid:N2}").FontColor(QuestPDF.Helpers.Colors.Red.Medium);

                            table.Cell().PaddingVertical(5).Text("Net Profit").SemiBold().FontSize(12);
                            table.Cell().PaddingVertical(5).AlignRight().Text($"PHP {pnl.NetProfit:N2}").SemiBold().FontSize(12).FontColor(pnl.NetProfit >= 0 ? "#1d9e75" : "#dc2626");

                            table.Cell().PaddingVertical(3).Text("Profit Margin").SemiBold();
                            table.Cell().PaddingVertical(3).AlignRight().Text(pnl.Revenue == 0 ? "N/A" : $"{(pnl.NetProfit / pnl.Revenue * 100):N1}%");
                        });

                        col.Item().PaddingVertical(15).LineHorizontal(1).LineColor(QuestPDF.Helpers.Colors.Grey.Lighten3);

                        // Revenue vs Expenses
                        col.Item().PaddingBottom(5).Text("Revenue vs Expenses").FontSize(12).SemiBold();
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Padding(5).Background("#d1fae5").Column(c =>
                            {
                                c.Item().Text("Revenue").FontSize(10).FontColor("#065f46");
                                c.Item().Text($"PHP {pnl.Revenue:N2}").FontSize(14).SemiBold().FontColor("#065f46");
                            });
                            row.ConstantItem(10);
                            row.RelativeItem().Padding(5).Background("#fee2e2").Column(c =>
                            {
                                c.Item().Text("Expenses").FontSize(10).FontColor("#991b1b");
                                c.Item().Text($"PHP {pnl.Expenses:N2}").FontSize(14).SemiBold().FontColor("#991b1b");
                            });
                        });
                        col.Item().PaddingTop(5).AlignCenter().Text($"Difference: PHP {(pnl.Revenue - pnl.Expenses):N2}").FontColor(pnl.Revenue - pnl.Expenses >= 0 ? "#1d9e75" : "#dc2626");

                        // Payment Methods
                        col.Item().PaddingTop(20).PaddingBottom(5).Text("Cash vs Digital Breakdown").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            
                            var total = cashSales + digitalSales;
                            
                            table.Cell().PaddingVertical(2).Text("Cash Sales");
                            table.Cell().PaddingVertical(2).AlignRight().Text($"PHP {cashSales:N2}");
                            table.Cell().PaddingVertical(2).AlignRight().Text(total == 0 ? "0%" : $"{(cashSales / total * 100):N1}%");

                            table.Cell().PaddingVertical(2).Text("Digital Sales");
                            table.Cell().PaddingVertical(2).AlignRight().Text($"PHP {digitalSales:N2}");
                            table.Cell().PaddingVertical(2).AlignRight().Text(total == 0 ? "0%" : $"{(digitalSales / total * 100):N1}%");
                        });

                        // Top Expense Categories
                        col.Item().PaddingTop(20).PaddingBottom(5).Text("Top Expense Categories").FontSize(12).SemiBold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(c => TableHeaderStyle(c)).Text("Category");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("Amount");
                                header.Cell().Element(c => TableHeaderStyle(c)).AlignRight().Text("%");
                            });
                            foreach (var cat in topExpenseCategories)
                            {
                                table.Cell().Element(c => TableCellStyle(c)).Text((string)cat.Category);
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"PHP {((decimal)cat.Total):N2}");
                                table.Cell().Element(c => TableCellStyle(c)).AlignRight().Text($"{((decimal)cat.Percent):N1}%");

                                static QuestPDF.Infrastructure.IContainer TableCellStyle(QuestPDF.Infrastructure.IContainer container)
                                {
                                    return container.PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten3);
                                }
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Page ");
                        x.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(filePath);
            });

            if (File.Exists(filePath))
                System.Diagnostics.Debug.WriteLine($"Dashboard PDF saved: {filePath}");
            else
                throw new Exception($"Dashboard PDF missing after generation: {filePath}");

            return filePath;

            static QuestPDF.Infrastructure.IContainer TableHeaderStyle(QuestPDF.Infrastructure.IContainer container)
            {
                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Black);
            }
        }
    }
}
