namespace FineForOverdueBooks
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
            txtBooksInput = new TextBox();
            txtOverdueInput = new TextBox();
            lblBooks = new Label();
            lblOverdue = new Label();
            lblFees = new Label();
            txtFeesOutput = new TextBox();
            SuspendLayout();
            // 
            // txtBooksInput
            // 
            txtBooksInput.Location = new Point(36, 32);
            txtBooksInput.Name = "txtBooksInput";
            txtBooksInput.Size = new Size(125, 27);
            txtBooksInput.TabIndex = 0;
            txtBooksInput.TextAlign = HorizontalAlignment.Center;
            txtBooksInput.TextChanged += txtBooksInput_TextChanged;
            // 
            // txtOverdueInput
            // 
            txtOverdueInput.Location = new Point(36, 110);
            txtOverdueInput.Name = "txtOverdueInput";
            txtOverdueInput.Size = new Size(125, 27);
            txtOverdueInput.TabIndex = 1;
            txtOverdueInput.TextAlign = HorizontalAlignment.Center;
            txtOverdueInput.TextChanged += txtOverdueInput_TextChanged;
            // 
            // lblBooks
            // 
            lblBooks.AutoSize = true;
            lblBooks.Location = new Point(12, 9);
            lblBooks.Name = "lblBooks";
            lblBooks.Size = new Size(186, 20);
            lblBooks.TabIndex = 0;
            lblBooks.Text = "Number of overdue books:";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Location = new Point(48, 87);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(102, 20);
            lblOverdue.TabIndex = 2;
            lblOverdue.Text = "Days overdue:";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Location = new Point(58, 167);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(76, 20);
            lblFees.TabIndex = 3;
            lblFees.Text = "Total fees:";
            // 
            // txtFeesOutput
            // 
            txtFeesOutput.Location = new Point(36, 190);
            txtFeesOutput.Name = "txtFeesOutput";
            txtFeesOutput.ReadOnly = true;
            txtFeesOutput.Size = new Size(125, 27);
            txtFeesOutput.TabIndex = 4;
            txtFeesOutput.TextAlign = HorizontalAlignment.Center;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(201, 239);
            Controls.Add(txtFeesOutput);
            Controls.Add(lblFees);
            Controls.Add(lblOverdue);
            Controls.Add(lblBooks);
            Controls.Add(txtOverdueInput);
            Controls.Add(txtBooksInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBooksInput;
        private TextBox txtOverdueInput;
        private Label lblBooks;
        private Label lblOverdue;
        private Label lblFees;
        private TextBox txtFeesOutput;
    }
}
