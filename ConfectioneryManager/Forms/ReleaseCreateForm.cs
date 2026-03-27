using ConfectioneryManager.Models;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ConfectioneryManager.Forms
{
    public partial class ReleaseCreateForm : Form
    {
        private ConfectioneryContext _context;
        private List<ReleaseItem> _releaseItems;
        private DateTime _selectedDate;
        private bool _dateConfirmed = false;

        public class ReleaseItem
        {
            public long ProductId { get; set; }
            public string ProductName { get; set; }
            public long Quantity { get; set; }
            public int RowNumber { get; set; }
        }

        public ReleaseCreateForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();
            _releaseItems = new List<ReleaseItem>();
            _selectedDate = DateTime.Today;
            InitializeForm();
        }

        private void InitializeForm()
        {
            dtpReleaseDate.Value = DateTime.Today;
            _selectedDate = dtpReleaseDate.Value.Date;

            LoadProductsComboBox();
            ConfigureDataGridView();
            ClearForm();
            UpdateInterfaceState();
        }

        private void LoadProductsComboBox()
        {
            try
            {
                var products = _context.Products
                    .OrderBy(p => p.product)
                    .ToList();

                cmbProduct.DisplayMember = "product";
                cmbProduct.ValueMember = "id_product";
                cmbProduct.DataSource = products;
                cmbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки продуктов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridView()
        {
            dgvReleaseLines.AutoGenerateColumns = false;
            dgvReleaseLines.Columns.Clear();

            dgvReleaseLines.RowHeadersVisible = false;
            dgvReleaseLines.AllowUserToAddRows = false;
            dgvReleaseLines.AllowUserToDeleteRows = false;
            dgvReleaseLines.AllowUserToResizeRows = false;
            dgvReleaseLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReleaseLines.MultiSelect = false;

            dgvReleaseLines.EnableHeadersVisualStyles = false;
            dgvReleaseLines.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvReleaseLines.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReleaseLines.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReleaseLines.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvReleaseLines.ColumnHeadersHeight = 35;

            dgvReleaseLines.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvReleaseLines.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvReleaseLines.BorderStyle = BorderStyle.Fixed3D;
            dgvReleaseLines.GridColor = SystemColors.ControlLight;

            dgvReleaseLines.RowTemplate.Height = 28;

            dgvReleaseLines.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvReleaseLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "RowNumber",
                HeaderText = "№",
                Width = 50,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font(dgvReleaseLines.Font, FontStyle.Bold)
                }
            });

            dgvReleaseLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Наименование продукции",
                Width = 250,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                }
            });

            dgvReleaseLines.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Количество, шт.",
                Width = 150,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            var deleteColumn = new DataGridViewButtonColumn
            {
                Text = "✕",
                UseColumnTextForButtonValue = true,
                Width = 50,
                HeaderText = "",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font(dgvReleaseLines.Font, FontStyle.Bold)
                }
            };
            dgvReleaseLines.Columns.Add(deleteColumn);

            dgvReleaseLines.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void ClearForm()
        {
            _releaseItems.Clear();
            RefreshDataGridView();
            nudQuantity.Value = 1;
            cmbProduct.SelectedIndex = -1;
            _dateConfirmed = false;
        }

        private void RefreshDataGridView()
        {
            for (int i = 0; i < _releaseItems.Count; i++)
            {
                _releaseItems[i].RowNumber = i + 1;
            }

            dgvReleaseLines.DataSource = null;
            dgvReleaseLines.DataSource = _releaseItems.ToList();

        }

        private void btnConfirmDate_Click(object sender, EventArgs e)
        {
            _selectedDate = dtpReleaseDate.Value.Date;
            _dateConfirmed = true;

            CheckExistingRelease();
            UpdateInterfaceState();

            MessageBox.Show($"✅ Дата установлена: {_selectedDate:dd.MM.yyyy}\n\n" +
                          "Теперь можно добавлять продукты в выпуск.",
                          "Дата подтверждена",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }

        private void CheckExistingRelease()
        {
            try
            {
                var existingRelease = _context.ReleaseDates
                    .FirstOrDefault(rd => rd.date_realease.Date == _selectedDate);

                if (existingRelease != null)
                {
                    btnSaveRelease.Text = "Обновить";

                    var result = MessageBox.Show(
                        $"Загрузить данные существующего выпуска #{existingRelease.id_release}?",
                        "Загрузка данных",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        LoadExistingReleaseData(existingRelease.id_release);
                    }
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void LoadExistingReleaseData(long releaseId)
        {
            try
            {
                var releaseLines = _context.ReleaseLines
                    .Where(rl => rl.id_release == releaseId)
                    .OrderBy(rl => rl.number)
                    .ToList();

                var productIds = releaseLines.Select(rl => rl.id_product).ToList();
                var products = _context.Products
                    .Where(p => productIds.Contains(p.id_product))
                    .ToDictionary(p => p.id_product, p => p.product);

                _releaseItems.Clear();
                foreach (var line in releaseLines)
                {
                    _releaseItems.Add(new ReleaseItem
                    {
                        ProductId = line.id_product,
                        ProductName = products.ContainsKey(line.id_product)
                            ? products[line.id_product]
                            : $"Продукт #{line.id_product}",
                        Quantity = line.quantity,
                        RowNumber = (int)line.number
                    });
                }

                RefreshDataGridView();
                MessageBox.Show($"Загружено {_releaseItems.Count} продуктов из существующего выпуска",
                              "Данные загружены",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateInterfaceState()
        {
            bool enabled = _dateConfirmed;

            cmbProduct.Enabled = enabled;
            nudQuantity.Enabled = enabled;
            btnAddLine.Enabled = enabled;
            dgvReleaseLines.Enabled = enabled;
            btnSaveRelease.Enabled = enabled && _releaseItems.Count > 0;

            if (_dateConfirmed)
            {
                lblDateStatus.Text = $"✅ Дата подтверждена: {_selectedDate:dd.MM.yyyy}";
                lblDateStatus.ForeColor = Color.Green;
            }
            else
            {
                lblDateStatus.Text = "⚠️ Выберите и подтвердите дату выпуска";
                lblDateStatus.ForeColor = Color.Orange;
            }
        }

        private void dtpReleaseDate_ValueChanged(object sender, EventArgs e)
        {
            if (_dateConfirmed)
            {
                var result = MessageBox.Show(
                    "Изменение даты сбросит подтверждение. Продолжить?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    dtpReleaseDate.Value = _selectedDate;
                    return;
                }

                _dateConfirmed = false;
                UpdateInterfaceState();
            }

            lblDateStatus.Text = $"Выбрана дата: {dtpReleaseDate.Value:dd.MM.yyyy} (не подтверждена)";
            lblDateStatus.ForeColor = Color.Gray;
        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {
            if (!_dateConfirmed)
            {
                MessageBox.Show("Сначала подтвердите дату выпуска", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите продукт", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudQuantity.Value <= 0)
            {
                MessageBox.Show("Введите количество больше 0", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long productId = (long)cmbProduct.SelectedValue;
            string productName = cmbProduct.Text;
            long quantity = (long)nudQuantity.Value;

            var existingItem = _releaseItems.FirstOrDefault(item => item.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
            }
            else
            {
                _releaseItems.Add(new ReleaseItem
                {
                    ProductId = productId,
                    ProductName = productName,
                    Quantity = quantity,
                    RowNumber = _releaseItems.Count + 1
                });
            }

            RefreshDataGridView();
            UpdateInterfaceState();
            nudQuantity.Value = 1;
        }

        private void dgvReleaseLines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 3 && e.RowIndex < _releaseItems.Count)
            {
                _releaseItems.RemoveAt(e.RowIndex);
                RefreshDataGridView();
                UpdateInterfaceState();
            }
        }

        private void btnSaveRelease_Click(object sender, EventArgs e)
        {
            if (!_dateConfirmed)
            {
                MessageBox.Show("Сначала подтвердите дату выпуска", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_releaseItems.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один продукт в выпуск", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var existingRelease = _context.ReleaseDates
                    .FirstOrDefault(rd => rd.date_realease.Date == _selectedDate);

                bool isUpdate = (existingRelease != null);

                if (isUpdate)
                {
                    var result = MessageBox.Show(
                        $"Вы уверены, что хотите обновить выпуск #{existingRelease.id_release}?\n" +
                        "Все старые данные будут заменены.",
                        "Подтверждение обновления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                        return;
                }

                using (var transaction = _context.Database.BeginTransaction())
                {
                    ReleaseDate releaseDate;

                    if (isUpdate)
                    {
                        releaseDate = existingRelease;
                        releaseDate.date_realease = _selectedDate;

                        var oldLines = _context.ReleaseLines
                            .Where(rl => rl.id_release == releaseDate.id_release)
                            .ToList();
                        _context.ReleaseLines.RemoveRange(oldLines);
                    }
                    else
                    {
                        releaseDate = new ReleaseDate
                        {
                            date_realease = _selectedDate
                        };
                        _context.ReleaseDates.Add(releaseDate);
                    }

                    _context.SaveChanges();

                    for (int i = 0; i < _releaseItems.Count; i++)
                    {
                        var item = _releaseItems[i];
                        var releaseLine = new ReleaseLine
                        {
                            id_release = releaseDate.id_release,
                            id_product = item.ProductId,
                            number = i + 1,
                            quantity = item.Quantity
                        };
                        _context.ReleaseLines.Add(releaseLine);
                    }

                    _context.SaveChanges();
                    transaction.Commit();

                    string action = isUpdate ? "обновлен" : "создан";
                    string message = $"✅ Выпуск успешно {action}!\n\n" +
                                   $"📅 Дата: {_selectedDate:dd.MM.yyyy}\n" +
                                   $"📦 Продуктов: {_releaseItems.Count}\n" +
                                   $"🧮 Количество: {_releaseItems.Sum(r => r.Quantity)} шт.\n" +
                                   $"🏷️ ID: #{releaseDate.id_release}";

                    MessageBox.Show(message, "Успешно",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ReleaseCreateForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void ReleaseCreateForm_Load(object sender, EventArgs e)
        {

        }
    }
}