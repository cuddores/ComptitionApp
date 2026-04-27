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
        private int attempts = 0;
        private bool isBlocked = false;
        private int remainingSeconds;
        private string currentCaptcha = "";

        private User _user;
        public RegistrationForm()
        {
            InitializeComponent();
            _user = new User();

            Captcha_PictureBox.Visible = false;
            Captcha_TextBox.Visible = false;
            Captcha_Label.Visible = false;

            Time_Label.Visible = false;
        }

        private void Cancel_Btn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SignIn()
        {
            if (isBlocked)
                return; // просто игнорируем нажатие

            string email = Email_TextBox.Text.Trim();
            string password = Password_TextBox.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите email и пароль");
                return;
            }

            // Проверка капчи со второй попытки
            if (attempts >= 1)
            {
                if (Captcha_TextBox.Text.Trim().ToUpper() != currentCaptcha.ToUpper())
                {
                    attempts++;
                    ShowCaptcha();

                    if (attempts >= 2)
                        BlockFor10Seconds();

                    return;
                }
            }

            // Проверяем пользователя
            var user = AuthenticateUser(email, password);

            if (user == null)
            {
                attempts++;

                if (attempts == 1)
                    ShowCaptcha();
                else if (attempts >= 2)
                    BlockFor10Seconds();

                return;
            }

            // Успех → открываем MainForm
            OrganizerForm main = new OrganizerForm(user);
            main.Show();
            this.Hide();

        }


        private void BlockFor10Seconds()
        {
            isBlocked = true;
            remainingSeconds = 10;

            Time_Label.Visible = true;
            Time_Label.Text = $"Повторите попытку через {remainingSeconds} сек.";

            OK_Btn.Enabled = false; // блокируем кнопку входа

            timer1.Start();
        }

        private void ShowCaptcha()
        {
            Captcha_PictureBox.Visible = true;
            Captcha_TextBox.Visible = true;
            Captcha_Label.Visible = true;

            Captcha_PictureBox.Image = MakeCaptcha.CreateImage(
                Captcha_PictureBox.Width,
                Captcha_PictureBox.Height,
                out currentCaptcha
            );
        }


        private User AuthenticateUser(string email, string password)
        {
            try
            {
                using (var db = new CompetitionModelDb())
                {
                    return db.User.FirstOrDefault(u =>
                        u.Email == email &&
                        u.Password == password
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе: " + ex.Message);
                return null;
            }
        }


        private void OK_Btn_Click(object sender, EventArgs e)
        {
            SignIn();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds > 0)
            {
                Time_Label.Text = $"Повторите попытку через {remainingSeconds} сек.";
            }
            else
            {
                timer1.Stop();
                isBlocked = false;

                Time_Label.Visible = false;
                Time_Label.Text = "";

                OK_Btn.Enabled = true;
            }
        }
    }
}
