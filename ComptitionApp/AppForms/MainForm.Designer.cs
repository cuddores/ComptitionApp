namespace ComptitionApp.AppForms
{
    partial class OrganizerForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrganizerForm));
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.Oranizer_Panel = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.Organizer_Label = new System.Windows.Forms.Label();
            this.GoodMorning_Label = new System.Windows.Forms.Label();
            this.Competitin_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.Member_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.Jury_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.AddJuryModer_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Oranizer_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 15;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // Oranizer_Panel
            // 
            this.Oranizer_Panel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Oranizer_Panel.BorderRadius = 25;
            this.Oranizer_Panel.Controls.Add(this.Organizer_Label);
            this.Oranizer_Panel.FillColor = System.Drawing.Color.RoyalBlue;
            this.Oranizer_Panel.FillColor2 = System.Drawing.Color.RoyalBlue;
            this.Oranizer_Panel.FillColor3 = System.Drawing.Color.RoyalBlue;
            this.Oranizer_Panel.FillColor4 = System.Drawing.Color.RoyalBlue;
            this.Oranizer_Panel.Location = new System.Drawing.Point(17, 12);
            this.Oranizer_Panel.Name = "Oranizer_Panel";
            this.Oranizer_Panel.Size = new System.Drawing.Size(1375, 74);
            this.Oranizer_Panel.TabIndex = 1;
            // 
            // Organizer_Label
            // 
            this.Organizer_Label.AutoSize = true;
            this.Organizer_Label.BackColor = System.Drawing.Color.Transparent;
            this.Organizer_Label.Font = new System.Drawing.Font("Century Gothic", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Organizer_Label.ForeColor = System.Drawing.Color.White;
            this.Organizer_Label.Location = new System.Drawing.Point(509, 12);
            this.Organizer_Label.Name = "Organizer_Label";
            this.Organizer_Label.Size = new System.Drawing.Size(390, 44);
            this.Organizer_Label.TabIndex = 0;
            this.Organizer_Label.Text = "Окно организатора";
            // 
            // GoodMorning_Label
            // 
            this.GoodMorning_Label.AutoSize = true;
            this.GoodMorning_Label.Font = new System.Drawing.Font("Century Gothic", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GoodMorning_Label.ForeColor = System.Drawing.Color.RoyalBlue;
            this.GoodMorning_Label.Location = new System.Drawing.Point(12, 101);
            this.GoodMorning_Label.Name = "GoodMorning_Label";
            this.GoodMorning_Label.Size = new System.Drawing.Size(242, 30);
            this.GoodMorning_Label.TabIndex = 2;
            this.GoodMorning_Label.Text = "Доброе утро! ФИО";
            // 
            // Competitin_Btn
            // 
            this.Competitin_Btn.BorderColor = System.Drawing.Color.HotPink;
            this.Competitin_Btn.BorderRadius = 20;
            this.Competitin_Btn.BorderThickness = 2;
            this.Competitin_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Competitin_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Competitin_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Competitin_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Competitin_Btn.FillColor = System.Drawing.Color.DeepPink;
            this.Competitin_Btn.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Competitin_Btn.ForeColor = System.Drawing.Color.White;
            this.Competitin_Btn.Location = new System.Drawing.Point(560, 164);
            this.Competitin_Btn.Name = "Competitin_Btn";
            this.Competitin_Btn.Size = new System.Drawing.Size(832, 66);
            this.Competitin_Btn.TabIndex = 9;
            this.Competitin_Btn.Text = "Мероприятия";
            this.Competitin_Btn.Click += new System.EventHandler(this.Competitin_Btn_Click);
            // 
            // Member_Btn
            // 
            this.Member_Btn.BorderColor = System.Drawing.Color.HotPink;
            this.Member_Btn.BorderRadius = 20;
            this.Member_Btn.BorderThickness = 2;
            this.Member_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Member_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Member_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Member_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Member_Btn.FillColor = System.Drawing.Color.DeepPink;
            this.Member_Btn.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Member_Btn.ForeColor = System.Drawing.Color.White;
            this.Member_Btn.Location = new System.Drawing.Point(560, 256);
            this.Member_Btn.Name = "Member_Btn";
            this.Member_Btn.Size = new System.Drawing.Size(832, 66);
            this.Member_Btn.TabIndex = 10;
            this.Member_Btn.Text = "Участники";
            // 
            // Jury_Btn
            // 
            this.Jury_Btn.BorderColor = System.Drawing.Color.HotPink;
            this.Jury_Btn.BorderRadius = 20;
            this.Jury_Btn.BorderThickness = 2;
            this.Jury_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Jury_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Jury_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Jury_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Jury_Btn.FillColor = System.Drawing.Color.DeepPink;
            this.Jury_Btn.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Jury_Btn.ForeColor = System.Drawing.Color.White;
            this.Jury_Btn.Location = new System.Drawing.Point(560, 348);
            this.Jury_Btn.Name = "Jury_Btn";
            this.Jury_Btn.Size = new System.Drawing.Size(832, 66);
            this.Jury_Btn.TabIndex = 11;
            this.Jury_Btn.Text = "Жюри";
            // 
            // AddJuryModer_Btn
            // 
            this.AddJuryModer_Btn.BorderColor = System.Drawing.Color.SteelBlue;
            this.AddJuryModer_Btn.BorderRadius = 20;
            this.AddJuryModer_Btn.BorderThickness = 2;
            this.AddJuryModer_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.AddJuryModer_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.AddJuryModer_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.AddJuryModer_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.AddJuryModer_Btn.FillColor = System.Drawing.Color.DodgerBlue;
            this.AddJuryModer_Btn.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddJuryModer_Btn.ForeColor = System.Drawing.Color.White;
            this.AddJuryModer_Btn.Location = new System.Drawing.Point(560, 440);
            this.AddJuryModer_Btn.Name = "AddJuryModer_Btn";
            this.AddJuryModer_Btn.Size = new System.Drawing.Size(832, 66);
            this.AddJuryModer_Btn.TabIndex = 12;
            this.AddJuryModer_Btn.Text = "Зарегистрировать жюри/модератора";
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderRadius = 20;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.DeepPink;
            this.guna2Button1.Font = new System.Drawing.Font("Century Gothic", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.guna2Button1.ForeColor = System.Drawing.Color.White;
            this.guna2Button1.Location = new System.Drawing.Point(75, 564);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(351, 50);
            this.guna2Button1.TabIndex = 13;
            this.guna2Button1.Text = "Добавить профиль";
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.BorderRadius = 15;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(17, 164);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(467, 377);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2PictureBox1.TabIndex = 14;
            this.guna2PictureBox1.TabStop = false;
            // 
            // OrganizerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1413, 780);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.guna2Button1);
            this.Controls.Add(this.AddJuryModer_Btn);
            this.Controls.Add(this.Jury_Btn);
            this.Controls.Add(this.Member_Btn);
            this.Controls.Add(this.Competitin_Btn);
            this.Controls.Add(this.GoodMorning_Label);
            this.Controls.Add(this.Oranizer_Panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "OrganizerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Oranizer_Panel.ResumeLayout(false);
            this.Oranizer_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label GoodMorning_Label;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel Oranizer_Panel;
        private System.Windows.Forms.Label Organizer_Label;
        private Guna.UI2.WinForms.Guna2Button Member_Btn;
        private Guna.UI2.WinForms.Guna2Button Competitin_Btn;
        private Guna.UI2.WinForms.Guna2Button AddJuryModer_Btn;
        private Guna.UI2.WinForms.Guna2Button Jury_Btn;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
    }
}