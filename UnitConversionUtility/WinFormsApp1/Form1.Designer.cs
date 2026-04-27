namespace WinFormsApp1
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
            tabMain = new TabControl();
            tabVolume = new TabPage();
            txtGallon = new TextBox();
            txtQuart = new TextBox();
            txtPint = new TextBox();
            txtLiter = new TextBox();
            lblGallon = new Label();
            lblQuart = new Label();
            lblPint = new Label();
            lblLiter = new Label();
            tabWeight = new TabPage();
            txtTon = new TextBox();
            txtOunce = new TextBox();
            txtKg = new TextBox();
            txtPound = new TextBox();
            lblTon = new Label();
            lblOunce = new Label();
            lblKg = new Label();
            lblPound = new Label();
            btnExit = new Button();
            tabMain.SuspendLayout();
            tabVolume.SuspendLayout();
            tabWeight.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabVolume);
            tabMain.Controls.Add(tabWeight);
            tabMain.Location = new Point(2, 2);
            tabMain.Margin = new Padding(3, 2, 3, 2);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(248, 276);
            tabMain.TabIndex = 0;
            // 
            // tabVolume
            // 
            tabVolume.Controls.Add(txtGallon);
            tabVolume.Controls.Add(txtQuart);
            tabVolume.Controls.Add(txtPint);
            tabVolume.Controls.Add(txtLiter);
            tabVolume.Controls.Add(lblGallon);
            tabVolume.Controls.Add(lblQuart);
            tabVolume.Controls.Add(lblPint);
            tabVolume.Controls.Add(lblLiter);
            tabVolume.Location = new Point(4, 24);
            tabVolume.Margin = new Padding(3, 2, 3, 2);
            tabVolume.Name = "tabVolume";
            tabVolume.Padding = new Padding(3, 2, 3, 2);
            tabVolume.Size = new Size(240, 248);
            tabVolume.TabIndex = 0;
            tabVolume.Text = "Volume";
            tabVolume.UseVisualStyleBackColor = true;
            // 
            // txtGallon
            // 
            txtGallon.Location = new Point(114, 181);
            txtGallon.Margin = new Padding(3, 2, 3, 2);
            txtGallon.Name = "txtGallon";
            txtGallon.Size = new Size(110, 23);
            txtGallon.TabIndex = 7;
            txtGallon.TextChanged += txtGallon_TextChanged;
            // 
            // txtQuart
            // 
            txtQuart.Location = new Point(114, 128);
            txtQuart.Margin = new Padding(3, 2, 3, 2);
            txtQuart.Name = "txtQuart";
            txtQuart.Size = new Size(110, 23);
            txtQuart.TabIndex = 6;
            txtQuart.TextChanged += txtQuart_TextChanged;
            // 
            // txtPint
            // 
            txtPint.Location = new Point(114, 76);
            txtPint.Margin = new Padding(3, 2, 3, 2);
            txtPint.Name = "txtPint";
            txtPint.Size = new Size(110, 23);
            txtPint.TabIndex = 5;
            txtPint.TextChanged += txtPint_TextChanged;
            // 
            // txtLiter
            // 
            txtLiter.Location = new Point(114, 20);
            txtLiter.Margin = new Padding(3, 2, 3, 2);
            txtLiter.Name = "txtLiter";
            txtLiter.Size = new Size(110, 23);
            txtLiter.TabIndex = 4;
            txtLiter.TextChanged += txtLitter_TextChanged;
            // 
            // lblGallon
            // 
            lblGallon.AutoSize = true;
            lblGallon.Location = new Point(20, 183);
            lblGallon.Name = "lblGallon";
            lblGallon.Size = new Size(44, 15);
            lblGallon.TabIndex = 3;
            lblGallon.Text = "Gallon:";
            // 
            // lblQuart
            // 
            lblQuart.AutoSize = true;
            lblQuart.Location = new Point(20, 130);
            lblQuart.Name = "lblQuart";
            lblQuart.Size = new Size(40, 15);
            lblQuart.TabIndex = 2;
            lblQuart.Text = "Quart:";
            // 
            // lblPint
            // 
            lblPint.AutoSize = true;
            lblPint.Location = new Point(20, 79);
            lblPint.Name = "lblPint";
            lblPint.Size = new Size(31, 15);
            lblPint.TabIndex = 1;
            lblPint.Text = "Pint:";
            // 
            // lblLiter
            // 
            lblLiter.AutoSize = true;
            lblLiter.Location = new Point(20, 22);
            lblLiter.Name = "lblLiter";
            lblLiter.Size = new Size(33, 15);
            lblLiter.TabIndex = 0;
            lblLiter.Text = "Liter:";
            // 
            // tabWeight
            // 
            tabWeight.Controls.Add(txtTon);
            tabWeight.Controls.Add(txtOunce);
            tabWeight.Controls.Add(txtKg);
            tabWeight.Controls.Add(txtPound);
            tabWeight.Controls.Add(lblTon);
            tabWeight.Controls.Add(lblOunce);
            tabWeight.Controls.Add(lblKg);
            tabWeight.Controls.Add(lblPound);
            tabWeight.Location = new Point(4, 24);
            tabWeight.Margin = new Padding(3, 2, 3, 2);
            tabWeight.Name = "tabWeight";
            tabWeight.Padding = new Padding(3, 2, 3, 2);
            tabWeight.Size = new Size(240, 248);
            tabWeight.TabIndex = 1;
            tabWeight.Text = "Weight";
            tabWeight.UseVisualStyleBackColor = true;
            // 
            // txtTon
            // 
            txtTon.Location = new Point(114, 191);
            txtTon.Margin = new Padding(3, 2, 3, 2);
            txtTon.Name = "txtTon";
            txtTon.Size = new Size(110, 23);
            txtTon.TabIndex = 7;
            txtTon.TextChanged += txtTon_TextChanged;
            // 
            // txtOunce
            // 
            txtOunce.Location = new Point(114, 134);
            txtOunce.Margin = new Padding(3, 2, 3, 2);
            txtOunce.Name = "txtOunce";
            txtOunce.Size = new Size(110, 23);
            txtOunce.TabIndex = 6;
            txtOunce.TextChanged += txtOunce_TextChanged;
            // 
            // txtKg
            // 
            txtKg.Location = new Point(114, 82);
            txtKg.Margin = new Padding(3, 2, 3, 2);
            txtKg.Name = "txtKg";
            txtKg.Size = new Size(110, 23);
            txtKg.TabIndex = 5;
            txtKg.TextChanged += txtKg_TextChanged;
            // 
            // txtPound
            // 
            txtPound.Location = new Point(114, 24);
            txtPound.Margin = new Padding(3, 2, 3, 2);
            txtPound.Name = "txtPound";
            txtPound.Size = new Size(110, 23);
            txtPound.TabIndex = 4;
            txtPound.TextChanged += txtPound_TextChanged;
            // 
            // lblTon
            // 
            lblTon.AutoSize = true;
            lblTon.Location = new Point(20, 194);
            lblTon.Name = "lblTon";
            lblTon.Size = new Size(30, 15);
            lblTon.TabIndex = 3;
            lblTon.Text = "Ton:";
            // 
            // lblOunce
            // 
            lblOunce.AutoSize = true;
            lblOunce.Location = new Point(20, 136);
            lblOunce.Name = "lblOunce";
            lblOunce.Size = new Size(45, 15);
            lblOunce.TabIndex = 2;
            lblOunce.Text = "Ounce:";
            // 
            // lblKg
            // 
            lblKg.AutoSize = true;
            lblKg.Location = new Point(20, 85);
            lblKg.Name = "lblKg";
            lblKg.Size = new Size(55, 15);
            lblKg.TabIndex = 1;
            lblKg.Text = "Kilogram";
            // 
            // lblPound
            // 
            lblPound.AutoSize = true;
            lblPound.Location = new Point(20, 26);
            lblPound.Name = "lblPound";
            lblPound.Size = new Size(45, 15);
            lblPound.TabIndex = 0;
            lblPound.Text = "Pound:";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(146, 283);
            btnExit.Margin = new Padding(3, 2, 3, 2);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(82, 22);
            btnExit.TabIndex = 1;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(251, 314);
            ControlBox = false;
            Controls.Add(btnExit);
            Controls.Add(tabMain);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmMain";
            Text = "Unit Conversion Utility";
            tabMain.ResumeLayout(false);
            tabVolume.ResumeLayout(false);
            tabVolume.PerformLayout();
            tabWeight.ResumeLayout(false);
            tabWeight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabVolume;
        private TabPage tabWeight;
        private TextBox txtGallon;
        private TextBox txtQuart;
        private TextBox txtPint;
        private TextBox txtLiter;
        private Label lblGallon;
        private Label lblQuart;
        private Label lblPint;
        private Label lblLiter;
        private Label lblKg;
        private Label lblPound;
        private TextBox txtTon;
        private TextBox txtOunce;
        private TextBox txtKg;
        private TextBox txtPound;
        private Label lblTon;
        private Label lblOunce;
        private Button btnExit;
    }
}
