namespace C_Final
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            txtWoodToys = new TextBox();
            txtPlushToys = new TextBox();
            txtCandyCanes = new TextBox();
            btnCalculate = new Button();
            btnMessage = new Button();
            btnClear = new Button();
            txtOutput = new TextBox();
            gbECM = new GroupBox();
            rbHolidayBoostMode = new RadioButton();
            rbStandardMode = new RadioButton();
            lblMessage = new Label();
            lblWoodToys = new Label();
            lblCandyCanes = new Label();
            lblPlushToys = new Label();
            txtMinutesWorked = new TextBox();
            lblMinutesWorked = new Label();
            btnDarkMode = new Button();
            btnLightMode = new Button();
            pbNoelleIdle = new PictureBox();
            pbNoelleClick = new PictureBox();
            tmrNoelleClick = new System.Windows.Forms.Timer(components);
            pbNoelleDark = new PictureBox();
            gbECM.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbNoelleIdle).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbNoelleClick).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbNoelleDark).BeginInit();
            SuspendLayout();
            // 
            // txtWoodToys
            // 
            txtWoodToys.Location = new Point(14, 121);
            txtWoodToys.Margin = new Padding(3, 4, 3, 4);
            txtWoodToys.Name = "txtWoodToys";
            txtWoodToys.Size = new Size(175, 27);
            txtWoodToys.TabIndex = 0;
            // 
            // txtPlushToys
            // 
            txtPlushToys.Location = new Point(14, 201);
            txtPlushToys.Margin = new Padding(3, 4, 3, 4);
            txtPlushToys.Name = "txtPlushToys";
            txtPlushToys.Size = new Size(175, 27);
            txtPlushToys.TabIndex = 1;
            // 
            // txtCandyCanes
            // 
            txtCandyCanes.Location = new Point(15, 285);
            txtCandyCanes.Margin = new Padding(3, 4, 3, 4);
            txtCandyCanes.Name = "txtCandyCanes";
            txtCandyCanes.Size = new Size(174, 27);
            txtCandyCanes.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(433, 27);
            btnCalculate.Margin = new Padding(3, 4, 3, 4);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(139, 37);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnMessage
            // 
            btnMessage.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMessage.Location = new Point(287, 27);
            btnMessage.Margin = new Padding(3, 4, 3, 4);
            btnMessage.Name = "btnMessage";
            btnMessage.Size = new Size(140, 37);
            btnMessage.TabIndex = 4;
            btnMessage.Text = "Message";
            btnMessage.UseVisualStyleBackColor = true;
            btnMessage.Click += btnMessage_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(433, 71);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(139, 37);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtOutput
            // 
            txtOutput.Font = new Font("Harlow Solid Italic", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtOutput.Location = new Point(14, 468);
            txtOutput.Margin = new Padding(3, 4, 3, 4);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.ReadOnly = true;
            txtOutput.Size = new Size(333, 188);
            txtOutput.TabIndex = 7;
            // 
            // gbECM
            // 
            gbECM.Controls.Add(rbHolidayBoostMode);
            gbECM.Controls.Add(rbStandardMode);
            gbECM.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            gbECM.Location = new Point(14, 16);
            gbECM.Margin = new Padding(3, 4, 3, 4);
            gbECM.Name = "gbECM";
            gbECM.Padding = new Padding(3, 4, 3, 4);
            gbECM.Size = new Size(267, 97);
            gbECM.TabIndex = 8;
            gbECM.TabStop = false;
            gbECM.Text = "Energy Conversion Mode";
            // 
            // rbHolidayBoostMode
            // 
            rbHolidayBoostMode.AutoSize = true;
            rbHolidayBoostMode.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbHolidayBoostMode.Location = new Point(7, 61);
            rbHolidayBoostMode.Margin = new Padding(3, 4, 3, 4);
            rbHolidayBoostMode.Name = "rbHolidayBoostMode";
            rbHolidayBoostMode.Size = new Size(229, 25);
            rbHolidayBoostMode.TabIndex = 1;
            rbHolidayBoostMode.TabStop = true;
            rbHolidayBoostMode.Text = "Holiday Boost Mode";
            rbHolidayBoostMode.UseVisualStyleBackColor = true;
            // 
            // rbStandardMode
            // 
            rbStandardMode.AutoSize = true;
            rbStandardMode.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rbStandardMode.Location = new Point(7, 29);
            rbStandardMode.Margin = new Padding(3, 4, 3, 4);
            rbStandardMode.Name = "rbStandardMode";
            rbStandardMode.Size = new Size(187, 25);
            rbStandardMode.TabIndex = 0;
            rbStandardMode.TabStop = true;
            rbStandardMode.Text = "Standard Mode";
            rbStandardMode.UseVisualStyleBackColor = true;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Blackadder ITC", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessage.Location = new Point(260, 212);
            lblMessage.MaximumSize = new Size(286, 1333);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(0, 51);
            lblMessage.TabIndex = 9;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWoodToys
            // 
            lblWoodToys.AutoSize = true;
            lblWoodToys.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWoodToys.Location = new Point(15, 152);
            lblWoodToys.Name = "lblWoodToys";
            lblWoodToys.Size = new Size(178, 21);
            lblWoodToys.TabIndex = 10;
            lblWoodToys.Text = "Wood Toys Made";
            // 
            // lblCandyCanes
            // 
            lblCandyCanes.AutoSize = true;
            lblCandyCanes.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCandyCanes.Location = new Point(13, 317);
            lblCandyCanes.Name = "lblCandyCanes";
            lblCandyCanes.Size = new Size(199, 21);
            lblCandyCanes.TabIndex = 11;
            lblCandyCanes.Text = "Candy Canes Eaten";
            // 
            // lblPlushToys
            // 
            lblPlushToys.AutoSize = true;
            lblPlushToys.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlushToys.Location = new Point(14, 232);
            lblPlushToys.Name = "lblPlushToys";
            lblPlushToys.Size = new Size(179, 21);
            lblPlushToys.TabIndex = 12;
            lblPlushToys.Text = "Plush Toys Made";
            // 
            // txtMinutesWorked
            // 
            txtMinutesWorked.Location = new Point(13, 373);
            txtMinutesWorked.Name = "txtMinutesWorked";
            txtMinutesWorked.Size = new Size(175, 27);
            txtMinutesWorked.TabIndex = 13;
            // 
            // lblMinutesWorked
            // 
            lblMinutesWorked.AutoSize = true;
            lblMinutesWorked.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMinutesWorked.Location = new Point(11, 403);
            lblMinutesWorked.Name = "lblMinutesWorked";
            lblMinutesWorked.Size = new Size(177, 21);
            lblMinutesWorked.TabIndex = 14;
            lblMinutesWorked.Text = "Minutes Worked";
            // 
            // btnDarkMode
            // 
            btnDarkMode.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDarkMode.Location = new Point(287, 71);
            btnDarkMode.Margin = new Padding(3, 4, 3, 4);
            btnDarkMode.Name = "btnDarkMode";
            btnDarkMode.Size = new Size(140, 37);
            btnDarkMode.TabIndex = 18;
            btnDarkMode.Text = "Dark Mode";
            btnDarkMode.UseVisualStyleBackColor = true;
            btnDarkMode.Click += btnDarkMode_Click;
            // 
            // btnLightMode
            // 
            btnLightMode.BackColor = Color.Black;
            btnLightMode.Font = new Font("Ravie", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLightMode.ForeColor = Color.White;
            btnLightMode.Location = new Point(287, 71);
            btnLightMode.Margin = new Padding(3, 4, 3, 4);
            btnLightMode.Name = "btnLightMode";
            btnLightMode.Size = new Size(140, 37);
            btnLightMode.TabIndex = 19;
            btnLightMode.Text = "Light Mode";
            btnLightMode.UseVisualStyleBackColor = false;
            btnLightMode.Visible = false;
            btnLightMode.Click += btnLightMode_Click;
            // 
            // pbNoelleIdle
            // 
            pbNoelleIdle.Image = (Image)resources.GetObject("pbNoelleIdle.Image");
            pbNoelleIdle.Location = new Point(362, 468);
            pbNoelleIdle.Name = "pbNoelleIdle";
            pbNoelleIdle.Size = new Size(210, 199);
            pbNoelleIdle.TabIndex = 20;
            pbNoelleIdle.TabStop = false;
            pbNoelleIdle.Click += pbNoelleIdle_Click;
            // 
            // pbNoelleClick
            // 
            pbNoelleClick.Image = (Image)resources.GetObject("pbNoelleClick.Image");
            pbNoelleClick.Location = new Point(359, 403);
            pbNoelleClick.Name = "pbNoelleClick";
            pbNoelleClick.Size = new Size(213, 264);
            pbNoelleClick.TabIndex = 21;
            pbNoelleClick.TabStop = false;
            pbNoelleClick.Visible = false;
            // 
            // tmrNoelleClick
            // 
            tmrNoelleClick.Interval = 1000;
            tmrNoelleClick.Tag = "";
            tmrNoelleClick.Tick += timer1_Tick;
            // 
            // pbNoelleDark
            // 
            pbNoelleDark.Image = (Image)resources.GetObject("pbNoelleDark.Image");
            pbNoelleDark.Location = new Point(372, 477);
            pbNoelleDark.Name = "pbNoelleDark";
            pbNoelleDark.Size = new Size(190, 180);
            pbNoelleDark.TabIndex = 22;
            pbNoelleDark.TabStop = false;
            pbNoelleDark.Visible = false;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(125, 218, 244);
            ClientSize = new Size(585, 669);
            Controls.Add(pbNoelleClick);
            Controls.Add(pbNoelleDark);
            Controls.Add(lblMinutesWorked);
            Controls.Add(txtMinutesWorked);
            Controls.Add(lblPlushToys);
            Controls.Add(lblCandyCanes);
            Controls.Add(lblWoodToys);
            Controls.Add(lblMessage);
            Controls.Add(gbECM);
            Controls.Add(txtOutput);
            Controls.Add(btnClear);
            Controls.Add(btnMessage);
            Controls.Add(btnCalculate);
            Controls.Add(txtCandyCanes);
            Controls.Add(txtPlushToys);
            Controls.Add(txtWoodToys);
            Controls.Add(pbNoelleIdle);
            Controls.Add(btnLightMode);
            Controls.Add(btnDarkMode);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmMain";
            Text = "Elf Efficency Enhancer";
            Load += frmMain_Load;
            gbECM.ResumeLayout(false);
            gbECM.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbNoelleIdle).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbNoelleClick).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbNoelleDark).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtWoodToys;
        private TextBox txtPlushToys;
        private TextBox txtCandyCanes;
        private Button btnCalculate;
        private Button btnMessage;
        private Button btnClear;
        private TextBox txtOutput;
        private GroupBox gbECM;
        private RadioButton rbHolidayBoostMode;
        private RadioButton rbStandardMode;
        private Label lblMessage;
        private Label lblWoodToys;
        private Label lblCandyCanes;
        private Label lblPlushToys;
        private TextBox txtMinutesWorked;
        private Label lblMinutesWorked;
        private Button btnDarkMode;
        private Button btnLightMode;
        private PictureBox pbNoelleIdle;
        private PictureBox pbNoelleClick;
        private System.Windows.Forms.Timer tmrNoelleClick;
        private PictureBox pbNoelleDark;
    }
}
