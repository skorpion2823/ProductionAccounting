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
    public partial class IngredientEditForm : Form
    {
        private Ingredient _ingredient;
        private ConfectioneryContext _context;

        public IngredientEditForm(Ingredient ingredient, ConfectioneryContext context)
        {
            try
            {
                InitializeComponent();

                if (context == null)
                {
                    throw new ArgumentNullException(nameof(context), "Контекст БД не может быть null");
                }

                _context = context;
                _ingredient = ingredient;

                if (ingredient == null)
                {
                    _ingredient = new Ingredient();
                    Text = "Добавление нового ингредиента";
                }
                else
                {
                    Text = "Редактирование ингредиента";

                    if (!string.IsNullOrEmpty(ingredient.ingredient))
                    {
                        txtName.Text = _ingredient.ingredient;
                    }

                    if (numPrice.Minimum <= ingredient.price && ingredient.price <= numPrice.Maximum)
                    {
                        numPrice.Value = _ingredient.price;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации формы: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название ингредиента",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _ingredient.ingredient = txtName.Text;
                _ingredient.price = numPrice.Value;

                if (_ingredient.id_ingredient == 0)
                {
                    _context.Ingredients.Add(_ingredient);
                }
                else
                {
                    var existingIngredient = _context.Ingredients.Find(_ingredient.id_ingredient);
                    if (existingIngredient != null)
                    {
                        existingIngredient.ingredient = _ingredient.ingredient;
                        existingIngredient.price = _ingredient.price;
                    }
                    else
                    {
                        _context.Ingredients.Attach(_ingredient);
                        _context.Entry(_ingredient).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    }
                }

                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}",
                              "Ошибка",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void IngredientEditForm_Load(object sender, EventArgs e)
        {

        }
    }
} 