namespace ConfectioneryManager.Forms
{
    partial class ReleaseViewForm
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
            dtpFrom = new DateTimePicker();
            label2 = new Label();
            dtpTo = new DateTimePicker();
            label3 = new Label();
            btnFilter = new Button();
            btnResetFilter = new Button();
            btnRefresh = new Button();
            dgvReleases = new DataGridView();
            label4 = new Label();
            dgvDetails = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvReleases).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(24, 41);
            label1.Name = "label1";
            label1.Size = new Size(21, 19);
            label1.TabIndex = 3;
            label1.Text = "С:";
            // 
            // dtpFrom
            // 
            dtpFrom.Font = new Font("Segoe UI", 10F);
            dtpFrom.Location = new Point(52, 38);
            dtpFrom.Margin = new Padding(3, 2, 3, 2);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(160, 25);
            dtpFrom.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(236, 41);
            label2.Name = "label2";
            label2.Size = new Size(30, 19);
            label2.TabIndex = 5;
            label2.Text = "По:";
            // 
            // dtpTo
            // 
            dtpTo.Font = new Font("Segoe UI", 10F);
            dtpTo.Location = new Point(284, 39);
            dtpTo.Margin = new Padding(3, 2, 3, 2);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(160, 25);
            dtpTo.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(24, 7);
            label3.Name = "label3";
            label3.Size = new Size(110, 19);
            label3.TabIndex = 6;
            label3.Text = "Фильтр по дате:";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(24, 73);
            btnFilter.Margin = new Padding(3, 2, 3, 2);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(152, 28);
            btnFilter.TabIndex = 8;
            btnFilter.Text = "Применить фильтр";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(182, 73);
            btnResetFilter.Margin = new Padding(3, 2, 3, 2);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(127, 28);
            btnResetFilter.TabIndex = 9;
            btnResetFilter.Text = "Сбросить фильтр";
            btnResetFilter.UseVisualStyleBackColor = true;
            btnResetFilter.Click += btnResetFilter_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(314, 73);
            btnRefresh.Margin = new Padding(3, 2, 3, 2);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(105, 28);
            btnRefresh.TabIndex = 10;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvReleases
            // 
            dgvReleases.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReleases.Location = new Point(10, 129);
            dgvReleases.Margin = new Padding(3, 2, 3, 2);
            dgvReleases.Name = "dgvReleases";
            dgvReleases.RowHeadersWidth = 51;
            dgvReleases.Size = new Size(477, 143);
            dgvReleases.TabIndex = 11;
            dgvReleases.CellClick += dgvReleases_CellClick;
            dgvReleases.CellContentClick += dgvReleases_CellContentClick;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(10, 288);
            label4.Name = "label4";
            label4.Size = new Size(113, 19);
            label4.TabIndex = 12;
            label4.Text = "Детали выпуска:";
            // 
            // dgvDetails
            // 
            dgvDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetails.Location = new Point(10, 315);
            dgvDetails.Margin = new Padding(3, 2, 3, 2);
            dgvDetails.Name = "dgvDetails";
            dgvDetails.RowHeadersWidth = 51;
            dgvDetails.Size = new Size(477, 150);
            dgvDetails.TabIndex = 13;
            // 
            // ReleaseViewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(498, 474);
            Controls.Add(dgvDetails);
            Controls.Add(label4);
            Controls.Add(dgvReleases);
            Controls.Add(btnRefresh);
            Controls.Add(btnResetFilter);
            Controls.Add(btnFilter);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dtpTo);
            Controls.Add(label1);
            Controls.Add(dtpFrom);
            Margin = new Padding(3, 2, 3, 2);
            Name = "ReleaseViewForm";
            Text = "Просмотр выпусков продукции";
            Load += ReleaseViewForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReleases).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpFrom;
        private Label label2;
        private DateTimePicker dtpTo;
        private Label label3;
        private Button btnFilter;
        private Button btnResetFilter;
        private Button btnRefresh;
        private DataGridView dgvReleases;
        private Label label4;
        private DataGridView dgvDetails;
    }
}