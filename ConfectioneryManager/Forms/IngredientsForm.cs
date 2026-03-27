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
    public partial class IngredientsForm : Form
    {
        private ConfectioneryContext _context;

        public IngredientsForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            try
            {
                var ingredients = _context.Ingredients.ToList();
                dgvIngredients.AutoGenerateColumns = false;
                dgvIngredients.DataSource = ingredients;

                if (dgvIngredients.Columns.Count == 0)
                {
                    dgvIngredients.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "id_ingredient",
                        HeaderText = "ID",
                        Width = 60,
                        MinimumWidth = 50,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleCenter,
                            Font = new Font(dgvIngredients.Font, FontStyle.Bold)
                        }
                    });

                    dgvIngredients.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "ingredient",
                        HeaderText = "Наименование ингредиента",
                        Width = 250,
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleLeft,
                            Padding = new Padding(5, 0, 0, 0)
                        }
                    });

                    dgvIngredients.Columns.Add(new DataGridViewTextBoxColumn()
                    {
                        DataPropertyName = "price",
                        HeaderText = "Цена за грамм",
                        Width = 130,
                        DefaultCellStyle = new DataGridViewCellStyle
                        {
                            Alignment = DataGridViewContentAlignment.MiddleRight,
                            Format = "N2"     
                        }
                    });
                }

                ImproveGridViewAppearance();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void ImproveGridViewAppearance()
        {
            dgvIngredients.RowHeadersVisible = false;
            dgvIngredients.EnableHeadersVisualStyles = false;
            dgvIngredients.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvIngredients.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvIngredients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvIngredients.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvIngredients.ColumnHeadersHeight = 35;

            dgvIngredients.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngredients.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvIngredients.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvIngredients.BorderStyle = BorderStyle.Fixed3D;
            dgvIngredients.GridColor = SystemColors.ControlLight;

            dgvIngredients.RowTemplate.Height = 28;

            dgvIngredients.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dgvIngredients.AllowUserToAddRows = false;
            dgvIngredients.AllowUserToDeleteRows = false;
            dgvIngredients.AllowUserToResizeRows = false;
            dgvIngredients.ReadOnly = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadIngredients();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new IngredientEditForm(null, _context))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadIngredients();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.CurrentRow != null)
            {
                var ingredient = dgvIngredients.CurrentRow.DataBoundItem as Ingredient;
                if (ingredient != null)
                {
                    _context.Entry(ingredient).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
                    using (var form = new IngredientEditForm(ingredient, _context))
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadIngredients();
                        }
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvIngredients.CurrentRow != null)
            {
                var ingredient = dgvIngredients.CurrentRow.DataBoundItem as Ingredient;
                if (ingredient != null)
                {
                    var result = MessageBox.Show($"Удалить ингредиент '{ingredient.ingredient}'?",
                                               "Подтверждение удаления",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            _context.Ingredients.Remove(ingredient);
                            _context.SaveChanges();
                            LoadIngredients();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Не удалось удалить ингредиент '{ingredient.ingredient}'.\n\n" +
                                          "Причина: ингредиент используется в других записях.\n" +
                                          "(рецепты и другие связанные данные)\n\n" +
                                          "Сначала удалите связанные записи.",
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
                var filtered = _context.Ingredients
                    .Where(i => i.ingredient.Contains(txtSearch.Text))
                    .ToList();
                dgvIngredients.DataSource = filtered;
            }
            else
            {
                LoadIngredients();
            }
        }

        private void IngredientsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void dgvIngredients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void IngredientsForm_Load(object sender, EventArgs e)
        {

        }
    }
}