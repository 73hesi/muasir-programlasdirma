using System;
using System.Drawing;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form7 : Form
    {
        private string dil = "AZ";
        private Label lblBasliq = null!;
        private Label lblMelumat = null!;
        private Button btnBagla = null!;

        public Form7(string aktivDil = "AZ")
        {
            InitializeComponent();
            dil = aktivDil;
            DizaynQur();
        }

        private void DizaynQur()
        {
            this.Size = new Size(640, 470);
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

            Panel agPanel = new Panel
            {
                Location = new Point(20, 72),
                Size = new Size(585, 305),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblMelumat = new Label
            {
                Location = new Point(18, 18),
                Size = new Size(550, 270),
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.Black
            };

            agPanel.Controls.Add(lblMelumat);
            this.Controls.Add(agPanel);

            btnBagla = new Button
            {
                BackColor = Color.FromArgb(255, 128, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(120, 34),
                Location = new Point(485, 388)
            };
            btnBagla.Click += (s, e) => this.Close();
            this.Controls.Add(btnBagla);

            DilDeyis(dil);
        }

        // Sifariş qaydası mətninin 4 dil variantı
        private string MelumatMetni()
        {
            if (dil == "ENG")
                return "1. Product Selection:\n   Select the desired medicine on the main page and click \"Add to Cart\".\n\n" +
                       "2. Order Confirmation:\n   Open the cart icon in the top right corner, adjust quantities and confirm.\n\n" +
                       "3. Order by Phone (*7373):\n   Call *7373 24/7 to place an order via our operator.\n\n" +
                       "4. Delivery & Payment:\n   • Orders are delivered within 30-60 minutes.\n   • Pay by cash or card (POS) upon delivery.\n   • Prescription drugs require a valid doctor's prescription.";

            if (dil == "RU")
                return "1. Выбор товара:\n   Выберите нужное лекарство на главной странице и нажмите «В корзину».\n\n" +
                       "2. Подтверждение заказа:\n   Откройте корзину в правом верхнем углу, укажите количество и подтвердите.\n\n" +
                       "3. Заказ по телефону (*7373):\n   Звоните на короткий номер *7373 круглосуточно для заказа через оператора.\n\n" +
                       "4. Доставка и оплата:\n   • Доставка осуществляется в течение 30–60 минут.\n   • Оплата наличными или картой (POS) при получении.\n   • Рецептурные препараты отпускаются только по рецепту врача.";

            if (dil == "DE")
                return "1. Produktauswahl:\n   Wählen Sie das gewünschte Medikament aus und klicken Sie auf „In den Warenkorb“.\n\n" +
                       "2. Bestellbestätigung:\n   Öffnen Sie den Warenkorb oben rechts, passen Sie die Menge an und bestätigen Sie.\n\n" +
                       "3. Telefonische Bestellung (*7373):\n   Rufen Sie rund um die Uhr *7373 an, um über unseren Operator zu bestellen.\n\n" +
                       "4. Lieferung & Zahlung:\n   • Lieferung innerhalb von 30–60 Minuten.\n   • Bar- oder Kartenzahlung (POS) bei Lieferung.\n   • Verschreibungspflichtige Medikamente nur gegen ärztliches Rezept.";

            return "1. Məhsul seçimi:\n   Əsas səhifədən istədiyiniz dərman və ya tibbi vasitəni seçərək \"Səbətə\" düyməsinə klikləyin.\n\n" +
                   "2. Səbətin təsdiqlənməsi:\n   Yuxarı sağ küncdəki səbət ikonuna daxil olaraq məhsul sayını tənzimləyin və sifarişi təsdiqləyin.\n\n" +
                   "3. Telefonla sifariş (*7373):\n   Həftənin 7 günü, 24 saat *7373 qısa nömrəsinə zəng edərək operator vasitəsilə sifariş verə bilərsiniz.\n\n" +
                   "4. Çatdırılma və Ödəniş:\n   • Sifarişlər 30-60 dəqiqə ərzində ünvana çatdırılır.\n   • Ödənişi qapıda nağd və ya POS-terminal (kart) vasitəsilə edə bilərsiniz.\n   • Reseptlə satılan dərmanlar yalnız həkim resepti təqdim edildikdə təhvil verilir.";
        }

        // DİL DƏYİŞMƏ (açıq form üçün)
        public void DilDeyis(string yeniDil)
        {
            dil = yeniDil;

            this.Text = dil == "ENG" ? "Ordering Rules" : dil == "RU" ? "Правила заказа" : dil == "DE" ? "Bestellregeln" : "Sifariş qaydası";
            lblBasliq.Text = dil == "ENG" ? "How to Place an Order?" : dil == "RU" ? "Как оформить заказ?" : dil == "DE" ? "Wie bestellt man?" : "Necə Sifariş Vermək Olar?";
            lblMelumat.Text = MelumatMetni();
            btnBagla.Text = dil == "ENG" ? "Got it" : dil == "RU" ? "Понятно" : dil == "DE" ? "Verstanden" : "Aydındır";
        }
    }
}
