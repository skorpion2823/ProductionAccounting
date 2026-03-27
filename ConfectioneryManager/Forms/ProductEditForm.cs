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
    public partial class ProductEditForm : Form
    {
        private Product _product;
        private ConfectioneryContext _context;
        public ProductEditForm(Product product, ConfectioneryContext context)
        {
            InitializeComponent();
            _context = context;
            _product = product;

            if (product == null)
            {
                _product = new Product();
                Text = "Новое изделие";
            }
            else
            {
                Text = "Редактирование изделия";
                txtName.Text = _product.product;
                numPrice.Value = _product.price;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название изделия", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _product.product = txtName.Text;
                _product.price = numPrice.Value;
                if(_product.id_product == 0)
                {
                    _context.Products.Add(_product);
                }
                else
                {
                    var existingProduct = _context.Products.Find(_product.id_product);
                    if (existingProduct != null)
                    {
                        existingProduct.product = _product.product;
                        existingProduct.price = _product.price;
                    }
                    else
                    {
                        _context.Products.Attach(_product);
                        _context.Entry(_product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    }
                }
                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
