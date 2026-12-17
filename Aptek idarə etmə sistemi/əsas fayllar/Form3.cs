
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form3 : Form
    {
        TextBox txtAd, txtSoyad, txtEmail, txtSifre;
        Button btnQeydiyyat;
        Label basliq;
        private string dil;

        public Form3(string aktivDil = "AZ")
        {
            dil = aktivDil;
           

            this.Size = new Size(400, 430);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            basliq = new Label()
            {
                Font = new Font("Arial", 18, FontStyle.Bold),
                Location = new Point(90, 25),
                Size = new Size(250, 35)
            };

            txtAd = YeniTextBox(80);
            txtSoyad = YeniTextBox(130);
            txtEmail = YeniTextBox(180);
            txtSifre = YeniTextBox(230);
            txtSifre.UseSystemPasswordChar = true;

            btnQeydiyyat = new Button()
            {
                Location = new Point(85, 295),
                Size = new Size(210, 40),
                BackColor = Color.LightGreen
            };

            btnQeydiyyat.Click += Qeydiyyat_Click;

            Controls.Add(basliq);
            Controls.Add(txtAd);
            Controls.Add(txtSoyad);
            Controls.Add(txtEmail);
            Controls.Add(txtSifre);
            Controls.Add(btnQeydiyyat);

            DilDeyis(dil);
        }

        private TextBox YeniTextBox(int y)
        {
            return new TextBox()
            {
                Location = new Point(85, y),
                Size = new Size(210, 30),
                Font = new Font("Arial", 11)
            };
        }

        public void DilDeyis(string d)
        {
            dil = d;

            this.Text =
                d == "ENG" ? "Registration" :
                d == "RU" ? "Регистрация" :
                d == "DE" ? "Registrierung" : "Qeydiyyat";

            basliq.Text =
                d == "ENG" ? "REGISTRATION" :
                d == "RU" ? "РЕГИСТРАЦИЯ" :
                d == "DE" ? "REGISTRIERUNG" : "QEYDİYYAT";

            txtAd.PlaceholderText =
                d == "ENG" ? "Name" :
                d == "RU" ? "Имя" :
                d == "DE" ? "Vorname" : "Ad";

            txtSoyad.PlaceholderText =
                d == "ENG" ? "Surname" :
                d == "RU" ? "Фамилия" :
                d == "DE" ? "Nachname" : "Soyad";

            txtEmail.PlaceholderText = "E-mail";

            txtSifre.PlaceholderText =
                d == "ENG" ? "Password" :
                d == "RU" ? "Пароль" :
                d == "DE" ? "Passwort" : "Şifrə";

            btnQeydiyyat.Text =
                d == "ENG" ? "Register" :
                d == "RU" ? "Зарегистрироваться" :
                d == "DE" ? "Registrieren" : "Qeydiyyatdan keç";
        }

        private void Qeydiyyat_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show(
                    dil == "ENG" ? "Fill in all fields!" :
                    dil == "RU" ? "Заполните все поля!" :
                    dil == "DE" ? "Füllen Sie alle Felder aus!" :
                    "Bütün xanaları doldurun!");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show(
                    dil == "ENG" ? "Invalid email!" :
                    dil == "RU" ? "Неверный e-mail!" :
                    dil == "DE" ? "Ungültige E-Mail!" :
                    "E-mail düzgün deyil!");
                return;
            }

            if (txtSifre.Text.Length < 6)
            {
                MessageBox.Show(
                    dil == "ENG" ? "Password must contain at least 6 characters!" :
                    dil == "RU" ? "Пароль должен содержать минимум 6 символов!" :
                    dil == "DE" ? "Das Passwort muss mindestens 6 Zeichen enthalten!" :
                    "Şifrə ən azı 6 simvol olmalıdır!");
                return;
            }

            bool movcuddur = IstifadeciMelumatlari.Istifadeciler
                .Any(x => x.Email.Equals(
                    txtEmail.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (movcuddur)
            {
                MessageBox.Show(
                    dil == "ENG" ? "This email is already registered!" :
                    dil == "RU" ? "Этот e-mail уже зарегистрирован!" :
                    dil == "DE" ? "Diese E-Mail ist bereits registriert!" :
                    "Bu e-mail artıq qeydiyyatdan keçib!");
                return;
            }

            IstifadeciMelumatlari.Istifadeciler.Add(
                new Istifadeci
                {
                    Ad = txtAd.Text.Trim(),
                    Soyad = txtSoyad.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Sifre = txtSifre.Text
                });

            MessageBox.Show(
                dil == "ENG" ? "Registration completed successfully!" :
                dil == "RU" ? "Регистрация успешно завершена!" :
                dil == "DE" ? "Registrierung erfolgreich abgeschlossen!" :
                "Qeydiyyat uğurla tamamlandı!");

            Close();
        }
    }
}
