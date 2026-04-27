namespace PigLatin
{
    partial class frmPigLatin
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
            txtEnglishOutput = new TextBox();
            txtPigOutput = new TextBox();
            lblArrow = new Label();
            btnToPig = new Button();
            btnToEnglish = new Button();
            SuspendLayout();
            // 
            // txtEnglishOutput
            // 
            txtEnglishOutput.Location = new Point(11, 209);
            txtEnglishOutput.Name = "txtEnglishOutput";
            txtEnglishOutput.Size = new Size(190, 27);
            txtEnglishOutput.TabIndex = 0;
            txtEnglishOutput.Text = "Word";
            txtEnglishOutput.TextAlign = HorizontalAlignment.Center;
            // 
            // txtPigOutput
            // 
            txtPigOutput.Location = new Point(277, 209);
            txtPigOutput.Name = "txtPigOutput";
            txtPigOutput.Size = new Size(189, 27);
            txtPigOutput.TabIndex = 1;
            txtPigOutput.Text = "Ordway";
            txtPigOutput.TextAlign = HorizontalAlignment.Center;
            // 
            // lblArrow
            // 
            lblArrow.AutoSize = true;
            lblArrow.Location = new Point(222, 212);
            lblArrow.Name = "lblArrow";
            lblArrow.Size = new Size(35, 20);
            lblArrow.TabIndex = 2;
            lblArrow.Text = "<->";
            // 
            // btnToPig
            // 
            btnToPig.Location = new Point(59, 84);
            btnToPig.Name = "btnToPig";
            btnToPig.Size = new Size(94, 61);
            btnToPig.TabIndex = 3;
            btnToPig.Text = "Otay Igpay Atinlay";
            btnToPig.UseVisualStyleBackColor = true;
            btnToPig.Click += button1_Click;
            // 
            // btnToEnglish
            // 
            btnToEnglish.Location = new Point(326, 93);
            btnToEnglish.Name = "btnToEnglish";
            btnToEnglish.Size = new Size(94, 39);
            btnToEnglish.TabIndex = 4;
            btnToEnglish.Text = "To English";
            btnToEnglish.UseVisualStyleBackColor = true;
            btnToEnglish.Click += btnToEnglish_Click;
            // 
            // frmPigLatin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(478, 320);
            Controls.Add(btnToEnglish);
            Controls.Add(btnToPig);
            Controls.Add(lblArrow);
            Controls.Add(txtPigOutput);
            Controls.Add(txtEnglishOutput);
            Name = "frmPigLatin";
            Text = "Nglisheay Ranslatortay";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEnglishOutput;
        private TextBox txtPigOutput;
        private Label lblArrow;
        private Button btnToPig;
        private Button btnToEnglish;
    }
}
