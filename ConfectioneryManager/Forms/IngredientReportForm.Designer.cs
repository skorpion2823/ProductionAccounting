namespace ConfectioneryManager.Forms
{
    partial class IngredientReportForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            btnGenerateReport = new Button();
            btnResetDates = new Button();
            dgvIngredientsReport = new DataGridView();
            lblPeriod = new Label();
            lblTotalIngredients = new Label();
            lblTotalCost = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvIngredientsReport).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(15, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(28, 25);
            label1.TabIndex = 0;
            label1.Text = "С:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(15, 56);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 25);
            label2.TabIndex = 1;
            label2.Text = "По:";
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(62, 15);
            dtpFrom.Margin = new Padding(4, 4, 4, 4);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(186, 31);
            dtpFrom.TabIndex = 2;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(62, 52);
            dtpTo.Margin = new Padding(4, 4, 4, 4);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(186, 31);
            dtpTo.TabIndex = 3;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(275, 15);
            btnGenerateReport.Margin = new Padding(4, 4, 4, 4);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(188, 38);
            btnGenerateReport.TabIndex = 4;
            btnGenerateReport.Text = "Сформировать отчет";
            btnGenerateReport.UseVisualStyleBackColor = true;
            // 
            // btnResetDates
            // 
            btnResetDates.Location = new Point(275, 60);
            btnResetDates.Margin = new Padding(4, 4, 4, 4);
            btnResetDates.Name = "btnResetDates";
            btnResetDates.Size = new Size(188, 38);
            btnResetDates.TabIndex = 5;
            btnResetDates.Text = "Сбросить даты";
            btnResetDates.UseVisualStyleBackColor = true;
            // 
            // dgvIngredientsReport
            // 
            dgvIngredientsReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIngredientsReport.ColumnHeadersHeight = 29;
            dgvIngredientsReport.Location = new Point(15, 138);
            dgvIngredientsReport.Margin = new Padding(4, 4, 4, 4);
            dgvIngredientsReport.Name = "dgvIngredientsReport";
            dgvIngredientsReport.RowHeadersWidth = 51;
            dgvIngredientsReport.Size = new Size(1108, 410);
            dgvIngredientsReport.TabIndex = 6;
            // 
            // lblPeriod
            // 
            lblPeriod.AutoSize = true;
            lblPeriod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPeriod.Location = new Point(15, 112);
            lblPeriod.Margin = new Padding(4, 0, 4, 0);
            lblPeriod.Name = "lblPeriod";
            lblPeriod.Size = new Size(90, 25);
            lblPeriod.TabIndex = 7;
            lblPeriod.Text = "Период: ";
            // 
            // lblTotalIngredients
            // 
            lblTotalIngredients.AutoSize = true;
            lblTotalIngredients.Location = new Point(312, 112);
            lblTotalIngredients.Margin = new Padding(4, 0, 4, 0);
            lblTotalIngredients.Name = "lblTotalIngredients";
            lblTotalIngredients.Size = new Size(261, 25);
            lblTotalIngredients.TabIndex = 8;
            lblTotalIngredients.Text = "Выпусков: 0 | Ингредиентов: 0";
            // 
            // lblTotalCost
            // 
            lblTotalCost.AutoSize = true;
            lblTotalCost.Location = new Point(688, 112);
            lblTotalCost.Margin = new Padding(4, 0, 4, 0);
            lblTotalCost.Name = "lblTotalCost";
            lblTotalCost.Size = new Size(286, 25);
            lblTotalCost.TabIndex = 9;
            lblTotalCost.Text = "Общая стоимость ингредиентов: ";
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(dtpFrom);
            panel1.Controls.Add(dtpTo);
            panel1.Controls.Add(btnGenerateReport);
            panel1.Controls.Add(btnResetDates);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 4, 4, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1138, 106);
            panel1.TabIndex = 11;
            panel1.Paint += panel1_Paint;
            // 
            // IngredientReportForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 562);
            Controls.Add(panel1);
            Controls.Add(lblTotalCost);
            Controls.Add(lblTotalIngredients);
            Controls.Add(lblPeriod);
            Controls.Add(dgvIngredientsReport);
            Margin = new Padding(4, 4, 4, 4);
            MinimumSize = new Size(1017, 607);
            Name = "IngredientReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по расходу ингредиентов";
            Load += IngredientReportForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvIngredientsReport).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private Button btnGenerateReport;
        private Button btnResetDates;
        private DataGridView dgvIngredientsReport;
        private Label lblPeriod;
        private Label lblTotalIngredients;
        private Label lblTotalCost;
        private Panel panel1;
    }
}