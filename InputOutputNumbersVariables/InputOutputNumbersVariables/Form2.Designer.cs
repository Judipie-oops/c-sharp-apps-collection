namespace InputOutputNumbersVariables
{
    partial class frmTip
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
            lblFood = new Label();
            lblTax = new Label();
            lblTipPercent = new Label();
            lblTipAmount = new Label();
            lblTotalAmount = new Label();
            lblPerPerson = new Label();
            txtFood = new TextBox();
            txtTax = new TextBox();
            txtTipPercent = new TextBox();
            txtTipAmount = new TextBox();
            txtTotalAmount = new TextBox();
            txtPerPerson = new TextBox();
            SuspendLayout();
            // 
            // lblFood
            // 
            lblFood.AutoSize = true;
            lblFood.Location = new Point(9, 146);
            lblFood.Name = "lblFood";
            lblFood.Size = new Size(100, 20);
            lblFood.TabIndex = 0;
            lblFood.Text = "Food Amount";
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.Location = new Point(81, 77);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(87, 20);
            lblTax.TabIndex = 1;
            lblTax.Text = "Tax Amount";
            // 
            // lblTipPercent
            // 
            lblTipPercent.AutoSize = true;
            lblTipPercent.Location = new Point(159, 15);
            lblTipPercent.Name = "lblTipPercent";
            lblTipPercent.Size = new Size(82, 20);
            lblTipPercent.TabIndex = 2;
            lblTipPercent.Text = "Tip Percent";
            // 
            // lblTipAmount
            // 
            lblTipAmount.AutoSize = true;
            lblTipAmount.Location = new Point(237, 203);
            lblTipAmount.Name = "lblTipAmount";
            lblTipAmount.Size = new Size(87, 20);
            lblTipAmount.TabIndex = 3;
            lblTipAmount.Text = "Tip Amount";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(320, 120);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(99, 20);
            lblTotalAmount.TabIndex = 4;
            lblTotalAmount.Text = "Total Amount";
            // 
            // lblPerPerson
            // 
            lblPerPerson.AutoSize = true;
            lblPerPerson.Location = new Point(413, 46);
            lblPerPerson.Name = "lblPerPerson";
            lblPerPerson.Size = new Size(113, 20);
            lblPerPerson.TabIndex = 5;
            lblPerPerson.Text = "Total Per Person";
            // 
            // txtFood
            // 
            txtFood.Location = new Point(115, 146);
            txtFood.Name = "txtFood";
            txtFood.Size = new Size(125, 27);
            txtFood.TabIndex = 6;
            txtFood.TextChanged += txtFood_TextChanged;
            // 
            // txtTax
            // 
            txtTax.Location = new Point(174, 77);
            txtTax.Name = "txtTax";
            txtTax.ReadOnly = true;
            txtTax.Size = new Size(125, 27);
            txtTax.TabIndex = 7;
            // 
            // txtTipPercent
            // 
            txtTipPercent.Location = new Point(247, 12);
            txtTipPercent.Name = "txtTipPercent";
            txtTipPercent.Size = new Size(125, 27);
            txtTipPercent.TabIndex = 8;
            txtTipPercent.TextChanged += txtTipPercent_TextChanged;
            // 
            // txtTipAmount
            // 
            txtTipAmount.Location = new Point(330, 200);
            txtTipAmount.Name = "txtTipAmount";
            txtTipAmount.ReadOnly = true;
            txtTipAmount.Size = new Size(125, 27);
            txtTipAmount.TabIndex = 9;
            // 
            // txtTotalAmount
            // 
            txtTotalAmount.Location = new Point(425, 120);
            txtTotalAmount.Name = "txtTotalAmount";
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.Size = new Size(125, 27);
            txtTotalAmount.TabIndex = 10;
            // 
            // txtPerPerson
            // 
            txtPerPerson.Location = new Point(532, 43);
            txtPerPerson.Name = "txtPerPerson";
            txtPerPerson.ReadOnly = true;
            txtPerPerson.Size = new Size(125, 27);
            txtPerPerson.TabIndex = 11;
            // 
            // frmTip
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(667, 243);
            Controls.Add(txtPerPerson);
            Controls.Add(txtTotalAmount);
            Controls.Add(txtTipAmount);
            Controls.Add(txtTipPercent);
            Controls.Add(txtTax);
            Controls.Add(txtFood);
            Controls.Add(lblPerPerson);
            Controls.Add(lblTotalAmount);
            Controls.Add(lblTipAmount);
            Controls.Add(lblTipPercent);
            Controls.Add(lblTax);
            Controls.Add(lblFood);
            Name = "frmTip";
            Text = "Tip Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFood;
        private Label lblTax;
        private Label lblTipPercent;
        private Label lblTipAmount;
        private Label lblTotalAmount;
        private Label lblPerPerson;
        private TextBox txtFood;
        private TextBox txtTax;
        private TextBox txtTipPercent;
        private TextBox txtTipAmount;
        private TextBox txtTotalAmount;
        private TextBox txtPerPerson;
    }
}