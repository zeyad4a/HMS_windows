using HMS_WinForms.Helpers;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HMS_WinForms.Forms
{
    public class MedicalReportDialog : Form
    {
        private string patientName, doctorName, diagnosis, treatment, notes, date;

        public MedicalReportDialog(string patient, string doctor, string diagnosis, string treatment, string notes, string date)
        {
            this.patientName = patient; this.doctorName = doctor;
            this.diagnosis = diagnosis; this.treatment = treatment;
            this.notes = notes; this.date = date;

            Text = $"التقرير الطبي - {patient}";
            Size = new System.Drawing.Size(700, 650);
            MinimumSize = new System.Drawing.Size(550, 500);
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = System.Drawing.Color.White;

            // === Header ===
            var pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = AppStyles.Primary };
            var lblHeader = new Label
            {
                Text = "📋  التقرير الطبي",
                Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = System.Drawing.Color.White,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblHeader);

            // === Info bar ===
            var pnlInfo = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = System.Drawing.Color.FromArgb(245, 248, 250), Padding = new Padding(15, 10, 15, 10) };
            var lblInfo = new Label
            {
                Text = $"المريض: {patient}     |     الدكتور: {doctor}     |     التاريخ: {date}",
                Font = new Font("Segoe UI", 12), ForeColor = AppStyles.TextDark,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter
            };
            pnlInfo.Controls.Add(lblInfo);

            // === Content ===
            var contentPanel = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(25, 15, 25, 15) };

            int y = 0;
            y = AddSection(contentPanel, "🔍  التشخيص", diagnosis, y, AppStyles.Primary);
            y = AddSection(contentPanel, "💊  العلاج", treatment, y + 15, AppStyles.Accent);
            y = AddSection(contentPanel, "📝  ملاحظات", notes, y + 15, AppStyles.Warning);

            // === Footer with PDF button ===
            var pnlFooter = new Panel { Dock = DockStyle.Bottom, Height = 65, BackColor = System.Drawing.Color.FromArgb(245, 248, 250), Padding = new Padding(15) };
            var btnExportPdf = new Button
            {
                Text = "📄  تصدير التقرير كـ PDF",
                Size = new System.Drawing.Size(280, 42), Font = AppStyles.BtnFont,
                BackColor = AppStyles.PrimaryDark, ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                Dock = DockStyle.Right
            };
            btnExportPdf.FlatAppearance.BorderSize = 0;
            btnExportPdf.Click += (s, e) => ExportAsPdf();
            pnlFooter.Controls.Add(btnExportPdf);

            Controls.Add(contentPanel);
            Controls.Add(pnlInfo);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
        }

        int AddSection(Panel parent, string title, string content, int y, System.Drawing.Color accentColor)
        {
            if (string.IsNullOrWhiteSpace(content)) content = "لا توجد بيانات";

            var lblTitle = new Label
            {
                Text = title, Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = accentColor, Location = new Point(0, y), AutoSize = true
            };

            var pnlContent = new Panel
            {
                Location = new Point(0, y + 30),
                Size = new System.Drawing.Size(620, Math.Max(60, content.Length / 2 + 60)),
                BackColor = System.Drawing.Color.FromArgb(250, 252, 255), Padding = new Padding(12)
            };
            pnlContent.Paint += (s, e) =>
            {
                using var pen = new Pen(System.Drawing.Color.FromArgb(220, 225, 230));
                e.Graphics.DrawRectangle(pen, 0, 0, pnlContent.Width - 1, pnlContent.Height - 1);
                using var brush = new SolidBrush(accentColor);
                e.Graphics.FillRectangle(brush, pnlContent.Width - 4, 0, 4, pnlContent.Height);
            };

            var lblContent = new Label
            {
                Text = content, Font = new Font("Segoe UI", 11),
                ForeColor = AppStyles.TextDark, Dock = DockStyle.Fill,
                AutoSize = false, TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlContent.Controls.Add(lblContent);

            parent.Controls.Add(lblTitle);
            parent.Controls.Add(pnlContent);

            // Anchor the content panel width to the parent
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            return y + 30 + pnlContent.Height;
        }

        void ExportAsPdf()
        {
            var sfd = new SaveFileDialog { Filter = "PDF Files (*.pdf)|*.pdf", FileName = $"تقرير_طبي_{patientName}_{date}.pdf" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(40);
                        page.ContentFromRightToLeft();

                        page.Header().Column(col =>
                        {
                            col.Item().Background(Colors.Teal.Medium).Padding(15).Text("التقرير الطبي")
                                .FontSize(24).Bold().FontColor(Colors.White).AlignCenter();

                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text($"المريض: {patientName}").FontSize(13);
                                row.RelativeItem().Text($"الدكتور: {doctorName}").FontSize(13).AlignCenter();
                                row.RelativeItem().Text($"التاريخ: {date}").FontSize(13).AlignLeft();
                            });

                            col.Item().PaddingTop(5).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        });

                        page.Content().PaddingTop(20).Column(col =>
                        {
                            // Diagnosis
                            col.Item().PaddingBottom(15).Column(section =>
                            {
                                section.Item().Text("التشخيص").FontSize(16).Bold().FontColor(Colors.Teal.Medium);
                                section.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2)
                                    .Background(Colors.Grey.Lighten4).Padding(12)
                                    .Text(string.IsNullOrWhiteSpace(diagnosis) ? "لا توجد بيانات" : diagnosis).FontSize(12).LineHeight(1.6f);
                            });

                            // Treatment
                            col.Item().PaddingBottom(15).Column(section =>
                            {
                                section.Item().Text("العلاج").FontSize(16).Bold().FontColor(Colors.Green.Medium);
                                section.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2)
                                    .Background(Colors.Grey.Lighten4).Padding(12)
                                    .Text(string.IsNullOrWhiteSpace(treatment) ? "لا توجد بيانات" : treatment).FontSize(12).LineHeight(1.6f);
                            });

                            // Notes
                            col.Item().PaddingBottom(15).Column(section =>
                            {
                                section.Item().Text("ملاحظات").FontSize(16).Bold().FontColor(Colors.Orange.Medium);
                                section.Item().PaddingTop(5).Border(1).BorderColor(Colors.Grey.Lighten2)
                                    .Background(Colors.Grey.Lighten4).Padding(12)
                                    .Text(string.IsNullOrWhiteSpace(notes) ? "لا توجد بيانات" : notes).FontSize(12).LineHeight(1.6f);
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("نظام إدارة المستشفى - ").FontSize(9).FontColor(Colors.Grey.Medium);
                            txt.Span(DateTime.Now.ToString("yyyy-MM-dd HH:mm")).FontSize(9).FontColor(Colors.Grey.Medium);
                        });
                    });
                }).GeneratePdf(sfd.FileName);

                MessageBox.Show("تم تصدير التقرير بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the PDF
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تصدير التقرير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
