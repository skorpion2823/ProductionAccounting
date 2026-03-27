using ConfectioneryManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ConfectioneryManager.Forms
{
    public partial class ReleaseViewForm : Form
    {
        private ConfectioneryContext _context;

        public ReleaseViewForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();

            ConfigureDataGridViews();

            dgvReleases.CellClick += dgvReleases_CellClick;

            LoadReleases();
        }

        private void ConfigureDataGridViews()
        {
            ConfigureMainDataGridView();

            ConfigureDetailsDataGridView();
        }

        private void ConfigureMainDataGridView()
        {
            dgvReleases.RowHeadersVisible = false;
            dgvReleases.AllowUserToAddRows = false;
            dgvReleases.AllowUserToDeleteRows = false;
            dgvReleases.AllowUserToResizeRows = false;
            dgvReleases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReleases.MultiSelect = false;
            dgvReleases.ReadOnly = true;

            dgvReleases.EnableHeadersVisualStyles = false;
            dgvReleases.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvReleases.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReleases.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReleases.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReleases.ColumnHeadersHeight = 35;

            dgvReleases.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvReleases.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvReleases.BorderStyle = BorderStyle.Fixed3D;
            dgvReleases.GridColor = SystemColors.ControlLight;

            dgvReleases.RowTemplate.Height = 28;

            dgvReleases.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvReleases.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void ConfigureDetailsDataGridView()
        {
            dgvDetails.RowHeadersVisible = false;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AllowUserToDeleteRows = false;
            dgvDetails.AllowUserToResizeRows = false;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.MultiSelect = false;
            dgvDetails.ReadOnly = true;

            dgvDetails.EnableHeadersVisualStyles = false;
            dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDetails.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetails.ColumnHeadersHeight = 35;

            dgvDetails.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvDetails.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvDetails.BorderStyle = BorderStyle.Fixed3D;
            dgvDetails.GridColor = SystemColors.ControlLight;

            dgvDetails.RowTemplate.Height = 28;

            dgvDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void LoadReleases()
        {
            LoadReleasesWithFilter();
        }

        private void LoadReleasesWithFilter(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var query = _context.ReleaseDates.AsQueryable();

                if (fromDate.HasValue)
                {
                    query = query.Where(rd => rd.date_realease >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    query = query.Where(rd => rd.date_realease <= toDate.Value);
                }

                var releases = query
                    .OrderByDescending(rd => rd.date_realease)
                    .ToList();

                var data = new List<object>();
                foreach (var release in releases)
                {
                    data.Add(new
                    {
                        ReleaseId = release.id_release,
                        Дата = release.date_realease.ToString("dd.MM.yyyy"),
                        Продуктов = _context.ReleaseLines.Count(rl => rl.id_release == release.id_release),
                        Количество = _context.ReleaseLines.Where(rl => rl.id_release == release.id_release)
                                            .Sum(rl => (long?)rl.quantity) ?? 0,
                        Стоимость = CalculateCost(release.id_release)
                    });
                }

                dgvReleases.DataSource = null;
                dgvReleases.DataSource = data;

                dgvReleases.AutoGenerateColumns = false;
                dgvReleases.Columns.Clear();

                dgvReleases.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Дата",
                    HeaderText = "Дата выпуска",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });

                dgvReleases.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Продуктов",
                    HeaderText = "Видов продукции",
                    Width = 120,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleCenter
                    }
                });

                dgvReleases.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Количество",
                    HeaderText = "Общее количество, шт.",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "N0"
                    }
                });

                var costColumn = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = "Стоимость",
                    HeaderText = "Общая стоимость, руб.",
                    Width = 150,
                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Alignment = DataGridViewContentAlignment.MiddleRight,
                        Format = "C2"
                    }
                };
                dgvReleases.Columns.Add(costColumn);

                if (Controls.Find("lblStatus", true).FirstOrDefault() is Label statusLabel)
                {
                    statusLabel.Text = $"Найдено выпусков: {releases.Count}";
                }

                if (dgvReleases.Rows.Count > 0)
                {
                    dgvReleases.Rows[0].Selected = true;
                    LoadSelectedReleaseDetails(0);      
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private decimal CalculateCost(long releaseId)
        {
            var lines = _context.ReleaseLines.Where(rl => rl.id_release == releaseId).ToList();
            decimal total = 0;

            foreach (var line in lines)
            {
                var product = _context.Products.FirstOrDefault(p => p.id_product == line.id_product);
                if (product != null)
                {
                    total += line.quantity * product.price;
                }
            }

            return total;
        }

        private void dgvReleases_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                LoadSelectedReleaseDetails(e.RowIndex);
            }
        }

        private void dgvReleases_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvReleases.CurrentRow != null)
            {
                LoadSelectedReleaseDetails(dgvReleases.CurrentRow.Index);
            }
        }

        private void LoadSelectedReleaseDetails(int rowIndex)
        {
            try
            {
                if (rowIndex < dgvReleases.Rows.Count)
                {
                    var row = dgvReleases.Rows[rowIndex];

                    if (row.DataBoundItem != null)
                    {
                        var item = row.DataBoundItem;
                        var idProperty = item.GetType().GetProperty("ReleaseId");
                        if (idProperty != null)
                        {
                            long releaseId = (long)idProperty.GetValue(item);
                            LoadReleaseDetails(releaseId);
                            return;
                        }
                    }

                    if (dgvReleases.Columns.Contains("ReleaseId"))
                    {
                        var idCell = row.Cells["ReleaseId"];
                        if (idCell != null && idCell.Value != null)
                        {
                            long releaseId = Convert.ToInt64(idCell.Value);
                            LoadReleaseDetails(releaseId);
                            return;
                        }
                    }

                    if (dgvReleases.Columns.Count > 0)
                    {
                        var firstCell = row.Cells[0];
                        if (firstCell.Value != null)
                        {
                            long releaseId = Convert.ToInt64(firstCell.Value);
                            LoadReleaseDetails(releaseId);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выбора строки: {ex.Message}", "Ошибка");
            }
        }

        private void LoadReleaseDetails(long releaseId)
        {
            try
            {
                var lines = _context.ReleaseLines
                    .Where(rl => rl.id_release == releaseId)
                    .OrderBy(rl => rl.number)
                    .ToList();

                if (lines.Count == 0)
                {
                    dgvDetails.DataSource = null;
                    return;
                }

                var details = new List<object>();
                foreach (var line in lines)
                {
                    var product = _context.Products.FirstOrDefault(p => p.id_product == line.id_product);
                    details.Add(new
                    {
                        Номер = line.number,
                        Продукт = product?.product ?? $"Продукт #{line.id_product}",
                        Количество = line.quantity,
                        Цена = product?.price ?? 0,
                        Стоимость = line.quantity * (product?.price ?? 0)
                    });
                }

                dgvDetails.DataSource = null;
                dgvDetails.DataSource = details;

                ConfigureDetailsColumns();

                if (dgvDetails.Columns.Contains("Цена"))
                {
                    dgvDetails.Columns["Цена"].DefaultCellStyle.Format = "C2";
                    dgvDetails.Columns["Цена"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns.Contains("Стоимость"))
                {
                    dgvDetails.Columns["Стоимость"].DefaultCellStyle.Format = "C2";
                    dgvDetails.Columns["Стоимость"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                if (dgvDetails.Columns.Contains("Количество"))
                {
                    dgvDetails.Columns["Количество"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetails.Columns["Количество"].DefaultCellStyle.Format = "N0";
                }
                if (dgvDetails.Columns.Contains("Номер"))
                {
                    dgvDetails.Columns["Номер"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (dgvDetails.Columns.Contains("Продукт"))
                {
                    dgvDetails.Columns["Продукт"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей: {ex.Message}", "Ошибка");
            }
        }

        private void ConfigureDetailsColumns()
        {
            if (dgvDetails.Columns.Contains("Номер"))
            {
                dgvDetails.Columns["Номер"].Width = 50;
                dgvDetails.Columns["Номер"].HeaderText = "№";
            }

            if (dgvDetails.Columns.Contains("Продукт"))
            {
                dgvDetails.Columns["Продукт"].Width = 200;
                dgvDetails.Columns["Продукт"].HeaderText = "Наименование продукции";
                dgvDetails.Columns["Продукт"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvDetails.Columns.Contains("Количество"))
            {
                dgvDetails.Columns["Количество"].Width = 120;
                dgvDetails.Columns["Количество"].HeaderText = "Количество, шт.";
            }

            if (dgvDetails.Columns.Contains("Цена"))
            {
                dgvDetails.Columns["Цена"].Width = 100;
                dgvDetails.Columns["Цена"].HeaderText = "Цена, руб.";
            }

            if (dgvDetails.Columns.Contains("Стоимость"))
            {
                dgvDetails.Columns["Стоимость"].Width = 120;
                dgvDetails.Columns["Стоимость"].HeaderText = "Стоимость, руб.";
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            DateTime? fromDate = null;
            DateTime? toDate = null;

            if (Controls.Find("dtpFrom", true).FirstOrDefault() is DateTimePicker dtpFrom)
            {
                fromDate = dtpFrom.Value.Date;
            }

            if (Controls.Find("dtpTo", true).FirstOrDefault() is DateTimePicker dtpTo)
            {
                toDate = dtpTo.Value.Date;
            }

            LoadReleasesWithFilter(fromDate, toDate);
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            if (Controls.Find("dtpFrom", true).FirstOrDefault() is DateTimePicker dtpFrom)
            {
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
            }

            if (Controls.Find("dtpTo", true).FirstOrDefault() is DateTimePicker dtpTo)
            {
                dtpTo.Value = DateTime.Today;
            }

            LoadReleasesWithFilter();   
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadReleasesWithFilter();   
        }

        private void ReleaseViewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void ReleaseViewForm_Load(object sender, EventArgs e)
        {

        }

        private void dgvReleases_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}