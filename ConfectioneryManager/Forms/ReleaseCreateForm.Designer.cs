namespace ConfectioneryManager.Forms
{
    partial class ReleaseCreateForm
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
            dtpReleaseDate = new DateTimePicker();
            label1 = new Label();
            dgvReleaseLines = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            cmbProduct = new ComboBox();
            nudQuantity = new NumericUpDown();
            btnAddLine = new Button();
            btnSaveRelease = new Button();
            btnCancel = new Button();
            button1 = new Button();
            label4 = new Label();
            lblDateStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReleaseLines).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // dtpReleaseDate
            // 
            dtpReleaseDate.Font = new Font("Segoe UI", 10F);
            dtpReleaseDate.Location = new Point(155, 30);
            dtpReleaseDate.Name = "dtpReleaseDate";
            dtpReleaseDate.Size = new Size(178, 30);
            dtpReleaseDate.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(30, 32);
            label1.Name = "label1";
            label1.Size = new Size(120, 23);
            label1.TabIndex = 1;
            label1.Text = "Дата выпуска:";
            // 
            // dgvReleaseLines
            // 
            dgvReleaseLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReleaseLines.Location = new Point(12, 112);
            dgvReleaseLines.Name = "dgvReleaseLines";
            dgvReleaseLines.RowHeadersWidth = 51;
            dgvReleaseLines.Size = new Size(496, 254);
            dgvReleaseLines.TabIndex = 2;
            dgvReleaseLines.CellContentClick += dgvReleaseLines_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(30, 379);
            label2.Name = "label2";
            label2.Size = new Size(146, 23);
            label2.TabIndex = 3;
            label2.Text = "Добавить строку:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(30, 422);
            label3.Name = "label3";
            label3.Size = new Size(86, 23);
            label3.TabIndex = 4;
            label3.Text = "Изделие: ";
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(122, 421);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(140, 28);
            cmbProduct.TabIndex = 5;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(279, 422);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(64, 27);
            nudQuantity.TabIndex = 6;
            // 
            // btnAddLine
            // 
            btnAddLine.Location = new Point(358, 414);
            btnAddLine.Name = "btnAddLine";
            btnAddLine.Size = new Size(90, 40);
            btnAddLine.TabIndex = 7;
            btnAddLine.Text = "Добавить";
            btnAddLine.UseVisualStyleBackColor = true;
            btnAddLine.Click += btnAddLine_Click;
            // 
            // btnSaveRelease
            // 
            btnSaveRelease.Location = new Point(81, 476);
            btnSaveRelease.Name = "btnSaveRelease";
            btnSaveRelease.Size = new Size(150, 37);
            btnSaveRelease.TabIndex = 8;
            btnSaveRelease.Text = "Сохранить";
            btnSaveRelease.UseVisualStyleBackColor = true;
            btnSaveRelease.Click += btnSaveRelease_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(252, 476);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 37);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // button1
            // 
            button1.Location = new Point(343, 24);
            button1.Name = "button1";
            button1.Size = new Size(147, 40);
            button1.TabIndex = 10;
            button1.Text = "Подтвердить дату";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnConfirmDate_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(30, 76);
            label4.Name = "label4";
            label4.Size = new Size(64, 23);
            label4.TabIndex = 11;
            label4.Text = "Статус:";
            // 
            // lblDateStatus
            // 
            lblDateStatus.AutoSize = true;
            lblDateStatus.Font = new Font("Segoe UI", 10F);
            lblDateStatus.Location = new Point(138, 76);
            lblDateStatus.Name = "lblDateStatus";
            lblDateStatus.Size = new Size(346, 23);
            lblDateStatus.TabIndex = 12;
            lblDateStatus.Text = "⚠️ Выберите и подтвердите дату выпуска ";
            // 
            // ReleaseCreateForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 529);
            Controls.Add(lblDateStatus);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(btnCancel);
            Controls.Add(btnSaveRelease);
            Controls.Add(btnAddLine);
            Controls.Add(nudQuantity);
            Controls.Add(cmbProduct);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(dgvReleaseLines);
            Controls.Add(label1);
            Controls.Add(dtpReleaseDate);
            Name = "ReleaseCreateForm";
            Text = "Создание выпуска продукции";
            Load += ReleaseCreateForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReleaseLines).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpReleaseDate;
        private Label label1;
        private DataGridView dgvReleaseLines;
        private Label label2;
        private Label label3;
        private ComboBox cmbProduct;
        private NumericUpDown nudQuantity;
        private Button btnAddLine;
        private Button btnSaveRelease;
        private Button btnCancel;
        private Button button1;
        private Label label4;
        private Label lblDateStatus;
    }
}