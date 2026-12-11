namespace imgTool47
{
    partial class ImgTool47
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
            TitlePanel = new Panel();
            button2 = new Button();
            button1 = new Button();
            label2 = new Label();
            FilePanel = new Panel();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            label5 = new Label();
            weight = new NumericUpDown();
            heightnum = new NumericUpDown();
            label6 = new Label();
            comboBox1 = new ComboBox();
            ChangeButton = new Button();
            filename = new Label();
            TitlePanel.SuspendLayout();
            FilePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)weight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)heightnum).BeginInit();
            SuspendLayout();
            // 
            // TitlePanel
            // 
            TitlePanel.BackColor = Color.FromArgb(33, 26, 50);
            TitlePanel.Controls.Add(button2);
            TitlePanel.Controls.Add(button1);
            TitlePanel.Controls.Add(label2);
            TitlePanel.Location = new Point(-2, -5);
            TitlePanel.Name = "TitlePanel";
            TitlePanel.Size = new Size(662, 78);
            TitlePanel.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(139, 92, 246);
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.Location = new Point(580, 0);
            button2.Name = "button2";
            button2.Size = new Size(49, 60);
            button2.TabIndex = 3;
            button2.Text = "×";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(139, 92, 246);
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(511, 1);
            button1.Name = "button1";
            button1.Size = new Size(49, 60);
            button1.TabIndex = 2;
            button1.Text = "-";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(13, 22);
            label2.Name = "label2";
            label2.Size = new Size(172, 38);
            label2.TabIndex = 1;
            label2.Text = "ImgTool47";
            // 
            // FilePanel
            // 
            FilePanel.AllowDrop = true;
            FilePanel.BackColor = Color.FromArgb(139, 92, 246);
            FilePanel.Controls.Add(label3);
            FilePanel.Location = new Point(12, 134);
            FilePanel.Name = "FilePanel";
            FilePanel.Size = new Size(200, 288);
            FilePanel.TabIndex = 1;
            FilePanel.DragDrop += DragDrop;
            FilePanel.DragEnter += DragEnter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Black", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(19, 148);
            label3.Name = "label3";
            label3.Size = new Size(163, 18);
            label3.TabIndex = 0;
            label3.Text = "Drop your image here";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 2;
            label1.Text = "label1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 3;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(310, 97);
            label5.Name = "label5";
            label5.Size = new Size(248, 37);
            label5.TabIndex = 4;
            label5.Text = "Image Resolution";
            // 
            // weight
            // 
            weight.BackColor = Color.FromArgb(139, 92, 246);
            weight.ForeColor = SystemColors.Menu;
            weight.Location = new Point(310, 172);
            weight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            weight.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            weight.Name = "weight";
            weight.Size = new Size(120, 23);
            weight.TabIndex = 5;
            weight.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // heightnum
            // 
            heightnum.BackColor = Color.FromArgb(139, 92, 246);
            heightnum.ForeColor = SystemColors.Menu;
            heightnum.Location = new Point(438, 172);
            heightnum.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            heightnum.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            heightnum.Name = "heightnum";
            heightnum.Size = new Size(120, 23);
            heightnum.TabIndex = 6;
            heightnum.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(321, 247);
            label6.Name = "label6";
            label6.Size = new Size(237, 37);
            label6.TabIndex = 7;
            label6.Text = "Image Extension";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(139, 92, 246);
            comboBox1.ForeColor = SystemColors.Menu;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "PNG", "JPG", "JPEG", "BMP" });
            comboBox1.Location = new Point(339, 302);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(203, 23);
            comboBox1.TabIndex = 8;
            // 
            // ChangeButton
            // 
            ChangeButton.BackColor = Color.FromArgb(139, 92, 246);
            ChangeButton.FlatAppearance.BorderSize = 2;
            ChangeButton.FlatStyle = FlatStyle.Flat;
            ChangeButton.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            ChangeButton.ForeColor = SystemColors.ButtonFace;
            ChangeButton.Location = new Point(339, 362);
            ChangeButton.Name = "ChangeButton";
            ChangeButton.Size = new Size(203, 45);
            ChangeButton.TabIndex = 4;
            ChangeButton.Text = "Change";
            ChangeButton.UseVisualStyleBackColor = false;
            ChangeButton.Click += ChangeButton_Click;
            // 
            // filename
            // 
            filename.AutoSize = true;
            filename.Font = new Font("Arial Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            filename.ForeColor = SystemColors.ButtonFace;
            filename.Location = new Point(12, 86);
            filename.Name = "filename";
            filename.Size = new Size(254, 33);
            filename.TabIndex = 9;
            filename.Text = "filenamesdadasda";
            // 
            // ImgTool47
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 11, 20);
            ClientSize = new Size(650, 450);
            Controls.Add(filename);
            Controls.Add(ChangeButton);
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(heightnum);
            Controls.Add(weight);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(FilePanel);
            Controls.Add(TitlePanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ImgTool47";
            Text = "ImgTool47";
            TitlePanel.ResumeLayout(false);
            TitlePanel.PerformLayout();
            FilePanel.ResumeLayout(false);
            FilePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)weight).EndInit();
            ((System.ComponentModel.ISupportInitialize)heightnum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel TitlePanel;
        private Label label2;
        private Button button2;
        private Button button1;
        private Panel FilePanel;
        private Label label3;
        private Label label1;
        private Label label4;
        private Label label5;
        private NumericUpDown weight;
        private NumericUpDown heightnum;
        private Label label6;
        private ComboBox comboBox1;
        private Button ChangeButton;
        private Label filename;
    }
}
