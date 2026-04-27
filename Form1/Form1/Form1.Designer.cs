namespace Form1
{
    partial class frm67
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
            txtBox1 = new TextBox();
            lblPrompt = new Label();
            lblOutput = new Label();
            btnEnter = new Button();
            SuspendLayout();
            // 
            // txtBox1
            // 
            txtBox1.Location = new Point(76, 145);
            txtBox1.Name = "txtBox1";
            txtBox1.Size = new Size(250, 27);
            txtBox1.TabIndex = 0;
            txtBox1.TextChanged += txtBox1_TextChanged_1;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(96, 48);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(211, 20);
            lblPrompt.TabIndex = 1;
            lblPrompt.Text = "Please enter your name below:";
            lblPrompt.Click += label1_Click;
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(76, 221);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(0, 20);
            lblOutput.TabIndex = 2;
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(150, 91);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(94, 29);
            btnEnter.TabIndex = 3;
            btnEnter.Text = "41";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Visible = false;
            btnEnter.TextChanged += btnEnter_TextChanged;
            btnEnter.Click += btnEnter_Click;
            // 
            // frm67
            // 
            AcceptButton = btnEnter;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 272);
            Controls.Add(btnEnter);
            Controls.Add(lblOutput);
            Controls.Add(lblPrompt);
            Controls.Add(txtBox1);
            Name = "frm67";
            Text = "Hello vro";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBox1;
        private Label lblPrompt;
        private Label lblOutput;
        private Button btnEnter;
    }
}
