using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConfectioneryManager.Models;

namespace ConfectioneryManager.Forms
{
    public partial class ProductsForm : Form
    {
        private ConfectioneryContext _context;
        public ProductsForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();

            this.Resize += ProductsForm_Resize;
            dgvProducts.Resize += dgvProducts_Resize;

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = _context.Products.ToList();

                dgvProducts.SuspendLayout();

                ConfigureGridViewAppearance();

                dgvProducts.AutoGenerateColumns = false;
                dgvProducts.DataSource = products;

                if (dgvProducts.Columns.Count == 0)
                {
                    dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "id_product",
                        HeaderText = "ID",
                        Width = 60,
                        MinimumWidth = 50,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            Font = new Font(dgvProducts.DefaultCellStyle.Font, FontStyle.Bold)
                        }
                    });

                    dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "product",
                        HeaderText = "Наименование изделия",
                        Width = 300,   
                        MinimumWidth = 150,
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,  
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleLeft,
                            Padding = new Padding(5, 0, 0, 0)
                        }
                    });

                    dgvProducts.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "price",
                        HeaderText = "Цена, руб.",
                        Width = 120,
                        MinimumWidth = 100,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleRight,
                            Format = "N2"     
                        }
                    });
                }

                SetupRowColors();

                dgvProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;

                dgvProducts.ResumeLayout(true);

                UpdateStatusLabel(products.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void ConfigureGridViewAppearance()
        {
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvProducts.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProducts.ColumnHeadersHeight = 35;

            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvProducts.BorderStyle = BorderStyle.Fixed3D;
            dgvProducts.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProducts.GridColor = SystemColors.ControlLight;

            dgvProducts.RowTemplate.Height = 28;

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.ReadOnly = true;
        }

        private void SetupRowColors()
        {
            dgvProducts.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvProducts.RowsDefaultCellStyle.BackColor = Color.White;
        }

        private void UpdateStatusLabel(int count)
        {
            foreach (Control control in Controls)
            {
                if (control is Label lbl && (lbl.Name == "lblStatus" || lbl.Name == "lblCount"))
                {
                    lbl.Text = $"Найдено изделий: {count}";
                    break;
                }
            }
        }

        private void ProductsForm_Resize(object sender, EventArgs e)
        {
            if (dgvProducts.Columns.Count > 0 && dgvProducts.Width > 0)
            {
            }
        }

        private void dgvProducts_Resize(object sender, EventArgs e)
        {
            AutoSizeColumns();
        }

        private void AutoSizeColumns()
        {
            if (dgvProducts.Columns.Count == 0 || dgvProducts.Width <= 0)
                return;

            int fixedWidth = dgvProducts.Columns["id_product"].Width + dgvProducts.Columns["price"].Width;

            int scrollBarWidth = dgvProducts.Controls.OfType<VScrollBar>().FirstOrDefault()?.Width ?? 0;

            int availableWidth = dgvProducts.ClientSize.Width - fixedWidth - scrollBarWidth - 2;

            if (availableWidth > 150)     
            {
                dgvProducts.Columns["product"].Width = availableWidth;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ProductEditForm(null, _context))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var product = dgvProducts.CurrentRow.DataBoundItem as Product;
                if (product != null)
                {
                    _context.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
                    using (var form = new ProductEditForm(product, _context))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadProducts();
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null)
            {
                var product = dgvProducts.CurrentRow.DataBoundItem as Product;
                if (product != null)
                {
                    var result = MessageBox.Show($"Удалить изделие '{product.product}'?",
                                               "Подтверждение удаления",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _context.Products.Remove(product);
                            _context.SaveChanges();
                            LoadProducts();

                            MessageBox.Show($"Изделие '{product.product}' успешно удален",
                                          "Успех",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Не удалось удалить изделие '{product.product}'.\n\n" +
                                          "Причина: изделие используется в других записях базы данных.\n" +
                                          "(выпуски продукции, рецепты и т.д.)\n\n",
                                          "Невозможно удалить",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var filtered = _context.Products.Where(p => p.product.Contains(txtSearch.Text)).ToList();
                dgvProducts.DataSource = filtered;
            }
            else
            {
                LoadProducts();
            }
        }
        private void ProductsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
