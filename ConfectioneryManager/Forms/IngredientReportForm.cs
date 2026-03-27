using ConfectioneryManager.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ConfectioneryManager.Forms
{
    public partial class IngredientReportForm : Form
    {
        private ConfectioneryContext _context;

        public IngredientReportForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();

            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            dtpTo.Value = DateTime.Today;

            ConfigureDataGridView();

            btnGenerateReport.Click += btnGenerateReport_Click;
            btnResetDates.Click += btnResetDates_Click;
            this.FormClosing += IngredientReportForm_FormClosing;
        }

        private void ConfigureDataGridView()
        {
            dgvIngredientsReport.RowHeadersVisible = false;
            dgvIngredientsReport.AllowUserToAddRows = false;
            dgvIngredientsReport.AllowUserToDeleteRows = false;
            dgvIngredientsReport.AllowUserToResizeRows = false;
            dgvIngredientsReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngredientsReport.MultiSelect = false;
            dgvIngredientsReport.ReadOnly = true;

            dgvIngredientsReport.EnableHeadersVisualStyles = false;
            dgvIngredientsReport.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvIngredientsReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvIngredientsReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvIngredientsReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvIngredientsReport.ColumnHeadersHeight = 35;

            dgvIngredientsReport.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvIngredientsReport.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvIngredientsReport.BorderStyle = BorderStyle.Fixed3D;
            dgvIngredientsReport.GridColor = SystemColors.ControlLight;

            dgvIngredientsReport.RowTemplate.Height = 28;

            dgvIngredientsReport.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvIngredientsReport.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void LoadIngredientsReport()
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

                if (releases.Count == 0)
                {
                    dgvIngredientsReport.DataSource = null;
                    UpdateStatistics(0, 0, 0);
                    MessageBox.Show("За выбранный период нет выпусков продукции",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var releaseIds = releases.Select(r => r.id_release).ToList();

                var releaseLines = _context.ReleaseLines
                    .Where(rl => releaseIds.Contains(rl.id_release))
                    .ToList();

                var productIds = releaseLines.Select(rl => rl.id_product).Distinct().ToList();
                var recipes = _context.Recipes
                    .Where(r => productIds.Contains(r.id_product))
                    .ToList();

                var productQuantities = releaseLines
                    .GroupBy(rl => rl.id_product)
                    .ToDictionary(g => g.Key, g => g.Sum(rl => rl.quantity));

                var ingredientUsage = new Dictionary<long, IngredientUsage>();

                foreach (var recipe in recipes)
                {
                    if (productQuantities.ContainsKey(recipe.id_product))
                    {
                        long productQuantity = productQuantities[recipe.id_product];
                        long ingredientQuantity = recipe.quantity * productQuantity;

                        if (ingredientUsage.ContainsKey(recipe.id_ingredient))
                        {
                            ingredientUsage[recipe.id_ingredient].TotalQuantity += ingredientQuantity;
                        }
                        else
                        {
                            ingredientUsage[recipe.id_ingredient] = new IngredientUsage
                            {
                                IngredientId = recipe.id_ingredient,
                                TotalQuantity = ingredientQuantity
                            };
                        }
                    }
                }

                var ingredientIds = ingredientUsage.Keys.ToList();
                var ingredients = _context.Ingredients
                    .Where(i => ingredientIds.Contains(i.id_ingredient))
                    .ToDictionary(i => i.id_ingredient, i => i);

                var reportData = new List<IngredientReportItem>();
                decimal totalCost = 0;

                foreach (var kvp in ingredientUsage)
                {
                    if (ingredients.ContainsKey(kvp.Key))
                    {
                        var ingredient = ingredients[kvp.Key];
                        var usage = kvp.Value;
                        decimal ingredientCost = usage.TotalQuantity * ingredient.price;

                        reportData.Add(new IngredientReportItem
                        {
                            Ингредиент = ingredient.ingredient,
                            Количество = usage.TotalQuantity,
                            ЕдиницаИзмерения = "гр",   
                            ЦенаЗаГрамм = ingredient.price,
                            ОбщаяСтоимость = ingredientCost
                        });

                        totalCost += ingredientCost;
                    }
                }

                reportData = reportData.OrderBy(r => r.Ингредиент).ToList();

                dgvIngredientsReport.DataSource = reportData;

                ConfigureReportColumns();

                UpdateStatistics(releases.Count, reportData.Count, totalCost);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки отчета: {ex.Message}\n\nДетали: {ex.InnerException?.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureReportColumns()
        {
            dgvIngredientsReport.AutoGenerateColumns = false;
            dgvIngredientsReport.Columns.Clear();

            dgvIngredientsReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ингредиент",
                HeaderText = "Наименование ингредиента",
                Width = 220,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                }
            });

            dgvIngredientsReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Количество",
                HeaderText = "Количество",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            dgvIngredientsReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ЕдиницаИзмерения",
                HeaderText = "Ед. изм.",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            dgvIngredientsReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ЦенаЗаГрамм",
                HeaderText = "Цена за ед., руб.",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "C2"
                }
            });

            dgvIngredientsReport.Columns.Add(new DataGridViewTextBoxColumn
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

        private void UpdateStatistics(int releaseCount, int ingredientsCount, decimal totalCost)
        {
            lblPeriod.Text = $"Период: {dtpFrom.Value:dd.MM.yyyy} - {dtpTo.Value:dd.MM.yyyy}";
            lblTotalIngredients.Text = $"Выпусков: {releaseCount} | Ингредиентов: {ingredientsCount}";
            lblTotalCost.Text = $"Общая стоимость ингредиентов: {totalCost:C2}";
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadIngredientsReport();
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
                if (dgvIngredientsReport.Rows.Count == 0)
                {
                    MessageBox.Show("Нет данных для экспорта",
                        "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV файлы (*.csv)|*.csv|Текстовые файлы (*.txt)|*.txt",
                    FileName = $"Расход_ингредиентов_{DateTime.Now:yyyyMMdd_HHmmss}",
                    Title = "Экспорт отчета"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(dgvIngredientsReport, saveFileDialog.FileName);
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

        private void IngredientReportForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void IngredientReportForm_Load(object sender, EventArgs e)
        {
        }

        private class IngredientUsage
        {
            public long IngredientId { get; set; }
            public long TotalQuantity { get; set; }
        }

        public class IngredientReportItem
        {
            public string Ингредиент { get; set; }
            public long Количество { get; set; }
            public string ЕдиницаИзмерения { get; set; }
            public decimal ЦенаЗаГрамм { get; set; }
            public decimal ОбщаяСтоимость { get; set; }
        }

        private void IngredientReportForm_Load_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}