namespace GreenvilleMotto
{
    partial class GreenvilleMotto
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
            btnInput = new Button();
            lblOutput = new Label();
            SuspendLayout();
            // 
            // btnInput
            // 
            btnInput.Location = new Point(133, 60);
            btnInput.Name = "btnInput";
            btnInput.Size = new Size(94, 29);
            btnInput.TabIndex = 0;
            btnInput.Text = "Our Motto";
            btnInput.UseVisualStyleBackColor = true;
            btnInput.Click += btnInput_Click_1;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(84, 185);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(194, 20);
            lblOutput.TabIndex = 1;
            lblOutput.Text = "The stars shine in Greenville.";
            lblOutput.Visible = false;
            // 
            // GreenvilleMotto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 368);
            Controls.Add(lblOutput);
            Controls.Add(btnInput);
            Name = "GreenvilleMotto";
            Text = "frmGreenvilleMotto";
            Load += GreenvilleMotto_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInput;
        private Label lblOutput;
    }
}
