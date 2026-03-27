namespace ConfectioneryManager.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(110, 17);
            label1.Name = "label1";
            label1.Size = new Size(248, 32);
            label1.TabIndex = 2;
            label1.Text = "ОСНОВНЫЕ ДАННЫЕ";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F);
            label2.Location = new Point(162, 312);
            label2.Name = "label2";
            label2.Size = new Size(143, 32);
            label2.TabIndex = 3;
            label2.Text = "ОПЕРАЦИИ";
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 11F);
            button1.Location = new Point(87, 69);
            button1.Name = "button1";
            button1.Size = new Size(300, 61);
            button1.TabIndex = 4;
            button1.Text = "ИЗДЕЛИЯ";
            button1.UseVisualStyleBackColor = true;
            button1.Click += продуктыToolStripMenuItem_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 11F);
            button2.Location = new Point(87, 148);
            button2.Name = "button2";
            button2.Size = new Size(300, 61);
            button2.TabIndex = 5;
            button2.Text = "ИНГРЕДИЕНТЫ";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 11F);
            button3.Location = new Point(87, 228);
            button3.Name = "button3";
            button3.Size = new Size(300, 61);
            button3.TabIndex = 6;
            button3.Text = "РЕЦЕПТЫ";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 11F);
            button4.Location = new Point(87, 366);
            button4.Name = "button4";
            button4.Size = new Size(300, 61);
            button4.TabIndex = 7;
            button4.Text = "НОВЫЙ ВЫПУСК";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 11F);
            button5.Location = new Point(87, 440);
            button5.Name = "button5";
            button5.Size = new Size(300, 61);
            button5.TabIndex = 8;
            button5.Text = "ПРОСМОТР ВЫПУСКОВ";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 11F);
            button6.Location = new Point(150, 682);
            button6.Name = "button6";
            button6.Size = new Size(177, 61);
            button6.TabIndex = 9;
            button6.Text = "Выход";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 11F);
            button7.Location = new Point(87, 515);
            button7.Name = "button7";
            button7.Size = new Size(300, 61);
            button7.TabIndex = 10;
            button7.Text = "КОЛ-ВО ВЫПУЩЕННЫХ ИЗДЕЛИЙ";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 11F);
            button8.Location = new Point(87, 589);
            button8.Name = "button8";
            button8.Size = new Size(300, 61);
            button8.TabIndex = 11;
            button8.Text = "КОЛ-ВО ИСТРАЧЕННЫХ ИНГРЕДИЕНТОВ";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(482, 761);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Управление кондитерской фабрикой";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
    }
}
