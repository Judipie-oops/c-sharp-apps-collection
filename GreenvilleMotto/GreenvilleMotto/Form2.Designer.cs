namespace GreenvilleMotto
{
    partial class GreenvilleMotto2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GreenvilleMotto2));
            btnInput2 = new Button();
            lblOutput2 = new Label();
            SuspendLayout();
            // 
            // btnInput2
            // 
            btnInput2.Location = new Point(144, 175);
            btnInput2.Name = "btnInput2";
            btnInput2.Size = new Size(104, 51);
            btnInput2.TabIndex = 0;
            btnInput2.Text = "Our Motto\r\n(But Fancier)";
            btnInput2.UseVisualStyleBackColor = true;
            btnInput2.Click += btnInput2_Click_1;
            // 
            // lblOutput2
            // 
            lblOutput2.Location = new Point(12, 8);
            lblOutput2.Name = "lblOutput2";
            lblOutput2.Size = new Size(365, 553);
            lblOutput2.TabIndex = 1;
            lblOutput2.Text = resources.GetString("lblOutput2.Text");
            lblOutput2.TextAlign = ContentAlignment.MiddleCenter;
            lblOutput2.Visible = false;
            lblOutput2.Click += lblOutput2_Click;
            // 
            // GreenvilleMotto2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(388, 570);
            Controls.Add(btnInput2);
            Controls.Add(lblOutput2);
            Name = "GreenvilleMotto2";
            Text = "frmGreenvilleMotto2";
            ResumeLayout(false);
        }

        #endregion

        private Button btnInput2;
        private Label lblOutput2;
    }
}