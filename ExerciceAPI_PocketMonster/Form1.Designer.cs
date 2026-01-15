namespace ExerciceAPI_PocketMonster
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
            comboBoxNamePockemon = new ComboBox();
            lblEnglishName = new Label();
            lbl = new Label();
            lbl2 = new Label();
            label1 = new Label();
            lblSkill1 = new Label();
            lblSkill2 = new Label();
            SuspendLayout();
            // 
            // comboBoxNamePockemon
            // 
            comboBoxNamePockemon.FormattingEnabled = true;
            comboBoxNamePockemon.Items.AddRange(new object[] { "pikachu (25)", "bulbizare (1)", "salamèche (4)", "carapuce (7)", "papilusion (12)", "machopeur (67)", "tygnon (107)", "kicklee (106)" });
            comboBoxNamePockemon.Location = new Point(12, 12);
            comboBoxNamePockemon.Name = "comboBoxNamePockemon";
            comboBoxNamePockemon.Size = new Size(151, 28);
            comboBoxNamePockemon.TabIndex = 0;
            // 
            // lblEnglishName
            // 
            lblEnglishName.AutoSize = true;
            lblEnglishName.Location = new Point(12, 102);
            lblEnglishName.Name = "lblEnglishName";
            lblEnglishName.Size = new Size(90, 20);
            lblEnglishName.TabIndex = 1;
            lblEnglishName.Text = "nom anglais";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Location = new Point(204, 102);
            lbl.Name = "lbl";
            lbl.Size = new Size(103, 20);
            lbl.TabIndex = 2;
            lbl.Text = "compétence 1";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(432, 102);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(103, 20);
            lbl2.TabIndex = 3;
            lbl2.Text = "compétence 2";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 153);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 4;
            label1.Text = "label1";
            // 
            // lblSkill1
            // 
            lblSkill1.AutoSize = true;
            lblSkill1.Location = new Point(204, 153);
            lblSkill1.Name = "lblSkill1";
            lblSkill1.Size = new Size(50, 20);
            lblSkill1.TabIndex = 5;
            lblSkill1.Text = "label2";
            // 
            // lblSkill2
            // 
            lblSkill2.AutoSize = true;
            lblSkill2.Location = new Point(432, 153);
            lblSkill2.Name = "lblSkill2";
            lblSkill2.Size = new Size(50, 20);
            lblSkill2.TabIndex = 6;
            lblSkill2.Text = "label3";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 591);
            Controls.Add(lblSkill2);
            Controls.Add(lblSkill1);
            Controls.Add(label1);
            Controls.Add(lbl2);
            Controls.Add(lbl);
            Controls.Add(lblEnglishName);
            Controls.Add(comboBoxNamePockemon);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxNamePockemon;
        private Label lblEnglishName;
        private Label lbl;
        private Label lbl2;
        private Label label1;
        private Label lblSkill1;
        private Label lblSkill2;
    }
}
