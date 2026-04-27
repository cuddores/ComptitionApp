using ComptitionApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComptitionApp.AppForms
{
    public partial class RegistrationForm : Form
    {
        private string currentCaptcha = ""; 
        private int loginAttempts = 0;   


        private User _user;
        public RegistrationForm()
        {
            InitializeComponent();
            _user = new User();
        }

        private void Cancel_Btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


        private void SignUp()
        {
            string email = Email_TextBox.Text.Trim();
            string password = Password_TextBox.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните все поля");
                return;
            }

            if (loginAttempts >= 1)
            {
                if (Captcha_TextBox.Text.ToUpper() != currentCaptcha.ToUpper())
                {
                    MessageBox.Show("Капча введена неверно!");
                    ShowCaptcha();
                    return;
                }
            }

            if (AuthenticateUser(email, password))
            {
                MessageBox.Show("Успешный вход!");
                MainForm menu = new MainForm();
                menu.Show();
                this.Hide();
            }
            else
            {
                loginAttempts++;
                MessageBox.Show("Неверные данные");

                if (loginAttempts == 1)
                {
                    ShowCaptcha();
                }
            }

            
        }
        private void ShowCaptcha()
        {
            // Показываем элементы капчи (если они скрыты)
            Captcha_PictureBox.Visible = true;
            Captcha_TextBox.Visible = true;

            // Вызываем ваш метод. Он вернет Bitmap и запишет текст в currentCaptcha
            Captcha_PictureBox.Image = MakeCaptcha.CreateImage(
                Captcha_PictureBox.Width,
                Captcha_PictureBox.Height,
                out currentCaptcha
            );
        }

        private bool AuthenticateUser(string email, string password)
        {
            try
            {
                using (var db = new CompetitionsModelDb())
                {

                    var user = db.User.FirstOrDefault(u => u.Email == email && u.Password == password && u.RoleId == 1);

                    return user != null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
                return false;
            }
        }

        private void OK_Btn_Click(object sender, EventArgs e)
        {
            SignUp();
        }
    }
}
