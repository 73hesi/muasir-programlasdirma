
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form4 : Form
    {
        TextBox txtEmail, txtSifre;
        Button btnDaxilOl;
        Label basliq;
        private string dil;

        public Form4(string aktivDil = "AZ")
        {
            dil = aktivDil;

            this.Size = new Size(400, 330);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            basliq = new Label()
            {
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(75, 25),
                Size = new Size(270, 35)
            };

            txtEmail = new TextBox()
            {
                Location = new Point(85, 100),
                Size = new Size(220, 30),
                Font = new Font("Arial", 11)
            };

            txtSifre = new TextBox()
            {
                Location = new Point(85, 150),
                Size = new Size(220, 30),
                Font = new Font("Arial", 11),
                UseSystemPasswordChar = true
            };

            btnDaxilOl = new Button()
            {
                Location = new Point(85, 210),
                Size = new Size(220, 40),
                BackColor = Color.LightGreen
            };

            btnDaxilOl.Click += DaxilOl_Click;

            Controls.Add(basliq);
            Controls.Add(txtEmail);
            Controls.Add(txtSifre);
            Controls.Add(btnDaxilOl);

            DilDeyis(dil);
        }

        public void DilDeyis(string d)
        {
            dil = d;

            this.Text =
                d == "ENG" ? "Log in" :
                d == "RU" ? "Вход" :
                d == "DE" ? "Anmelden" : "Daxil ol";

            basliq.Text =
                d == "ENG" ? "MY ACCOUNT" :
                d == "RU" ? "ЛИЧНЫЙ КАБИНЕТ" :
                d == "DE" ? "MEIN KONTO" : "ŞƏXSİ KABİNET";

            txtEmail.PlaceholderText =
                d == "ENG" ? "E-mail" :
                d == "RU" ? "Электронная почта" :
                d == "DE" ? "E-Mail" : "E-mail";

            txtSifre.PlaceholderText =
                d == "ENG" ? "Password" :
                d == "RU" ? "Пароль" :
                d == "DE" ? "Passwort" : "Şifrə";

            btnDaxilOl.Text =
                d == "ENG" ? "Log in" :
                d == "RU" ? "Войти" :
                d == "DE" ? "Anmelden" : "Daxil ol";
        }

        private void DaxilOl_Click(object? sender, EventArgs e)
        {
            var istifadeci = IstifadeciMelumatlari.Istifadeciler
                .FirstOrDefault(x =>
                    x.Email.Equals(
                        txtEmail.Text.Trim(),
                        StringComparison.OrdinalIgnoreCase)
                    && x.Sifre == txtSifre.Text);

            if (istifadeci != null)
            {
                MessageBox.Show(
                    (dil == "ENG" ? "Welcome, " :
                     dil == "RU" ? "Добро пожаловать, " :
                     dil == "DE" ? "Willkommen, " :
                     "Xoş gəlmisiniz, ") + istifadeci.Ad + "!",
                    dil == "ENG" ? "Successful login" :
                    dil == "RU" ? "Успешный вход" :
                    dil == "DE" ? "Erfolgreiche Anmeldung" :
                    "Uğurlu giriş");

                Close();
            }
            else
            {
                MessageBox.Show(
                    dil == "ENG" ? "Incorrect email or password!" :
                    dil == "RU" ? "Неверный e-mail или пароль!" :
                    dil == "DE" ? "Falsche E-Mail oder Passwort!" :
                    "E-mail və ya şifrə yanlışdır!");
            }
        }
    }
}
