namespace CS__330_ContestantNumber
{
    partial class frmMain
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
            txtDollars = new TextBox();
            txtPounds = new TextBox();
            txtEuros = new TextBox();
            txtYen = new TextBox();
            lblDollars = new Label();
            lblPounds = new Label();
            lblEuros = new Label();
            lblYen = new Label();
            btnConvert = new Button();
            rdoDollars = new RadioButton();
            rdoPounds = new RadioButton();
            rdoEuros = new RadioButton();
            rdoYen = new RadioButton();
            txtHundredBills = new TextBox();
            txtFiftyBills = new TextBox();
            txtTwentyBills = new TextBox();
            txtTenBills = new TextBox();
            txtFiveBills = new TextBox();
            txtOneBills = new TextBox();
            lblFiftyBills = new Label();
            lblHundredBills = new Label();
            lblTenBills = new Label();
            lblTwentyBills = new Label();
            lblOneBills = new Label();
            lblFiveBills = new Label();
            SuspendLayout();
            // 
            // txtDollars
            // 
            txtDollars.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtDollars.Location = new Point(12, 12);
            txtDollars.Name = "txtDollars";
            txtDollars.Size = new Size(125, 34);
            txtDollars.TabIndex = 0;
            // 
            // txtPounds
            // 
            txtPounds.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtPounds.Location = new Point(12, 52);
            txtPounds.Name = "txtPounds";
            txtPounds.Size = new Size(125, 34);
            txtPounds.TabIndex = 1;
            // 
            // txtEuros
            // 
            txtEuros.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtEuros.Location = new Point(12, 92);
            txtEuros.Name = "txtEuros";
            txtEuros.Size = new Size(125, 34);
            txtEuros.TabIndex = 2;
            // 
            // txtYen
            // 
            txtYen.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtYen.Location = new Point(12, 132);
            txtYen.Name = "txtYen";
            txtYen.Size = new Size(125, 34);
            txtYen.TabIndex = 3;
            // 
            // lblDollars
            // 
            lblDollars.AutoSize = true;
            lblDollars.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblDollars.Location = new Point(143, 15);
            lblDollars.Name = "lblDollars";
            lblDollars.Size = new Size(73, 28);
            lblDollars.TabIndex = 4;
            lblDollars.Text = "Dollars";
            lblDollars.Click += label1_Click;
            // 
            // lblPounds
            // 
            lblPounds.AutoSize = true;
            lblPounds.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblPounds.Location = new Point(143, 55);
            lblPounds.Name = "lblPounds";
            lblPounds.Size = new Size(76, 28);
            lblPounds.TabIndex = 5;
            lblPounds.Text = "Pounds";
            // 
            // lblEuros
            // 
            lblEuros.AutoSize = true;
            lblEuros.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblEuros.Location = new Point(143, 95);
            lblEuros.Name = "lblEuros";
            lblEuros.Size = new Size(60, 28);
            lblEuros.TabIndex = 6;
            lblEuros.Text = "Euros";
            // 
            // lblYen
            // 
            lblYen.AutoSize = true;
            lblYen.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblYen.Location = new Point(143, 135);
            lblYen.Name = "lblYen";
            lblYen.Size = new Size(42, 28);
            lblYen.TabIndex = 7;
            lblYen.Text = "Yen";
            // 
            // btnConvert
            // 
            btnConvert.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnConvert.Location = new Point(12, 212);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(306, 34);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = true;
            btnConvert.Click += btnConvert_Click;
            // 
            // rdoDollars
            // 
            rdoDollars.AutoSize = true;
            rdoDollars.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            rdoDollars.Location = new Point(12, 176);
            rdoDollars.Name = "rdoDollars";
            rdoDollars.Size = new Size(80, 25);
            rdoDollars.TabIndex = 9;
            rdoDollars.TabStop = true;
            rdoDollars.Text = "Dollars";
            rdoDollars.UseVisualStyleBackColor = true;
            // 
            // rdoPounds
            // 
            rdoPounds.AutoSize = true;
            rdoPounds.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            rdoPounds.Location = new Point(98, 176);
            rdoPounds.Name = "rdoPounds";
            rdoPounds.Size = new Size(82, 25);
            rdoPounds.TabIndex = 10;
            rdoPounds.TabStop = true;
            rdoPounds.Text = "Pounds";
            rdoPounds.UseVisualStyleBackColor = true;
            // 
            // rdoEuros
            // 
            rdoEuros.AutoSize = true;
            rdoEuros.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            rdoEuros.Location = new Point(186, 176);
            rdoEuros.Name = "rdoEuros";
            rdoEuros.Size = new Size(70, 25);
            rdoEuros.TabIndex = 11;
            rdoEuros.TabStop = true;
            rdoEuros.Text = "Euros";
            rdoEuros.UseVisualStyleBackColor = true;
            // 
            // rdoYen
            // 
            rdoYen.AutoSize = true;
            rdoYen.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Pixel);
            rdoYen.Location = new Point(262, 176);
            rdoYen.Name = "rdoYen";
            rdoYen.Size = new Size(56, 25);
            rdoYen.TabIndex = 12;
            rdoYen.TabStop = true;
            rdoYen.Text = "Yen";
            rdoYen.UseVisualStyleBackColor = true;
            // 
            // txtHundredBills
            // 
            txtHundredBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtHundredBills.Location = new Point(324, 12);
            txtHundredBills.Name = "txtHundredBills";
            txtHundredBills.Size = new Size(89, 34);
            txtHundredBills.TabIndex = 13;
            // 
            // txtFiftyBills
            // 
            txtFiftyBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFiftyBills.Location = new Point(324, 52);
            txtFiftyBills.Name = "txtFiftyBills";
            txtFiftyBills.Size = new Size(89, 34);
            txtFiftyBills.TabIndex = 14;
            // 
            // txtTwentyBills
            // 
            txtTwentyBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTwentyBills.Location = new Point(324, 92);
            txtTwentyBills.Name = "txtTwentyBills";
            txtTwentyBills.Size = new Size(89, 34);
            txtTwentyBills.TabIndex = 15;
            // 
            // txtTenBills
            // 
            txtTenBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtTenBills.Location = new Point(324, 132);
            txtTenBills.Name = "txtTenBills";
            txtTenBills.Size = new Size(89, 34);
            txtTenBills.TabIndex = 16;
            // 
            // txtFiveBills
            // 
            txtFiveBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtFiveBills.Location = new Point(324, 172);
            txtFiveBills.Name = "txtFiveBills";
            txtFiveBills.Size = new Size(89, 34);
            txtFiveBills.TabIndex = 17;
            // 
            // txtOneBills
            // 
            txtOneBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            txtOneBills.Location = new Point(324, 212);
            txtOneBills.Name = "txtOneBills";
            txtOneBills.Size = new Size(89, 34);
            txtOneBills.TabIndex = 18;
            // 
            // lblFiftyBills
            // 
            lblFiftyBills.AutoSize = true;
            lblFiftyBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblFiftyBills.Location = new Point(419, 55);
            lblFiftyBills.Name = "lblFiftyBills";
            lblFiftyBills.Size = new Size(45, 28);
            lblFiftyBills.TabIndex = 19;
            lblFiftyBills.Text = "$50";
            lblFiftyBills.Click += lblFiftyBills_Click;
            // 
            // lblHundredBills
            // 
            lblHundredBills.AutoSize = true;
            lblHundredBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblHundredBills.Location = new Point(419, 15);
            lblHundredBills.Name = "lblHundredBills";
            lblHundredBills.Size = new Size(56, 28);
            lblHundredBills.TabIndex = 20;
            lblHundredBills.Text = "$100";
            // 
            // lblTenBills
            // 
            lblTenBills.AutoSize = true;
            lblTenBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTenBills.Location = new Point(419, 135);
            lblTenBills.Name = "lblTenBills";
            lblTenBills.Size = new Size(45, 28);
            lblTenBills.TabIndex = 21;
            lblTenBills.Text = "$10";
            // 
            // lblTwentyBills
            // 
            lblTwentyBills.AutoSize = true;
            lblTwentyBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblTwentyBills.Location = new Point(419, 95);
            lblTwentyBills.Name = "lblTwentyBills";
            lblTwentyBills.Size = new Size(45, 28);
            lblTwentyBills.TabIndex = 22;
            lblTwentyBills.Text = "$20";
            // 
            // lblOneBills
            // 
            lblOneBills.AutoSize = true;
            lblOneBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblOneBills.Location = new Point(419, 212);
            lblOneBills.Name = "lblOneBills";
            lblOneBills.Size = new Size(34, 28);
            lblOneBills.TabIndex = 23;
            lblOneBills.Text = "$1";
            // 
            // lblFiveBills
            // 
            lblFiveBills.AutoSize = true;
            lblFiveBills.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Pixel);
            lblFiveBills.Location = new Point(419, 172);
            lblFiveBills.Name = "lblFiveBills";
            lblFiveBills.Size = new Size(34, 28);
            lblFiveBills.TabIndex = 24;
            lblFiveBills.Text = "$5";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(477, 254);
            Controls.Add(lblFiveBills);
            Controls.Add(lblOneBills);
            Controls.Add(lblTwentyBills);
            Controls.Add(lblTenBills);
            Controls.Add(lblHundredBills);
            Controls.Add(lblFiftyBills);
            Controls.Add(txtOneBills);
            Controls.Add(txtFiveBills);
            Controls.Add(txtTenBills);
            Controls.Add(txtTwentyBills);
            Controls.Add(txtFiftyBills);
            Controls.Add(txtHundredBills);
            Controls.Add(rdoYen);
            Controls.Add(rdoEuros);
            Controls.Add(rdoPounds);
            Controls.Add(rdoDollars);
            Controls.Add(btnConvert);
            Controls.Add(lblYen);
            Controls.Add(lblEuros);
            Controls.Add(lblPounds);
            Controls.Add(lblDollars);
            Controls.Add(txtYen);
            Controls.Add(txtEuros);
            Controls.Add(txtPounds);
            Controls.Add(txtDollars);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Currency Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDollars;
        private TextBox txtPounds;
        private TextBox txtEuros;
        private TextBox txtYen;
        private Label lblDollars;
        private Label lblPounds;
        private Label lblEuros;
        private Label lblYen;
        private Button btnConvert;
        private RadioButton rdoDollars;
        private RadioButton rdoPounds;
        private RadioButton rdoEuros;
        private RadioButton rdoYen;
        private TextBox txtHundredBills;
        private TextBox txtFiftyBills;
        private TextBox txtTwentyBills;
        private TextBox txtTenBills;
        private TextBox txtFiveBills;
        private TextBox txtOneBills;
        private Label lblFiftyBills;
        private Label lblHundredBills;
        private Label lblTenBills;
        private Label lblTwentyBills;
        private Label lblOneBills;
        private Label lblFiveBills;
    }
}
