using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form8 : Form
    {
        private string basliq;      // həmişə orijinal AZ adı
        private string axtarisAcari;
        private Form2 sebetForm;
        private string dil;
        private DataGridView dgv = null!;
        private Label lblKateqoriya = null!;
        private Button btnBagla = null!;

        // Məhsullar artıq vahid MehsulKataloqu.cs-dadır (40 məhsul, şəkil və 4-dilli təsvir ilə)
        public Form8(string secilenBasliq, Form2 sebet, string aktivDil = "AZ", string? orijinalAd = null)
        {
            InitializeComponent();
            basliq = secilenBasliq;
            axtarisAcari = string.IsNullOrWhiteSpace(orijinalAd) ? secilenBasliq : orijinalAd;
            sebetForm = sebet;
            dil = aktivDil;
            DizaynQur();
            MehsullariGoster();
        }

        private void DizaynQur()
        {
            this.Text = Tercume.T(basliq, dil);
            this.Size = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 184, 122);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel ustPanel = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(255, 128, 0) };
            string onSoz = dil == "ENG" ? "Category / Brand: " :
                           dil == "RU" ? "Категория / Бренд: " :
                           dil == "DE" ? "Kategorie / Marke: " :
                           "Kateqoriya / Brend: ";

            lblKateqoriya = new Label
            {
                Text = onSoz + Tercume.T(basliq, dil),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            ustPanel.Controls.Add(lblKateqoriya);
            this.Controls.Add(ustPanel);

            dgv = new DataGridView
            {
                Location = new Point(20, 72),
                Size = new Size(645, 280),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgv.RowTemplate.Height = 64;

            var imgCol = new DataGridViewImageColumn
            {
                Name = "Sekil",
                HeaderText = dil == "ENG" ? "Photo" : dil == "RU" ? "Фото" : dil == "DE" ? "Foto" : "Şəkil",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 70
            };
            dgv.Columns.Add(imgCol);

            dgv.Columns.Add("Ad", dil == "ENG" ? "Product Name" : dil == "RU" ? "Название" : dil == "DE" ? "Produktname" : "Məhsulun adı");
            dgv.Columns.Add("Kateqoriya", dil == "ENG" ? "Category" : dil == "RU" ? "Категория" : dil == "DE" ? "Kategorie" : "Kateqoriya");
            dgv.Columns.Add("Brend", dil == "ENG" ? "Brand" : dil == "RU" ? "Бренд" : dil == "DE" ? "Marke" : "Brend");
            dgv.Columns.Add("Qiymet", dil == "ENG" ? "Price (AZN)" : dil == "RU" ? "Цена (AZN)" : dil == "DE" ? "Preis (AZN)" : "Qiymət (AZN)");
            dgv.Columns.Add("Tesvir", dil == "ENG" ? "Description" : dil == "RU" ? "Описание" : dil == "DE" ? "Beschreibung" : "Təsvir");

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn
            {
                Name = "Sebet",
                HeaderText = dil == "ENG" ? "Action" : dil == "RU" ? "Действие" : dil == "DE" ? "Aktion" : "Əməliyyat",
                Text = dil == "ENG" ? "Add to Cart" : dil == "RU" ? "В корзину" : dil == "DE" ? "In den Warenkorb" : "Səbətə at",
                UseColumnTextForButtonValue = true
            };
            dgv.Columns.Add(btnCol);

            dgv.CellClick += Dgv_CellClick;
            this.Controls.Add(dgv);

            btnBagla = new Button
            {
                Text = dil == "ENG" ? "Close" : dil == "RU" ? "Закрыть" : dil == "DE" ? "Schließen" : "Bağla",
                BackColor = Color.FromArgb(255, 128, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(110, 34),
                Location = new Point(555, 365)
            };
            btnBagla.Click += (s, e) => this.Close();
            this.Controls.Add(btnBagla);
        }

        private void MehsullariGoster()
        {
            dgv.Rows.Clear();

            foreach (var m in MehsulKataloqu.Filtrle(axtarisAcari))
            {
                dgv.Rows.Add(
                    m.Sekil,
                    m.Ad,
                    Tercume.T(m.Kateqoriya, dil),
                    m.Brend,
                    m.Qiymet.ToString("0.00", CultureInfo.InvariantCulture),
                    m.TesvirAl(dil));
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Columns[e.ColumnIndex].Name == "Sebet")
            {
                string ad = dgv.Rows[e.RowIndex].Cells["Ad"].Value?.ToString() ?? "";
                string qiymetStr = dgv.Rows[e.RowIndex].Cells["Qiymet"].Value?.ToString() ?? "0";
                decimal.TryParse(qiymetStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal qiymet);

                sebetForm.SebeteElaveEt(ad, qiymet, 1);

                string mesaj = dil == "ENG" ? $"{ad} added to cart!" :
                               dil == "RU" ? $"{ad} добавлен в корзину!" :
                               dil == "DE" ? $"{ad} wurde zum Warenkorb hinzugefügt!" :
                               $"{ad} səbətə əlavə olundu!";

                string basliqMsg = dil == "ENG" ? "Info" : dil == "RU" ? "Информация" : dil == "DE" ? "Info" : "Məlumat";

                MessageBox.Show(mesaj, basliqMsg, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // DİL DƏYİŞMƏ (açıq form üçün)
        public void DilDeyis(string yeniDil)
        {
            dil = yeniDil;

            string onSoz = dil == "ENG" ? "Category / Brand: " :
                           dil == "RU" ? "Категория / Бренд: " :
                           dil == "DE" ? "Kategorie / Marke: " :
                           "Kateqoriya / Brend: ";
            lblKateqoriya.Text = onSoz + Tercume.T(basliq, dil);
            this.Text = Tercume.T(basliq, dil);

            dgv.Columns["Sekil"]!.HeaderText = dil == "ENG" ? "Photo" : dil == "RU" ? "Фото" : dil == "DE" ? "Foto" : "Şəkil";
            dgv.Columns["Ad"]!.HeaderText = dil == "ENG" ? "Product Name" : dil == "RU" ? "Название" : dil == "DE" ? "Produktname" : "Məhsulun adı";
            dgv.Columns["Kateqoriya"]!.HeaderText = dil == "ENG" ? "Category" : dil == "RU" ? "Категория" : dil == "DE" ? "Kategorie" : "Kateqoriya";
            dgv.Columns["Brend"]!.HeaderText = dil == "ENG" ? "Brand" : dil == "RU" ? "Бренд" : dil == "DE" ? "Marke" : "Brend";
            dgv.Columns["Qiymet"]!.HeaderText = dil == "ENG" ? "Price (AZN)" : dil == "RU" ? "Цена (AZN)" : dil == "DE" ? "Preis (AZN)" : "Qiymət (AZN)";
            dgv.Columns["Tesvir"]!.HeaderText = dil == "ENG" ? "Description" : dil == "RU" ? "Описание" : dil == "DE" ? "Beschreibung" : "Təsvir";

            var btnCol = (DataGridViewButtonColumn)dgv.Columns["Sebet"]!;
            btnCol.HeaderText = dil == "ENG" ? "Action" : dil == "RU" ? "Действие" : dil == "DE" ? "Aktion" : "Əməliyyat";
            btnCol.Text = dil == "ENG" ? "Add to Cart" : dil == "RU" ? "В корзину" : dil == "DE" ? "In den Warenkorb" : "Səbətə at";

            btnBagla.Text = dil == "ENG" ? "Close" : dil == "RU" ? "Закрыть" : dil == "DE" ? "Schließen" : "Bağla";

            // Kateqoriya və təsvirlər dilə görə dəyişdiyi üçün cədvəli yenilə
            MehsullariGoster();
        }
    }
}