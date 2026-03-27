using ConfectioneryManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ConfectioneryManager.Models;
using Microsoft.EntityFrameworkCore;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ConfectioneryManager.Forms
{
    public partial class RecipesForm : Form
    {
        private ConfectioneryContext _context;
        private List<Product> _products;
        private List<Ingredient> _ingredients;

        public RecipesForm()
        {
            InitializeComponent();
            _context = new ConfectioneryContext();

            ConfigureDataGridView();

            LoadData();

            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;
            txtSearch.TextChanged += txtFilter_TextChanged;
            comboBox1.SelectedIndexChanged += cmbProduct_SelectedIndexChanged;
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.ColumnHeadersHeight = 35;

            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.Black;

            dataGridView1.BorderStyle = BorderStyle.Fixed3D;
            dataGridView1.GridColor = SystemColors.ControlLight;

            dataGridView1.RowTemplate.Height = 28;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
        }

        private void LoadData()
        {
            try
            {
                _products = _context.Products.ToList();
                _ingredients = _context.Ingredients.ToList();

                comboBox1.DataSource = _products;
                comboBox1.DisplayMember = "product";
                comboBox1.ValueMember = "id_product";

                comboBox2.DataSource = _ingredients;
                comboBox2.DisplayMember = "ingredient";
                comboBox2.ValueMember = "id_ingredient";

                LoadRecipes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void LoadRecipes()
        {
            try
            {
                var recipes = _context.Recipes
                    .Include(r => r.Product)
                    .Include(r => r.Ingredient)
                    .ToList();

                DisplayRecipes(recipes);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рецептов: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void DisplayRecipes(List<Recipe> recipes)
        {
            dataGridView1.SuspendLayout();

            var displayList = new List<object>();

            var groupedByProduct = recipes
                .GroupBy(r => r.Product?.product ?? "Неизвестно")
                .OrderBy(g => g.Key);

            int rowNumber = 1;
            foreach (var productGroup in groupedByProduct)
            {
                var sortedRecipes = productGroup.OrderBy(r => r.number);

                foreach (var recipe in sortedRecipes)
                {
                    displayList.Add(new
                    {
                        Number = rowNumber++,
                        ProductName = recipe.Product?.product ?? "Неизвестно",
                        IngredientName = recipe.Ingredient?.ingredient ?? "Неизвестно",
                        Order = recipe.number,
                        Quantity = recipe.quantity
                    });
                }
            }

            dataGridView1.DataSource = displayList;

            if (dataGridView1.Columns.Contains("Number"))
            {
                dataGridView1.Columns["Number"].HeaderText = "№";
                dataGridView1.Columns["Number"].Width = 50;
                dataGridView1.Columns["Number"].DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter,
                    Font = new Font(dataGridView1.Font, FontStyle.Bold)
                };
            }

            if (dataGridView1.Columns.Contains("ProductName"))
            {
                dataGridView1.Columns["ProductName"].HeaderText = "Изделие";
                dataGridView1.Columns["ProductName"].Width = 180;
                dataGridView1.Columns["ProductName"].DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                };
            }

            if (dataGridView1.Columns.Contains("IngredientName"))
            {
                dataGridView1.Columns["IngredientName"].HeaderText = "Ингредиент";
                dataGridView1.Columns["IngredientName"].Width = 180;
                dataGridView1.Columns["IngredientName"].DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                };
            }

            if (dataGridView1.Columns.Contains("Order"))
            {
                dataGridView1.Columns["Order"].Visible = false;    
            }

            if (dataGridView1.Columns.Contains("Quantity"))
            {
                dataGridView1.Columns["Quantity"].HeaderText = "Количество";
                dataGridView1.Columns["Quantity"].Width = 100;
                dataGridView1.Columns["Quantity"].DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                };
            }

            dataGridView1.ResumeLayout(true);
        }

        private long GetNextNumberForProduct(long productId)
        {
            var maxNumber = _context.Recipes
                .Where(r => r.id_product == productId)
                .Max(r => (long?)r.number) ?? 0;

            return maxNumber + 1;   
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
                {
                    MessageBox.Show("Выберите изделие и ингредиент",
                                  "Ошибка",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                if (!long.TryParse(textBox2.Text, out long quantity) || quantity <= 0)
                {
                    MessageBox.Show("Введите корректное количество (целое положительное число)",
                                  "Ошибка",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                var productId = (long)comboBox1.SelectedValue;
                var ingredientId = (long)comboBox2.SelectedValue;

                var existingRecipe = _context.Recipes
                    .FirstOrDefault(r => r.id_product == productId && r.id_ingredient == ingredientId);

                if (existingRecipe != null)
                {
                    MessageBox.Show("Этот ингредиент уже есть в рецепте этого изделия",
                                  "Ошибка",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    return;
                }

                long autoNumber = GetNextNumberForProduct(productId);

                var newRecipe = new Recipe
                {
                    id_product = productId,
                    id_ingredient = ingredientId,
                    number = autoNumber,   
                    quantity = quantity
                };

                _context.Recipes.Add(newRecipe);
                _context.SaveChanges();

                LoadRecipes();

                textBox2.Clear();

                MessageBox.Show($"Рецепт успешно добавлен\n" +
                              $"Изделие: {comboBox1.Text}\n" +
                              $"Ингредиент: {comboBox2.Text}\n" +
                              $"Порядковый номер: {autoNumber}\n" +
                              $"Количество: {quantity}",
                              "Успех",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления рецепта: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    var productName = dataGridView1.CurrentRow.Cells["ProductName"].Value?.ToString();
                    var ingredientName = dataGridView1.CurrentRow.Cells["IngredientName"].Value?.ToString();

                    if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(ingredientName))
                    {
                        MessageBox.Show("Не удалось получить данные о рецепте",
                                      "Ошибка",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                        return;
                    }

                    var product = _context.Products.FirstOrDefault(p => p.product == productName);
                    var ingredient = _context.Ingredients.FirstOrDefault(i => i.ingredient == ingredientName);

                    if (product == null || ingredient == null)
                    {
                        MessageBox.Show("Не удалось найти изделие или ингредиент",
                                      "Ошибка",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Warning);
                        return;
                    }

                    var result = MessageBox.Show(
                        $"Удалить ингредиент из рецепта?\nИзделие: {productName}\nИнгредиент: {ingredientName}",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        var recipe = _context.Recipes
                            .FirstOrDefault(r => r.id_product == product.id_product &&
                                               r.id_ingredient == ingredient.id_ingredient);

                        if (recipe != null)
                        {
                            _context.Recipes.Remove(recipe);
                            _context.SaveChanges();

                            RenumberRecipesForProduct(product.id_product);

                            LoadRecipes();

                            MessageBox.Show("Ингредиент удален из рецепта",
                                          "Успех",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}",
                                  "Ошибка",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите рецепт для удаления",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }

        private void RenumberRecipesForProduct(long productId)
        {
            var recipes = _context.Recipes
                .Where(r => r.id_product == productId)
                .OrderBy(r => r.number)
                .ToList();

            int newNumber = 1;
            foreach (var recipe in recipes)
            {
                recipe.number = newNumber++;
            }

            _context.SaveChanges();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRecipes();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                var filtered = _context.Recipes
                    .Include(r => r.Product)
                    .Include(r => r.Ingredient)
                    .Where(r => (r.Product.product.Contains(txtSearch.Text) ||
                                r.Ingredient.ingredient.Contains(txtSearch.Text)))
                    .ToList();

                DisplayRecipes(filtered);
            }
            else
            {
                LoadRecipes();
            }
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue != null && comboBox1.SelectedValue is long productId)
            {
                long nextNumber = GetNextNumberForProduct(productId);

            }
        }

        private void RecipesForm_Load(object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbProduct_SelectedIndexChanged(sender, e);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void RecipesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _context?.Dispose();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void RecipesForm_Load_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}