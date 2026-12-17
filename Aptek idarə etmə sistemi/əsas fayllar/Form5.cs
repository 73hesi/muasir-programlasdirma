using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form5 : Form
    {
        private string dil;
        private TextBox txtAxtar = null!;
        private DataGridView dgvAptekler = null!;
        private Label lblBasliq = null!;
        private Label lblAxtar = null!;
        private Button btnBagla = null!;

        private List<(string Filial, string Unvan, string IsSaati, string Telefon)> aptekSiyahisi = new()
        {
            ("Hesi Sağaldar - Mərkəz", "Nəsimi r-nu, 28 May küç. 45", "08:00 - 23:00", "*7373 / (012) 440-10-10"),
            ("Hesi Sağaldar - Elmlər", "Yasamal r-nu, H.Cavid pr. 12", "24 saat (Növbətçi)", "*7373 / (012) 510-20-20"),
            ("Hesi Sağaldar - Gənclik", "Nərimanov r-nu, F.Xoyski pr. 88", "08:30 - 22:30", "*7373 / (012) 564-30-30"),
            ("Hesi Sağaldar - Xırdalan", "Abşeron r-nu, H.Əliyev pr. 167", "08:00 - 23:00", "*7373 / (012) 342-40-40"),
            ("Hesi Sağaldar - Əhmədli", "Xətai r-nu, M.Hadi küç. 63", "24 saat (Növbətçi)", "*7373 / (012) 374-50-50"),
            ("Hesi Sağaldar - Sumqayıt", "Sumqayıt ş., Sülh küç. 24", "08:00 - 22:00", "*7373 / (018) 655-60-60")
        };

        public Form5(string aktivDil = "AZ")
        {
            InitializeComponent();
            dil = aktivDil;
            DizaynQur();
            MelumatlariYukle("");
        }

        private void DizaynQur()
        {
            this.Text = dil == "ENG" ? "Pharmacies" : dil == "RU" ? "Аптеки" : dil == "DE" ? "Apotheken" : "Apteklər";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 184, 122);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel ustPanel = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(255, 128, 0) };
            lblBasliq = new Label
            {
                Text = dil == "ENG" ? "Our Pharmacy Branches" : dil == "RU" ? "Наши филиалы аптек" : dil == "DE" ? "Unsere Apothekenfilialen" : "Hesi Sağaldar - Aptek Filiallarımız",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            };
            ustPanel.Controls.Add(lblBasliq);
            this.Controls.Add(ustPanel);

            lblAxtar = new Label
            {
                Text = dil == "ENG" ? "Search address:" : dil == "RU" ? "Поиск по адресу:" : dil == "DE" ? "Adresse suchen:" : "Ünvan və ya filial axtar:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 72),
                AutoSize = true
            };
            this.Controls.Add(lblAxtar);

            txtAxtar = new TextBox
            {
                Location = new Point(200, 69),
                Width = 320,
                Font = new Font("Segoe UI", 10)
            };
            txtAxtar.TextChanged += (s, e) => MelumatlariYukle(txtAxtar.Text);
            this.Controls.Add(txtAxtar);

            dgvAptekler = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(705, 270),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvAptekler.Columns.Add("Filial", dil == "ENG" ? "Branch" : dil == "RU" ? "Филиал" : dil == "DE" ? "Filiale" : "Filial");
            dgvAptekler.Columns.Add("Unvan", dil == "ENG" ? "Address" : dil == "RU" ? "Адрес" : dil == "DE" ? "Adresse" : "Ünvan");
            dgvAptekler.Columns.Add("IsSaati", dil == "ENG" ? "Working Hours" : dil == "RU" ? "Часы работы" : dil == "DE" ? "Öffnungszeiten" : "İş saatı");
            dgvAptekler.Columns.Add("Telefon", dil == "ENG" ? "Phone" : dil == "RU" ? "Телефон" : dil == "DE" ? "Telefon" : "Əlaqə");
            this.Controls.Add(dgvAptekler);

            btnBagla = new Button
            {
                Text = dil == "ENG" ? "Close" : dil == "RU" ? "Закрыть" : dil == "DE" ? "Schließen" : "Bağla",
                BackColor = Color.FromArgb(255, 128, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(110, 34),
                Location = new Point(615, 392)
            };
            btnBagla.Click += (s, e) => this.Close();
            this.Controls.Add(btnBagla);
        }

        private void MelumatlariYukle(string filtr)
        {
            dgvAptekler.Rows.Clear();
            var netice = aptekSiyahisi.Where(a =>
                a.Filial.ToLower().Contains(filtr.ToLower()) ||
                a.Unvan.ToLower().Contains(filtr.ToLower()));

            foreach (var a in netice)
            {
                dgvAptekler.Rows.Add(a.Filial, a.Unvan, a.IsSaati, a.Telefon);
            }
        }
        private void Form5_Load(object sender, EventArgs e)
        {

        }

        // DİL DƏYİŞMƏ (açıq form üçün)
        public void DilDeyis(string yeniDil)
        {
            dil = yeniDil;

            this.Text = dil == "ENG" ? "Pharmacies" : dil == "RU" ? "Аптеки" : dil == "DE" ? "Apotheken" : "Apteklər";
            lblBasliq.Text = dil == "ENG" ? "Our Pharmacy Branches" : dil == "RU" ? "Наши филиалы аптек" : dil == "DE" ? "Unsere Apothekenfilialen" : "Hesi Sağaldar - Aptek Filiallarımız";
            lblAxtar.Text = dil == "ENG" ? "Search address:" : dil == "RU" ? "Поиск по адресу:" : dil == "DE" ? "Adresse suchen:" : "Ünvan və ya filial axtar:";

            dgvAptekler.Columns["Filial"]!.HeaderText = dil == "ENG" ? "Branch" : dil == "RU" ? "Филиал" : dil == "DE" ? "Filiale" : "Filial";
            dgvAptekler.Columns["Unvan"]!.HeaderText = dil == "ENG" ? "Address" : dil == "RU" ? "Адрес" : dil == "DE" ? "Adresse" : "Ünvan";
            dgvAptekler.Columns["IsSaati"]!.HeaderText = dil == "ENG" ? "Working Hours" : dil == "RU" ? "Часы работы" : dil == "DE" ? "Öffnungszeiten" : "İş saatı";
            dgvAptekler.Columns["Telefon"]!.HeaderText = dil == "ENG" ? "Phone" : dil == "RU" ? "Телефон" : dil == "DE" ? "Telefon" : "Əlaqə";

            btnBagla.Text = dil == "ENG" ? "Close" : dil == "RU" ? "Закрыть" : dil == "DE" ? "Schließen" : "Bağla";
        }
    }
}
