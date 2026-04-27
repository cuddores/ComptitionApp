namespace ComptitionApp.CustomUserControl
{
    partial class WinnerUserControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.Event_Label = new System.Windows.Forms.Label();
            this.PlayerName_Label = new System.Windows.Forms.Label();
            this.WinnerPlace_Label = new System.Windows.Forms.Label();
            this.PlaceNumber_Label = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BorderRadius = 15;
            this.guna2CustomGradientPanel1.Controls.Add(this.PlaceNumber_Label);
            this.guna2CustomGradientPanel1.Controls.Add(this.WinnerPlace_Label);
            this.guna2CustomGradientPanel1.Controls.Add(this.PlayerName_Label);
            this.guna2CustomGradientPanel1.Controls.Add(this.Event_Label);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.HotPink;
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.HotPink;
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.HotPink;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(666, 150);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // Event_Label
            // 
            this.Event_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Event_Label.Location = new System.Drawing.Point(127, 26);
            this.Event_Label.Name = "Event_Label";
            this.Event_Label.Size = new System.Drawing.Size(429, 52);
            this.Event_Label.TabIndex = 0;
            this.Event_Label.Text = "Мероприятие";
            // 
            // PlayerName_Label
            // 
            this.PlayerName_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PlayerName_Label.Location = new System.Drawing.Point(127, 81);
            this.PlayerName_Label.Name = "PlayerName_Label";
            this.PlayerName_Label.Size = new System.Drawing.Size(429, 54);
            this.PlayerName_Label.TabIndex = 1;
            this.PlayerName_Label.Text = "Участник";
            // 
            // WinnerPlace_Label
            // 
            this.WinnerPlace_Label.AutoSize = true;
            this.WinnerPlace_Label.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.WinnerPlace_Label.Location = new System.Drawing.Point(23, 96);
            this.WinnerPlace_Label.Name = "WinnerPlace_Label";
            this.WinnerPlace_Label.Size = new System.Drawing.Size(73, 23);
            this.WinnerPlace_Label.TabIndex = 2;
            this.WinnerPlace_Label.Text = "Место";
            // 
            // PlaceNumber_Label
            // 
            this.PlaceNumber_Label.AutoSize = true;
            this.PlaceNumber_Label.Font = new System.Drawing.Font("Century Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.PlaceNumber_Label.Location = new System.Drawing.Point(25, 17);
            this.PlaceNumber_Label.Name = "PlaceNumber_Label";
            this.PlaceNumber_Label.Size = new System.Drawing.Size(69, 77);
            this.PlaceNumber_Label.TabIndex = 3;
            this.PlaceNumber_Label.Text = "1";
            // 
            // WinnerUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "WinnerUserControl";
            this.Size = new System.Drawing.Size(666, 150);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private System.Windows.Forms.Label Event_Label;
        private System.Windows.Forms.Label PlayerName_Label;
        private System.Windows.Forms.Label PlaceNumber_Label;
        private System.Windows.Forms.Label WinnerPlace_Label;
    }
}
