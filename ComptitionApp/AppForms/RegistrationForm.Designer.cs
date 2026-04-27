namespace ComptitionApp.AppForms
{
    partial class RegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            this.OrgCompetition_Panel = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.OrgCompetition_Label = new System.Windows.Forms.Label();
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.Email_Label = new System.Windows.Forms.Label();
            this.Passwod_Label = new System.Windows.Forms.Label();
            this.Email_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.Password_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.Captcha_Label = new System.Windows.Forms.Label();
            this.Captcha_TextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.OK_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.Cancel_Btn = new Guna.UI2.WinForms.Guna2Button();
            this.Captcha_PictureBox = new Guna.UI2.WinForms.Guna2PictureBox();
            this.Time_Label = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.OrgCompetition_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Captcha_PictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // OrgCompetition_Panel
            // 
            this.OrgCompetition_Panel.BackColor = System.Drawing.Color.Transparent;
            this.OrgCompetition_Panel.BorderRadius = 25;
            this.OrgCompetition_Panel.Controls.Add(this.OrgCompetition_Label);
            this.OrgCompetition_Panel.FillColor = System.Drawing.Color.RoyalBlue;
            this.OrgCompetition_Panel.FillColor2 = System.Drawing.Color.RoyalBlue;
            this.OrgCompetition_Panel.FillColor3 = System.Drawing.Color.RoyalBlue;
            this.OrgCompetition_Panel.FillColor4 = System.Drawing.Color.RoyalBlue;
            this.OrgCompetition_Panel.Location = new System.Drawing.Point(12, 12);
            this.OrgCompetition_Panel.Name = "OrgCompetition_Panel";
            this.OrgCompetition_Panel.Size = new System.Drawing.Size(643, 56);
            this.OrgCompetition_Panel.TabIndex = 0;
            // 
            // OrgCompetition_Label
            // 
            this.OrgCompetition_Label.AutoSize = true;
            this.OrgCompetition_Label.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OrgCompetition_Label.ForeColor = System.Drawing.Color.White;
            this.OrgCompetition_Label.Location = new System.Drawing.Point(118, 12);
            this.OrgCompetition_Label.Name = "OrgCompetition_Label";
            this.OrgCompetition_Label.Size = new System.Drawing.Size(385, 32);
            this.OrgCompetition_Label.TabIndex = 0;
            this.OrgCompetition_Label.Text = "Организация мероприятий";
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 15;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // Email_Label
            // 
            this.Email_Label.AutoSize = true;
            this.Email_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Email_Label.Location = new System.Drawing.Point(55, 100);
            this.Email_Label.Name = "Email_Label";
            this.Email_Label.Size = new System.Drawing.Size(61, 23);
            this.Email_Label.TabIndex = 1;
            this.Email_Label.Text = "Email";
            // 
            // Passwod_Label
            // 
            this.Passwod_Label.AutoSize = true;
            this.Passwod_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Passwod_Label.Location = new System.Drawing.Point(38, 150);
            this.Passwod_Label.Name = "Passwod_Label";
            this.Passwod_Label.Size = new System.Drawing.Size(81, 23);
            this.Passwod_Label.TabIndex = 2;
            this.Passwod_Label.Text = "Пароль";
            // 
            // Email_TextBox
            // 
            this.Email_TextBox.BorderRadius = 12;
            this.Email_TextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Email_TextBox.DefaultText = "";
            this.Email_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Email_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Email_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Email_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Email_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Email_TextBox.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Email_TextBox.ForeColor = System.Drawing.Color.Black;
            this.Email_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Email_TextBox.Location = new System.Drawing.Point(143, 94);
            this.Email_TextBox.Margin = new System.Windows.Forms.Padding(4);
            this.Email_TextBox.Name = "Email_TextBox";
            this.Email_TextBox.PlaceholderText = "";
            this.Email_TextBox.SelectedText = "";
            this.Email_TextBox.Size = new System.Drawing.Size(424, 35);
            this.Email_TextBox.TabIndex = 4;
            // 
            // Password_TextBox
            // 
            this.Password_TextBox.BorderRadius = 12;
            this.Password_TextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Password_TextBox.DefaultText = "";
            this.Password_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Password_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Password_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Password_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Password_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Password_TextBox.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Password_TextBox.ForeColor = System.Drawing.Color.Black;
            this.Password_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Password_TextBox.Location = new System.Drawing.Point(143, 144);
            this.Password_TextBox.Margin = new System.Windows.Forms.Padding(4);
            this.Password_TextBox.Name = "Password_TextBox";
            this.Password_TextBox.PasswordChar = '*';
            this.Password_TextBox.PlaceholderText = "";
            this.Password_TextBox.SelectedText = "";
            this.Password_TextBox.Size = new System.Drawing.Size(424, 35);
            this.Password_TextBox.TabIndex = 5;
            // 
            // Captcha_Label
            // 
            this.Captcha_Label.AutoSize = true;
            this.Captcha_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Captcha_Label.Location = new System.Drawing.Point(29, 200);
            this.Captcha_Label.Name = "Captcha_Label";
            this.Captcha_Label.Size = new System.Drawing.Size(93, 23);
            this.Captcha_Label.TabIndex = 6;
            this.Captcha_Label.Text = "Captcha";
            // 
            // Captcha_TextBox
            // 
            this.Captcha_TextBox.BorderRadius = 12;
            this.Captcha_TextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Captcha_TextBox.DefaultText = "";
            this.Captcha_TextBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.Captcha_TextBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.Captcha_TextBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Captcha_TextBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.Captcha_TextBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Captcha_TextBox.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Captcha_TextBox.ForeColor = System.Drawing.Color.Black;
            this.Captcha_TextBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.Captcha_TextBox.Location = new System.Drawing.Point(143, 194);
            this.Captcha_TextBox.Margin = new System.Windows.Forms.Padding(4);
            this.Captcha_TextBox.Name = "Captcha_TextBox";
            this.Captcha_TextBox.PlaceholderText = "";
            this.Captcha_TextBox.SelectedText = "";
            this.Captcha_TextBox.Size = new System.Drawing.Size(424, 35);
            this.Captcha_TextBox.TabIndex = 7;
            // 
            // OK_Btn
            // 
            this.OK_Btn.BorderRadius = 12;
            this.OK_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.OK_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.OK_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.OK_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.OK_Btn.FillColor = System.Drawing.Color.DeepPink;
            this.OK_Btn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OK_Btn.ForeColor = System.Drawing.Color.White;
            this.OK_Btn.Location = new System.Drawing.Point(143, 332);
            this.OK_Btn.Name = "OK_Btn";
            this.OK_Btn.Size = new System.Drawing.Size(203, 48);
            this.OK_Btn.TabIndex = 8;
            this.OK_Btn.Text = "ОК";
            this.OK_Btn.Click += new System.EventHandler(this.OK_Btn_Click);
            // 
            // Cancel_Btn
            // 
            this.Cancel_Btn.BorderRadius = 12;
            this.Cancel_Btn.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Cancel_Btn.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Cancel_Btn.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Cancel_Btn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Cancel_Btn.FillColor = System.Drawing.Color.DeepPink;
            this.Cancel_Btn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Cancel_Btn.ForeColor = System.Drawing.Color.White;
            this.Cancel_Btn.Location = new System.Drawing.Point(352, 332);
            this.Cancel_Btn.Name = "Cancel_Btn";
            this.Cancel_Btn.Size = new System.Drawing.Size(215, 48);
            this.Cancel_Btn.TabIndex = 9;
            this.Cancel_Btn.Text = "Cancel";
            this.Cancel_Btn.Click += new System.EventHandler(this.Cancel_Btn_Click);
            // 
            // Captcha_PictureBox
            // 
            this.Captcha_PictureBox.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Captcha_PictureBox.BorderRadius = 5;
            this.Captcha_PictureBox.ImageRotate = 0F;
            this.Captcha_PictureBox.Location = new System.Drawing.Point(143, 261);
            this.Captcha_PictureBox.Name = "Captcha_PictureBox";
            this.Captcha_PictureBox.Size = new System.Drawing.Size(424, 54);
            this.Captcha_PictureBox.TabIndex = 10;
            this.Captcha_PictureBox.TabStop = false;
            // 
            // Time_Label
            // 
            this.Time_Label.AutoSize = true;
            this.Time_Label.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Time_Label.Location = new System.Drawing.Point(143, 237);
            this.Time_Label.Name = "Time_Label";
            this.Time_Label.Size = new System.Drawing.Size(0, 17);
            this.Time_Label.TabIndex = 11;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // RegistrationForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(667, 393);
            this.Controls.Add(this.Time_Label);
            this.Controls.Add(this.Captcha_PictureBox);
            this.Controls.Add(this.Cancel_Btn);
            this.Controls.Add(this.OK_Btn);
            this.Controls.Add(this.Captcha_TextBox);
            this.Controls.Add(this.Captcha_Label);
            this.Controls.Add(this.Password_TextBox);
            this.Controls.Add(this.Email_TextBox);
            this.Controls.Add(this.Passwod_Label);
            this.Controls.Add(this.Email_Label);
            this.Controls.Add(this.OrgCompetition_Panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "RegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistrationForm";
            this.OrgCompetition_Panel.ResumeLayout(false);
            this.OrgCompetition_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Captcha_PictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel OrgCompetition_Panel;
        private System.Windows.Forms.Label OrgCompetition_Label;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private System.Windows.Forms.Label Email_Label;
        private System.Windows.Forms.Label Passwod_Label;
        private Guna.UI2.WinForms.Guna2TextBox Password_TextBox;
        private Guna.UI2.WinForms.Guna2TextBox Email_TextBox;
        private Guna.UI2.WinForms.Guna2Button Cancel_Btn;
        private Guna.UI2.WinForms.Guna2Button OK_Btn;
        private Guna.UI2.WinForms.Guna2TextBox Captcha_TextBox;
        private System.Windows.Forms.Label Captcha_Label;
        private Guna.UI2.WinForms.Guna2PictureBox Captcha_PictureBox;
        private System.Windows.Forms.Label Time_Label;
        private System.Windows.Forms.Timer timer1;
    }
}