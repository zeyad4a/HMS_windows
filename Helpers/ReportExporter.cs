using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HMS_WinForms.Helpers
{
    public static class ReportExporter
    {
        static ReportExporter()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static void ExportToExcel(DataGridView dgv, string title)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = $"{title}.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                var columns = GetExportColumns(dgv);
                if (columns.Count == 0)
                {
                    MessageBox.Show("لا توجد أعمدة ظاهرة للتصدير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var wb = new XLWorkbook();
                var ws = wb.AddWorksheet(title);
                // Headers
                for (int i = 0; i < columns.Count; i++)
                    ws.Cell(1, i + 1).Value = columns[i].HeaderText;
                // Style header
                var headerRow = ws.Range(1, 1, 1, columns.Count);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.FromArgb(13, 115, 119);
                headerRow.Style.Font.FontColor = XLColor.White;
                headerRow.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                // Data
                for (int i = 0; i < dgv.Rows.Count; i++)
                    for (int j = 0; j < columns.Count; j++)
                        ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[columns[j].Index].Value?.ToString() ?? "";
                ws.Columns().AdjustToContents();
                ws.RightToLeft = true;
                wb.SaveAs(sfd.FileName);
                MessageBox.Show("تم تصدير الملف بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void ExportToPdf(DataGridView dgv, string title)
        {
            using var sfd = new SaveFileDialog { Filter = "PDF Files|*.pdf", FileName = $"{title}.pdf" };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                var columns = GetExportColumns(dgv);
                if (columns.Count == 0)
                {
                    MessageBox.Show("لا توجد أعمدة ظاهرة للتصدير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var colCount = columns.Count;
                var headers = new string[colCount];
                for (int i = 0; i < colCount; i++) headers[i] = columns[i].HeaderText;

                var data = new List<string[]>();
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    var row = new string[colCount];
                    for (int j = 0; j < colCount; j++)
                        row[j] = dgv.Rows[i].Cells[columns[j].Index].Value?.ToString() ?? "";
                    data.Add(row);
                }

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.ContentFromRightToLeft();
                        page.Header().AlignCenter().Text(title).FontSize(20).Bold().FontColor(QuestPDF.Helpers.Colors.Teal.Darken3);
                        page.Content().PaddingVertical(15).Table(table =>
                        {
                            table.ColumnsDefinition(cd =>
                            {
                                for (int i = 0; i < colCount; i++) cd.RelativeColumn();
                            });
                            // Header
                            foreach (var h in headers)
                                table.Cell().Background(QuestPDF.Helpers.Colors.Teal.Darken3).Padding(6)
                                    .Text(h).FontColor(QuestPDF.Helpers.Colors.White).FontSize(10).Bold().AlignCenter();
                            // Rows
                            bool alt = false;
                            foreach (var row in data)
                            {
                                var bg = alt ? QuestPDF.Helpers.Colors.Grey.Lighten4 : QuestPDF.Helpers.Colors.White;
                                foreach (var cell in row)
                                    table.Cell().Background(bg).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2)
                                        .Padding(5).Text(cell).FontSize(9).AlignCenter();
                                alt = !alt;
                            }
                        });
                        page.Footer().AlignCenter().Text(t =>
                        {
                            t.Span("نظام إدارة المستشفى - صفحة ");
                            t.CurrentPageNumber();
                            t.Span(" من ");
                            t.TotalPages();
                        });
                    });
                }).GeneratePdf(sfd.FileName);
                MessageBox.Show("تم تصدير الملف بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<DataGridViewColumn> GetExportColumns(DataGridView dgv)
        {
            return dgv.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();
        }
    }
}
