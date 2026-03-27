using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConfectioneryManager.Models;

namespace ConfectioneryManager.Forms
{
    public partial class ProductionReportForm : Form
    {

        private ConfectioneryContext _context;

        public ProductionReportForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dgvReport.RowHeadersVisible = false;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToResizeRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.MultiSelect = false;
            dgvReport.ReadOnly = true;

            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReport.ColumnHeadersHeight = 35;

            dgvReport.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvReport.BorderStyle = BorderStyle.Fixed3D;
            dgvReport.GridColor = SystemColors.ControlLight;

            dgvReport.RowTemplate.Height = 28;

            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvReport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void LoadProductionReport()
        {
            try
            {
                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

                if (fromDate > toDate)
                {
                    MessageBox.Show("Дата 'С' не может быть больше даты 'По'",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var releases = _context.ReleaseDates
                    .Where(rd => rd.date_realease >= fromDate && rd.date_realease <= toDate)
                    .ToList();

                var releaseIds = releases.Select(r => r.id_release).ToList();
                var releaseLines = _context.ReleaseLines
                    .Where(rl => releaseIds.Contains(rl.id_release))
                    .ToList();

                var productTotals = releaseLines
                    .GroupBy(rl => rl.id_product)
                    .Select(g => new
                    {
                        ProductId = g.Key,
                        TotalQuantity = g.Sum(rl => rl.quantity)
                    })
                    .ToList();

                var productIds = productTotals.Select(p => p.ProductId).ToList();
                var products = _context.Products
                    .Where(p => productIds.Contains(p.id_product))
                    .ToDictionary(p => p.id_product, p => p);

                var reportData = new List<object>();
                long grandTotalQuantity = 0;
                decimal grandTotalCost = 0;

                foreach (var productTotal in productTotals.OrderBy(p => products[p.ProductId].product))
                {
                    var product = products[productTotal.ProductId];
                    decimal totalCost = productTotal.TotalQuantity * product.price;

                    reportData.Add(new
                    {
                        Продукт = product.product,
                        Количество = productTotal.TotalQuantity,
                        ЦенаЗаШтуку = product.price,
                        ОбщаяСтоимость = totalCost
                    });

                    grandTotalQuantity += productTotal.TotalQuantity;
                    grandTotalCost += totalCost;
                }

                dgvReport.DataSource = reportData;

                ConfigureReportGridColumns();

                UpdateStatistics(releases.Count, grandTotalQuantity, grandTotalCost);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ConfigureReportGridColumns()
        {
            dgvReport.AutoGenerateColumns = false;
            dgvReport.Columns.Clear();

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Продукт",
                HeaderText = "Наименование продукции",
                Width = 250,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                }
            });

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Количество",
                HeaderText = "Количество, шт.",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ЦенаЗаШтуку",
                HeaderText = "Цена за шт., руб.",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2"
                }
            });

            dgvReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ОбщаяСтоимость",
                HeaderText = "Общая стоимость, руб.",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2"
                }
            });
        }


        private void UpdateStatistics(int releaseCount, long totalQuantity, decimal totalCost)
        {
            lblPeriod.Text = $"Период: {dtpFrom.Value:dd.MM.yyyy} - {dtpTo.Value:dd.MM.yyyy}";
            lblReleasesCount.Text = $"Выпусков: {releaseCount}";
            lblTotalQuantity.Text = $"Всего изделий: {totalQuantity:N0} шт.";
            lblTotalCost.Text = $"Общая стоимость: {totalCost:C2}";

        }


        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadProductionReport();
        }

        private void btnResetDates_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;
        }

        private void btnExportToExcel_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt",
                    FileName = $"Отчет_продукции_{DateTime.Now:yyyyMMdd_HHmmss}",
                    Title = "Экспорт отчета"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(dgvReport, saveFileDialog.FileName);
                    MessageBox.Show($"Отчет успешно экспортирован в файл:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(DataGridView dataGridView, string filePath)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                var headers = new List<string>();
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    headers.Add($"\"{column.HeaderText}\"");
                }
                writer.WriteLine(string.Join(";", headers));

                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        var values = new List<string>();
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string value = cell.Value?.ToString() ?? "";
                            value = value.Replace("\"", "\"\"");
                            values.Add($"\"{value}\"");
                        }
                        writer.WriteLine(string.Join(";", values));
                    }
                }
            }
        }

        private void ProductionReportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void ProductionReportForm_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnGenerateReport = new Button();
            btnResetDates = new Button();
            dgvReport = new DataGridView();
            lblPeriod = new Label();
            lblReleasesCount = new Label();
            lblTotalQuantity = new Label();
            lblTotalCost = new Label();
            panel1 = new Panel();
            ((ISupportInitialize)dgvReport).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(13, 15);
            label1.Name = "label1";
            label1.Size = new Size(17, 15);
            label1.TabIndex = 0;
            label1.Text = "С:";
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(13, 45);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 1;
            label2.Text = "По:";
            dtpFrom.Location = new Point(50, 12);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(150, 23);
            dtpFrom.TabIndex = 2;
            dtpTo.Location = new Point(50, 42);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(150, 23);
            dtpTo.TabIndex = 3;
            btnGenerateReport.Location = new Point(220, 12);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(150, 30);
            btnGenerateReport.TabIndex = 4;
            btnGenerateReport.Text = "Сформировать отчет";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            btnResetDates.Location = new Point(220, 48);
            btnResetDates.Name = "btnResetDates";
            btnResetDates.Size = new Size(150, 30);
            btnResetDates.TabIndex = 5;
            btnResetDates.Text = "Сбросить даты";
            btnResetDates.UseVisualStyleBackColor = true;
            btnResetDates.Click += btnResetDates_Click;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.ColumnHeadersHeight = 29;
            dgvReport.Location = new Point(13, 110);
            dgvReport.Name = "dgvReport";
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(760, 350);
            dgvReport.TabIndex = 6;
            dgvReport.CellContentClick += dgvReport_CellContentClick;
            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeriod.Location = new Point(13, 90);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(58, 15);
            lblPeriod.TabIndex = 7;
            lblPeriod.Text = "Период: ";
            lblReleasesCount.AutoSize = true;
            lblReleasesCount.Location = new Point(251, 90);
            lblReleasesCount.Name = "lblReleasesCount";
            lblReleasesCount.Size = new Size(73, 15);
            lblReleasesCount.TabIndex = 8;
            lblReleasesCount.Text = "Выпусков: 0";
            lblTotalQuantity.AutoSize = true;
            lblTotalQuantity.Location = new Point(400, 90);
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(98, 15);
            lblTotalQuantity.TabIndex = 9;
            lblTotalQuantity.Text = "Всего изделий: 0";
            lblTotalCost.AutoSize = true;
            lblTotalCost.Location = new Point(550, 90);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(113, 15);
            lblTotalCost.TabIndex = 10;
            lblTotalCost.Text = "Общая стоимость: ";
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dtpFrom);
            panel1.Controls.Add(dtpTo);
            panel1.Controls.Add(btnGenerateReport);
            panel1.Controls.Add(btnResetDates);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(784, 85);
            panel1.TabIndex = 12;
            panel1.Paint += panel1_Paint;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 472);
            Controls.Add(panel1);
            Controls.Add(lblTotalCost);
            Controls.Add(lblTotalQuantity);
            Controls.Add(lblReleasesCount);
            Controls.Add(lblPeriod);
            Controls.Add(dgvReport);
            MinimumSize = new Size(799, 496);
            Name = "ProductionReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по выпущенной продукции";
            FormClosing += ProductionReportForm_FormClosing;
            ((ISupportInitialize)dgvReport).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}