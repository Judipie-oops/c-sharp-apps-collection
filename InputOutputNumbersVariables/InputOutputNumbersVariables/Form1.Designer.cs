namespace InputOutputNumbersVariables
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
            lblInput = new Label();
            lblOutput = new Label();
            txtInput = new TextBox();
            txtOutput = new TextBox();
            lblMath = new Label();
            lblDec2 = new Label();
            lblCurrency = new Label();
            txtMath = new TextBox();
            lblPercent = new Label();
            txtDec2 = new TextBox();
            txtPercent = new TextBox();
            txtCurrency = new TextBox();
            btnTips = new Button();
            SuspendLayout();
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(38, 46);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(147, 20);
            lblInput.TabIndex = 0;
            lblInput.Text = "Input a Number >>>";
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(96, 82);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(89, 20);
            lblOutput.TabIndex = 1;
            lblOutput.Text = "Output >>>";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(191, 43);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(225, 27);
            txtInput.TabIndex = 2;
            txtInput.TextChanged += txtInput_TextChanged;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(191, 79);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(225, 27);
            txtOutput.TabIndex = 3;
            // 
            // lblMath
            // 
            lblMath.AutoSize = true;
            lblMath.Location = new Point(224, 166);
            lblMath.Name = "lblMath";
            lblMath.Size = new Size(43, 20);
            lblMath.TabIndex = 4;
            lblMath.Text = "Math";
            // 
            // lblDec2
            // 
            lblDec2.AutoSize = true;
            lblDec2.Location = new Point(147, 205);
            lblDec2.Name = "lblDec2";
            lblDec2.Size = new Size(120, 20);
            lblDec2.TabIndex = 5;
            lblDec2.Text = "Number 2 Places";
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Location = new Point(201, 240);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(66, 20);
            lblCurrency.TabIndex = 6;
            lblCurrency.Text = "Currency";
            // 
            // txtMath
            // 
            txtMath.Location = new Point(273, 166);
            txtMath.Name = "txtMath";
            txtMath.Size = new Size(143, 27);
            txtMath.TabIndex = 7;
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.Location = new Point(210, 275);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(57, 20);
            lblPercent.TabIndex = 8;
            lblPercent.Text = "Percent";
            // 
            // txtDec2
            // 
            txtDec2.Location = new Point(273, 205);
            txtDec2.Name = "txtDec2";
            txtDec2.Size = new Size(143, 27);
            txtDec2.TabIndex = 9;
            // 
            // txtPercent
            // 
            txtPercent.Location = new Point(273, 275);
            txtPercent.Name = "txtPercent";
            txtPercent.Size = new Size(143, 27);
            txtPercent.TabIndex = 11;
            // 
            // txtCurrency
            // 
            txtCurrency.Location = new Point(273, 240);
            txtCurrency.Name = "txtCurrency";
            txtCurrency.Size = new Size(143, 27);
            txtCurrency.TabIndex = 12;
            // 
            // btnTips
            // 
            btnTips.Location = new Point(38, 275);
            btnTips.Name = "btnTips";
            btnTips.Size = new Size(94, 29);
            btnTips.TabIndex = 13;
            btnTips.Text = "Tips Form";
            btnTips.UseVisualStyleBackColor = true;
            btnTips.Click += btnTips_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(502, 379);
            Controls.Add(btnTips);
            Controls.Add(txtCurrency);
            Controls.Add(txtPercent);
            Controls.Add(txtDec2);
            Controls.Add(lblPercent);
            Controls.Add(txtMath);
            Controls.Add(lblCurrency);
            Controls.Add(lblDec2);
            Controls.Add(lblMath);
            Controls.Add(txtOutput);
            Controls.Add(txtInput);
            Controls.Add(lblOutput);
            Controls.Add(lblInput);
            Name = "frmMain";
            Text = "Textbox and DataType Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInput;
        private Label lblOutput;
        private TextBox txtInput;
        private TextBox txtOutput;
        private Label lblMath;
        private Label lblDec2;
        private Label lblCurrency;
        private TextBox txtMath;
        private Label lblPercent;
        private TextBox txtDec2;
        private TextBox txtPercent;
        private TextBox txtCurrency;
        private Button btnTips;
    }
}
