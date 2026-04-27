namespace MagicPotions
{
    partial class MainForm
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
            this.txtPotionNameInput = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIngredientsInput = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEffectInput = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPotencyInput = new System.Windows.Forms.TextBox();
            this.lstPotionDisplayList = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAddPotion = new System.Windows.Forms.Button();
            this.btnRemovePotion = new System.Windows.Forms.Button();
            this.btnExperimentPotion = new System.Windows.Forms.Button();
            this.btnSearchPotion = new System.Windows.Forms.Button();
            this.btnDisplayPotions = new System.Windows.Forms.Button();
            this.btnMysteryMix = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.lblStatusMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtPotionNameInput
            // 
            this.txtPotionNameInput.Location = new System.Drawing.Point(438, 59);
            this.txtPotionNameInput.Name = "txtPotionNameInput";
            this.txtPotionNameInput.Size = new System.Drawing.Size(306, 31);
            this.txtPotionNameInput.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Potion Name Input";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(59, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(362, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ingredients Input (comma separated)";
            // 
            // txtIngredientsInput
            // 
            this.txtIngredientsInput.Location = new System.Drawing.Point(438, 110);
            this.txtIngredientsInput.Name = "txtIngredientsInput";
            this.txtIngredientsInput.Size = new System.Drawing.Size(306, 31);
            this.txtIngredientsInput.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 165);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 25);
            this.label3.TabIndex = 5;
            this.label3.Text = "Effect Input";
            // 
            // txtEffectInput
            // 
            this.txtEffectInput.Location = new System.Drawing.Point(438, 165);
            this.txtEffectInput.Name = "txtEffectInput";
            this.txtEffectInput.Size = new System.Drawing.Size(306, 31);
            this.txtEffectInput.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(59, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(143, 25);
            this.label4.TabIndex = 7;
            this.label4.Text = "Potency Input";
            // 
            // txtPotencyInput
            // 
            this.txtPotencyInput.Location = new System.Drawing.Point(438, 220);
            this.txtPotencyInput.Name = "txtPotencyInput";
            this.txtPotencyInput.Size = new System.Drawing.Size(306, 31);
            this.txtPotencyInput.TabIndex = 6;
            // 
            // lstPotionDisplayList
            // 
            this.lstPotionDisplayList.FormattingEnabled = true;
            this.lstPotionDisplayList.ItemHeight = 25;
            this.lstPotionDisplayList.Location = new System.Drawing.Point(59, 450);
            this.lstPotionDisplayList.Name = "lstPotionDisplayList";
            this.lstPotionDisplayList.Size = new System.Drawing.Size(1232, 304);
            this.lstPotionDisplayList.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(59, 408);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(190, 25);
            this.label5.TabIndex = 9;
            this.label5.Text = "Potion Display List";
            // 
            // btnAddPotion
            // 
            this.btnAddPotion.Location = new System.Drawing.Point(788, 54);
            this.btnAddPotion.Name = "btnAddPotion";
            this.btnAddPotion.Size = new System.Drawing.Size(219, 81);
            this.btnAddPotion.TabIndex = 10;
            this.btnAddPotion.Text = "Add Potion";
            this.btnAddPotion.UseVisualStyleBackColor = true;
            this.btnAddPotion.Click += new System.EventHandler(this.btnAddPotion_Click);
            // 
            // btnRemovePotion
            // 
            this.btnRemovePotion.Location = new System.Drawing.Point(1039, 54);
            this.btnRemovePotion.Name = "btnRemovePotion";
            this.btnRemovePotion.Size = new System.Drawing.Size(219, 81);
            this.btnRemovePotion.TabIndex = 11;
            this.btnRemovePotion.Text = "Remove Potion";
            this.btnRemovePotion.UseVisualStyleBackColor = true;
            this.btnRemovePotion.Click += new System.EventHandler(this.btnRemovePotion_Click);
            // 
            // btnExperimentPotion
            // 
            this.btnExperimentPotion.Location = new System.Drawing.Point(1039, 279);
            this.btnExperimentPotion.Name = "btnExperimentPotion";
            this.btnExperimentPotion.Size = new System.Drawing.Size(219, 81);
            this.btnExperimentPotion.TabIndex = 12;
            this.btnExperimentPotion.Text = "Experiment Potion";
            this.btnExperimentPotion.UseVisualStyleBackColor = true;
            this.btnExperimentPotion.Click += new System.EventHandler(this.btnExperimentPotion_Click);
            // 
            // btnSearchPotion
            // 
            this.btnSearchPotion.Location = new System.Drawing.Point(788, 279);
            this.btnSearchPotion.Name = "btnSearchPotion";
            this.btnSearchPotion.Size = new System.Drawing.Size(219, 81);
            this.btnSearchPotion.TabIndex = 13;
            this.btnSearchPotion.Text = "Search Potion";
            this.btnSearchPotion.UseVisualStyleBackColor = true;
            this.btnSearchPotion.Click += new System.EventHandler(this.btnSearchPotion_Click);
            // 
            // btnDisplayPotions
            // 
            this.btnDisplayPotions.Location = new System.Drawing.Point(788, 165);
            this.btnDisplayPotions.Name = "btnDisplayPotions";
            this.btnDisplayPotions.Size = new System.Drawing.Size(219, 81);
            this.btnDisplayPotions.TabIndex = 14;
            this.btnDisplayPotions.Text = "Display Potions";
            this.btnDisplayPotions.UseVisualStyleBackColor = true;
            this.btnDisplayPotions.Click += new System.EventHandler(this.btnDisplayPotions_Click);
            // 
            // btnMysteryMix
            // 
            this.btnMysteryMix.Location = new System.Drawing.Point(1039, 165);
            this.btnMysteryMix.Name = "btnMysteryMix";
            this.btnMysteryMix.Size = new System.Drawing.Size(219, 81);
            this.btnMysteryMix.TabIndex = 15;
            this.btnMysteryMix.Text = "Mystery Mix";
            this.btnMysteryMix.UseVisualStyleBackColor = true;
            this.btnMysteryMix.Click += new System.EventHandler(this.btnMysteryMix_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(64, 791);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 25);
            this.label6.TabIndex = 16;
            this.label6.Text = "Status";
            // 
            // lblStatusMessage
            // 
            this.lblStatusMessage.AutoSize = true;
            this.lblStatusMessage.Location = new System.Drawing.Point(149, 791);
            this.lblStatusMessage.Name = "lblStatusMessage";
            this.lblStatusMessage.Size = new System.Drawing.Size(100, 25);
            this.lblStatusMessage.TabIndex = 17;
            this.lblStatusMessage.Text = "Message";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1392, 904);
            this.Controls.Add(this.lblStatusMessage);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnMysteryMix);
            this.Controls.Add(this.btnDisplayPotions);
            this.Controls.Add(this.btnSearchPotion);
            this.Controls.Add(this.btnExperimentPotion);
            this.Controls.Add(this.btnRemovePotion);
            this.Controls.Add(this.btnAddPotion);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lstPotionDisplayList);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtPotencyInput);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtEffectInput);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtIngredientsInput);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPotionNameInput);
            this.Name = "MainForm";
            this.Text = "MagicPotions";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPotionNameInput;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIngredientsInput;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEffectInput;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPotencyInput;
        private System.Windows.Forms.ListBox lstPotionDisplayList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAddPotion;
        private System.Windows.Forms.Button btnRemovePotion;
        private System.Windows.Forms.Button btnExperimentPotion;
        private System.Windows.Forms.Button btnSearchPotion;
        private System.Windows.Forms.Button btnDisplayPotions;
        private System.Windows.Forms.Button btnMysteryMix;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblStatusMessage;
    }
}

