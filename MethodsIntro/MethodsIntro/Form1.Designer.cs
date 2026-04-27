namespace MethodsIntro
{
    partial class Form1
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
            btnCalc = new Button();
            groupBox1 = new GroupBox();
            rdoKMToMiles = new RadioButton();
            rdoMilesToKM = new RadioButton();
            txtInput = new TextBox();
            txtOutput = new TextBox();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(134, 222);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(94, 29);
            btnCalc.TabIndex = 0;
            btnCalc.Text = "Calculate";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoKMToMiles);
            groupBox1.Controls.Add(rdoMilesToKM);
            groupBox1.Location = new Point(32, 71);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(298, 125);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // rdoKMToMiles
            // 
            rdoKMToMiles.AutoSize = true;
            rdoKMToMiles.Location = new Point(71, 71);
            rdoKMToMiles.Name = "rdoKMToMiles";
            rdoKMToMiles.Size = new Size(158, 24);
            rdoKMToMiles.TabIndex = 1;
            rdoKMToMiles.TabStop = true;
            rdoKMToMiles.Text = "Kilometers to Miles";
            rdoKMToMiles.UseVisualStyleBackColor = true;
            // 
            // rdoMilesToKM
            // 
            rdoMilesToKM.AutoSize = true;
            rdoMilesToKM.Location = new Point(71, 41);
            rdoMilesToKM.Name = "rdoMilesToKM";
            rdoMilesToKM.Size = new Size(158, 24);
            rdoMilesToKM.TabIndex = 0;
            rdoMilesToKM.TabStop = true;
            rdoMilesToKM.Text = "Miles to Kilometers";
            rdoMilesToKM.UseVisualStyleBackColor = true;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(32, 28);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(298, 27);
            txtInput.TabIndex = 2;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(44, 279);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(276, 82);
            txtOutput.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(393, 83);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 28);
            comboBox1.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(389, 190);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 391);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(txtOutput);
            Controls.Add(txtInput);
            Controls.Add(groupBox1);
            Controls.Add(btnCalc);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCalc;
        private GroupBox groupBox1;
        private RadioButton rdoKMToMiles;
        private RadioButton rdoMilesToKM;
        private TextBox txtInput;
        private TextBox txtOutput;
        private ComboBox comboBox1;
        private TextBox textBox1;
    }
}
