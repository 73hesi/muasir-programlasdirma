using System;
using System.Drawing;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form6 : Form
    {
        private string dil = "AZ";
        private Label lblBasliq = null!;
        private readonly System.Collections.Generic.List<Label> kartBasliqlar = new();
        private readonly System.Collections.Generic.List<Label> kartMetnler = new();
        private readonly System.Collections.Generic.List<Label> kartTarixler = new();
        private Button btnBagla = null!;

        public Form6(string aktivDil = "AZ")
        {
            InitializeComponent();
            dil = aktivDil;
            DizaynQur();
        }

        private void DizaynQur()
        {
            this.Size = new Size(680, 525);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(245, 184, 122);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            Panel ustPanel = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(255, 128, 0) };
            lblBasliq = new Label
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            };
            ustPanel.Controls.Add(lblBasliq);
            this.Controls.Add(ustPanel);

            var kampaniyalar = KampaniyaMetnleriniAl();

            int y = 75;
            foreach (var k in kampaniyalar)
            {
                Panel kart = new Panel
                {
                    Location = new Point(20, y),
                    Size = new Size(625, 82),
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle
                };

                Label lblBas = new Label
                {
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(230, 95, 0),
                    Location = new Point(12, 8),
                    AutoSize = true
                };

                Label lblMetn = new Label
                {
                    Font = new Font("Segoe UI", 9.5f),
                    ForeColor = Color.Black,
                    Location = new Point(12, 33),
                    AutoSize = true
                };

                Label lblTarix = new Label
                {
                    Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    Location = new Point(12, 57),
                    AutoSize = true
                };

                kartBasliqlar.Add(lblBas);
                kartMetnler.Add(lblMetn);
                kartTarixler.Add(lblTarix);

                kart.Controls.Add(lblBas);
                kart.Controls.Add(lblMetn);
                kart.Controls.Add(lblTarix);
                this.Controls.Add(kart);

                y += 92;
            }

            btnBagla = new Button
            {
                BackColor = Color.FromArgb(255, 128, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(110, 32),
                Location = new Point(535, 445)
            };
            btnBagla.Click += (s, e) => this.Close();
            this.Controls.Add(btnBagla);

            DilDeyis(dil);
        }

        // Kampaniya mətnlərinin 4 dil variantı
        private (string Basliq, string Metn, string Tarix)[] KampaniyaMetnleriniAl()
        {
            if (dil == "ENG")
                return new[]
                {
                    ("20% OFF - Vitamin Complexes", "20% weekend discount on all seasonal vitamins and immune boosters!", "Expires: 31.12.2026"),
                    ("BUY 2, GET 1 FREE - Skin Care", "Buy 2 and get the 3rd free on Nivea, Bepanthen and Panthenol series.", "Expires: 25.12.2026"),
                    ("FREE DELIVERY - Orders 30 AZN+", "Free delivery within Baku and Khirdalan for all online orders over 30 AZN.", "Permanent offer"),
                    ("15% OFF - For Pensioners", "15% discount on all medicines every day from 09:00 to 13:00 with a pension card.", "Valid daily")
                };

            if (dil == "RU")
                return new[]
                {
                    ("СКИДКА 20% - Витаминные комплексы", "Скидка 20% на все сезонные витамины и иммуностимуляторы в выходные!", "Действует до: 31.12.2026"),
                    ("2+1 В ПОДАРОК - Уход за кожей", "При покупке 2 средств серии Nivea, Bepanthen и Panthenol — 3-е в подарок.", "Действует до: 25.12.2026"),
                    ("БЕСПЛАТНАЯ ДОСТАВКА - Заказы от 30 AZN", "Бесплатная доставка по Баку и Хырдалану при онлайн-заказе свыше 30 AZN.", "Постоянная акция"),
                    ("СКИДКА 15% - Для пенсионеров", "Скидка 15% на все лекарства ежедневно с 09:00 до 13:00 по пенсионной карте.", "Действует ежедневно")
                };

            if (dil == "DE")
                return new[]
                {
                    ("20% RABATT - Vitaminkomplexe", "20% Wochenendrabatt auf alle saisonalen Vitamine und Immunstärkungsmittel!", "Gültig bis: 31.12.2026"),
                    ("2 KAUFEN, 1 GRATIS - Hautpflege", "Beim Kauf von 2 Produkten der Serien Nivea, Bepanthen und Panthenol erhalten Sie das 3. gratis.", "Gültig bis: 25.12.2026"),
                    ("KOSTENLOSE LIEFERUNG - Ab 30 AZN", "Kostenlose Lieferung in Baku und Xırdalan für alle Online-Bestellungen über 30 AZN.", "Dauerangebot"),
                    ("15% RABATT - Für Rentner", "Täglich von 09:00 bis 13:00 Uhr 15% Rabatt auf alle Medikamente mit Rentnerausweis.", "Täglich gültig")
                };

            return new[]
            {
                ("20% ENDİRİM - Vitamin Kompleksləri", "Bütün mövsümi vitamin və immun gücləndiricilərə həftəsonu 20% endirim!", "Bitmə tarixi: 31.12.2026"),
                ("2 AL, 1 HƏDİYYƏ - Dəriyə Qulluq", "Nivea, Bepanthen və Panthenol seriyalı məhsullarda 2 alana 3-cüsü hədiyyə.", "Bitmə tarixi: 25.12.2026"),
                ("PULSUZ ÇATDIRILMA - 30 AZN+ Sifarişlər", "Bakı və Xırdalan daxilində 30 AZN-dən yuxarı bütün onlayn sifarişlərə çatdırılma pulsuzdur.", "Daimi kampaniya"),
                ("15% ENDİRİM - Təqaüdçülər üçün", "Hər gün saat 09:00 - 13:00 arası təqaüd kartı ilə bütün dərman vasitələrinə 15% güzəşt.", "Hər gün keçərlidir")
            };
        }

        // DİL DƏYİŞMƏ (açıq form üçün)
        public void DilDeyis(string yeniDil)
        {
            dil = yeniDil;

            this.Text = dil == "ENG" ? "Campaigns" : dil == "RU" ? "Акции" : dil == "DE" ? "Aktionen" : "Kampaniyalar";
            lblBasliq.Text = dil == "ENG" ? "Active Campaigns & Discounts" : dil == "RU" ? "Активные акции и скидки" : dil == "DE" ? "Aktive Aktionen & Rabatte" : "Aktiv Kampaniyalar və Endirimlər";

            var kampaniyalar = KampaniyaMetnleriniAl();
            for (int i = 0; i < kampaniyalar.Length && i < kartBasliqlar.Count; i++)
            {
                kartBasliqlar[i].Text = kampaniyalar[i].Basliq;
                kartMetnler[i].Text = kampaniyalar[i].Metn;
                kartTarixler[i].Text = kampaniyalar[i].Tarix;
            }

            btnBagla.Text = dil == "ENG" ? "Close" : dil == "RU" ? "Закрыть" : dil == "DE" ? "Schließen" : "Bağla";
        }
    }
}
