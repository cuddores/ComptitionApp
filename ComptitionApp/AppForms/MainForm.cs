using ComptitionApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComptitionApp.AppForms
{
    public partial class OrganizerForm : Form
    {
        private User _currentUser;
        public OrganizerForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetGreeting();
            LoadUserPhoto();
        }
        private void SetGreeting()
        {
            string name = _currentUser.FullName;
            int hour = DateTime.Now.Hour;

            if (hour >= 9 && hour <= 11)
                GoodMorning_Label.Text = $"Доброе утро, {name}";
            else if (hour >= 12 && hour <= 18)
                GoodMorning_Label.Text = $"Добрый день, {name}";
            else
                GoodMorning_Label.Text = $"Добрый вечер, {name}";
        }
        private void LoadUserPhoto()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectPath = Directory.GetParent(baseDirectory).Parent.Parent.FullName;
            string imagePath = Path.Combine(projectPath, "Resources", _currentUser.Picture.Trim());

            if (File.Exists(imagePath))
            {
                guna2PictureBox1.Image = Image.FromFile(imagePath);

            }    
            
        }

        private void Competitin_Btn_Click(object sender, EventArgs e)
        {
            this.Close();
            PlayerForm playerForm = new PlayerForm();
            playerForm.ShowDialog();
        }
    }
}
