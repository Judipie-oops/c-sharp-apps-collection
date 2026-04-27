namespace CarDemo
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
            txtMakeInput = new TextBox();
            txtMakeOutput = new TextBox();
            txtTypeOutput = new TextBox();
            txtTypeInput = new TextBox();
            txtColorOutput = new TextBox();
            txtColorInput = new TextBox();
            txtMpgOutput = new TextBox();
            txtMpgInput = new TextBox();
            txtModelOutput = new TextBox();
            txtModelInput = new TextBox();
            btnIncrement = new Button();
            lblMake = new Label();
            lblModel = new Label();
            lblMpg = new Label();
            lblColor = new Label();
            lblType = new Label();
            SuspendLayout();
            // 
            // txtMakeInput
            // 
            txtMakeInput.Location = new Point(12, 12);
            txtMakeInput.Name = "txtMakeInput";
            txtMakeInput.Size = new Size(125, 27);
            txtMakeInput.TabIndex = 0;
            txtMakeInput.Text = "\r\n";
            // 
            // txtMakeOutput
            // 
            txtMakeOutput.Location = new Point(277, 12);
            txtMakeOutput.Name = "txtMakeOutput";
            txtMakeOutput.Size = new Size(125, 27);
            txtMakeOutput.TabIndex = 1;
            // 
            // txtTypeOutput
            // 
            txtTypeOutput.Location = new Point(277, 230);
            txtTypeOutput.Name = "txtTypeOutput";
            txtTypeOutput.Size = new Size(125, 27);
            txtTypeOutput.TabIndex = 3;
            // 
            // txtTypeInput
            // 
            txtTypeInput.Location = new Point(12, 230);
            txtTypeInput.Name = "txtTypeInput";
            txtTypeInput.Size = new Size(125, 27);
            txtTypeInput.TabIndex = 2;
            // 
            // txtColorOutput
            // 
            txtColorOutput.Location = new Point(277, 173);
            txtColorOutput.Name = "txtColorOutput";
            txtColorOutput.Size = new Size(125, 27);
            txtColorOutput.TabIndex = 5;
            // 
            // txtColorInput
            // 
            txtColorInput.Location = new Point(12, 173);
            txtColorInput.Name = "txtColorInput";
            txtColorInput.Size = new Size(125, 27);
            txtColorInput.TabIndex = 4;
            // 
            // txtMpgOutput
            // 
            txtMpgOutput.Location = new Point(277, 116);
            txtMpgOutput.Name = "txtMpgOutput";
            txtMpgOutput.Size = new Size(125, 27);
            txtMpgOutput.TabIndex = 7;
            // 
            // txtMpgInput
            // 
            txtMpgInput.Location = new Point(12, 116);
            txtMpgInput.Name = "txtMpgInput";
            txtMpgInput.Size = new Size(125, 27);
            txtMpgInput.TabIndex = 6;
            // 
            // txtModelOutput
            // 
            txtModelOutput.Location = new Point(277, 62);
            txtModelOutput.Name = "txtModelOutput";
            txtModelOutput.Size = new Size(125, 27);
            txtModelOutput.TabIndex = 9;
            // 
            // txtModelInput
            // 
            txtModelInput.Location = new Point(12, 62);
            txtModelInput.Name = "txtModelInput";
            txtModelInput.Size = new Size(125, 27);
            txtModelInput.TabIndex = 8;
            // 
            // btnIncrement
            // 
            btnIncrement.Location = new Point(146, 292);
            btnIncrement.Name = "btnIncrement";
            btnIncrement.Size = new Size(122, 29);
            btnIncrement.TabIndex = 10;
            btnIncrement.Text = "Increment";
            btnIncrement.UseVisualStyleBackColor = true;
            btnIncrement.Click += btnIncrement_Click;
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Location = new Point(183, 15);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(45, 20);
            lblMake.TabIndex = 11;
            lblMake.Text = "Make";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(179, 65);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(52, 20);
            lblModel.TabIndex = 12;
            lblModel.Text = "Model";
            // 
            // lblMpg
            // 
            lblMpg.AutoSize = true;
            lblMpg.Location = new Point(153, 119);
            lblMpg.Name = "lblMpg";
            lblMpg.Size = new Size(115, 20);
            lblMpg.TabIndex = 13;
            lblMpg.Text = "Miles Per Gallon";
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(183, 180);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(45, 20);
            lblColor.TabIndex = 14;
            lblColor.Text = "Color";
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(188, 237);
            lblType.Name = "lblType";
            lblType.Size = new Size(40, 20);
            lblType.TabIndex = 15;
            lblType.Text = "Type";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 335);
            Controls.Add(lblType);
            Controls.Add(lblColor);
            Controls.Add(lblMpg);
            Controls.Add(lblModel);
            Controls.Add(lblMake);
            Controls.Add(btnIncrement);
            Controls.Add(txtModelOutput);
            Controls.Add(txtModelInput);
            Controls.Add(txtMpgOutput);
            Controls.Add(txtMpgInput);
            Controls.Add(txtColorOutput);
            Controls.Add(txtColorInput);
            Controls.Add(txtTypeOutput);
            Controls.Add(txtTypeInput);
            Controls.Add(txtMakeOutput);
            Controls.Add(txtMakeInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMakeInput;
        private TextBox txtMakeOutput;
        private TextBox txtTypeOutput;
        private TextBox txtTypeInput;
        private TextBox txtColorOutput;
        private TextBox txtColorInput;
        private TextBox txtMpgOutput;
        private TextBox txtMpgInput;
        private TextBox txtModelOutput;
        private TextBox txtModelInput;
        private Button btnIncrement;
        private Label lblMake;
        private Label lblModel;
        private Label lblMpg;
        private Label lblColor;
        private Label lblType;
    }
}
