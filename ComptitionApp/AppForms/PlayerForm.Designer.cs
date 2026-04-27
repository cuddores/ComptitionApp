namespace ComptitionApp.AppForms
{
    partial class PlayerForm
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
            this.guna2BorderlessForm1 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.guna2BorderlessForm2 = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.Oranizer_Panel = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.Organizer_Label = new System.Windows.Forms.Label();
            this.ResultFlowLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.ReturnPlayerForm = new Guna.UI2.WinForms.Guna2Button();
            this.Oranizer_Panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2BorderlessForm1
            // 
            this.guna2BorderlessForm1.BorderRadius = 15;
            this.guna2BorderlessForm1.ContainerControl = this;
            this.guna2BorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm1.TransparentWhileDrag = true;
            // 
            // guna2BorderlessForm2
            // 
            this.guna2BorderlessForm2.BorderRadius = 15;
            this.guna2BorderlessForm2.ContainerControl = this;
            this.guna2BorderlessForm2.DockIndicatorTransparencyValue = 0.6D;
            this.guna2BorderlessForm2.TransparentWhileDrag = true;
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
            this.Oranizer_Panel.TabIndex = 15;
            // 
            // Organizer_Label
            // 
            this.Organizer_Label.AutoSize = true;
            this.Organizer_Label.BackColor = System.Drawing.Color.Transparent;
            this.Organizer_Label.Font = new System.Drawing.Font("Century Gothic", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Organizer_Label.ForeColor = System.Drawing.Color.White;
            this.Organizer_Label.Location = new System.Drawing.Point(542, 12);
            this.Organizer_Label.Name = "Organizer_Label";
            this.Organizer_Label.Size = new System.Drawing.Size(324, 44);
            this.Organizer_Label.TabIndex = 0;
            this.Organizer_Label.Text = "Окно участника";
            // 
            // ResultFlowLayout
            // 
            this.ResultFlowLayout.AutoScroll = true;
            this.ResultFlowLayout.Location = new System.Drawing.Point(17, 146);
            this.ResultFlowLayout.Name = "ResultFlowLayout";
            this.ResultFlowLayout.Size = new System.Drawing.Size(1375, 590);
            this.ResultFlowLayout.TabIndex = 16;
            // 
            // ReturnPlayerForm
            // 
            this.ReturnPlayerForm.BorderRadius = 12;
            this.ReturnPlayerForm.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.ReturnPlayerForm.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.ReturnPlayerForm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.ReturnPlayerForm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.ReturnPlayerForm.FillColor = System.Drawing.Color.DeepPink;
            this.ReturnPlayerForm.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ReturnPlayerForm.ForeColor = System.Drawing.Color.White;
            this.ReturnPlayerForm.Location = new System.Drawing.Point(1238, 98);
            this.ReturnPlayerForm.Name = "ReturnPlayerForm";
            this.ReturnPlayerForm.Size = new System.Drawing.Size(154, 39);
            this.ReturnPlayerForm.TabIndex = 17;
            this.ReturnPlayerForm.Text = "Назад";
            this.ReturnPlayerForm.Click += new System.EventHandler(this.ReturnPlayerForm_Click);
            // 
            // PlayerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1413, 780);
            this.Controls.Add(this.ReturnPlayerForm);
            this.Controls.Add(this.ResultFlowLayout);
            this.Controls.Add(this.Oranizer_Panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PlayerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PlayerForm";
            this.Load += new System.EventHandler(this.PlayerForm_Load);
            this.Oranizer_Panel.ResumeLayout(false);
            this.Oranizer_Panel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm1;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel Oranizer_Panel;
        private System.Windows.Forms.Label Organizer_Label;
        private Guna.UI2.WinForms.Guna2BorderlessForm guna2BorderlessForm2;
        private System.Windows.Forms.FlowLayoutPanel ResultFlowLayout;
        private Guna.UI2.WinForms.Guna2Button ReturnPlayerForm;
    }
}