namespace ConfectioneryManager.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void íàñòðîéêèToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Ãëàâíàÿ_Click(object sender, EventArgs e)
        {

        }

        private void îò÷åòûToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void ïðîäóêòûToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new ProductsForm();
            form.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void ñïðàâî÷íèêèToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var form = new IngredientsForm();
            form.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var form = new RecipesForm();
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var form = new ReleaseCreateForm();
            form.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var form = new ReleaseViewForm();
            form.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var form = new ProductionReportForm();
            form.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var form = new IngredientReportForm();
            form.Show();
        }
    }
}
