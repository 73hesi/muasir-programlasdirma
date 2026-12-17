
using System;
using System.Drawing;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form2 : Form
    {
        private DataGridView dgvSebet = null!;
        private Label lblBasliq = null!;
        private Label lblUmumi = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
        private Button btnSifaris = null!;
        private Button btnBagla = null!;

        private string aktivDil = "AZ";

        public event Action<decimal>? UmumiMeblegDeyisdi;

        public Form2()
        {
            InitializeComponent();
            DizaynYarat();

            btnBagla.Click += (s, e) => this.Hide();

            btnSil.Click += BtnSil_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnSifaris.Click += BtnSifaris_Click;

            this.FormClosing += (s, e) =>
            {
                e.Cancel = true;
                this.Hide();
            };
        }

        private void DizaynYarat()
        {
            this.Text = "Alış-veriş səbəti";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10);

            lblBasliq = new Label();
            lblBasliq.Text = "🛒  Səbətim";
            lblBasliq.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblBasliq.ForeColor = Color.FromArgb(30, 45, 70);
            lblBasliq.Location = new Point(35, 25);
            lblBasliq.AutoSize = true;
            Controls.Add(lblBasliq);

            dgvSebet = new DataGridView();
            dgvSebet.Location = new Point(35, 95);
            dgvSebet.Size = new Size(810, 320);
            dgvSebet.BackgroundColor = Color.White;
            dgvSebet.BorderStyle = BorderStyle.None;
            dgvSebet.RowHeadersVisible = false;
            dgvSebet.AllowUserToAddRows = false;

            dgvSebet.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSebet.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSebet.MultiSelect = false;
            dgvSebet.EnableHeadersVisualStyles = false;

            dgvSebet.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(30, 45, 70);

            dgvSebet.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvSebet.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvSebet.ColumnHeadersHeight = 45;
            dgvSebet.RowTemplate.Height = 40;

            dgvSebet.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(220, 235, 230);

            dgvSebet.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvSebet.Columns.Add("Ad", "Məhsulun adı");
            dgvSebet.Columns.Add("Qiymet", "Qiymət (AZN)");
            dgvSebet.Columns.Add("Say", "Say");
            dgvSebet.Columns.Add("Mebleg", "Məbləğ (AZN)");

            Controls.Add(dgvSebet);

            lblUmumi = new Label();
            lblUmumi.Text = "Ümumi məbləğ: 0.00 AZN";
            lblUmumi.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblUmumi.ForeColor = Color.FromArgb(30, 45, 70);
            lblUmumi.Location = new Point(520, 435);
            lblUmumi.AutoSize = true;
            Controls.Add(lblUmumi);

            btnSil = YeniButton(
                "Məhsulu sil", 35, 490,
                Color.FromArgb(220, 70, 70));

            btnTemizle = YeniButton(
                "Səbəti təmizlə", 215, 490,
                Color.FromArgb(100, 110, 125));

            btnSifaris = YeniButton(
                "Sifarişi tamamla", 570, 490,
                Color.FromArgb(35, 160, 110));

            btnBagla = YeniButton(
                "Bağla", 750, 490,
                Color.FromArgb(30, 45, 70));

            Controls.Add(btnSil);
            Controls.Add(btnTemizle);
            Controls.Add(btnSifaris);
            Controls.Add(btnBagla);
        }

        private Button YeniButton(
            string metn, int x, int y, Color reng)
        {
            Button btn = new Button();

            btn.Text = metn;
            btn.Location = new Point(x, y);
            btn.Size = new Size(155, 45);
            btn.BackColor = reng;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            return btn;
        }

        // DİL DƏYİŞMƏ METODU
        public void DilDeyis(string dil)
        {
            aktivDil = dil;

            if (dil == "AZ")
            {
                this.Text = "Alış-veriş səbəti";
                lblBasliq.Text = "🛒  Səbətim";

                dgvSebet.Columns["Ad"].HeaderText = "Məhsulun adı";
                dgvSebet.Columns["Qiymet"].HeaderText = "Qiymət (AZN)";
                dgvSebet.Columns["Say"].HeaderText = "Say";
                dgvSebet.Columns["Mebleg"].HeaderText = "Məbləğ (AZN)";

                btnSil.Text = "Məhsulu sil";
                btnTemizle.Text = "Səbəti təmizlə";
                btnSifaris.Text = "Sifarişi tamamla";
                btnBagla.Text = "Bağla";
            }

            else if (dil == "ENG")
            {
                this.Text = "Shopping Cart";
                lblBasliq.Text = "🛒  My Cart";

                dgvSebet.Columns["Ad"].HeaderText = "Product Name";
                dgvSebet.Columns["Qiymet"].HeaderText = "Price (AZN)";
                dgvSebet.Columns["Say"].HeaderText = "Quantity";
                dgvSebet.Columns["Mebleg"].HeaderText = "Amount (AZN)";

                btnSil.Text = "Remove Product";
                btnTemizle.Text = "Clear Cart";
                btnSifaris.Text = "Complete Order";
                btnBagla.Text = "Close";
            }

            else if (dil == "RU")
            {
                this.Text = "Корзина покупок";
                lblBasliq.Text = "🛒  Моя корзина";

                dgvSebet.Columns["Ad"].HeaderText = "Название товара";
                dgvSebet.Columns["Qiymet"].HeaderText = "Цена (AZN)";
                dgvSebet.Columns["Say"].HeaderText = "Количество";
                dgvSebet.Columns["Mebleg"].HeaderText = "Сумма (AZN)";

                btnSil.Text = "Удалить товар";
                btnTemizle.Text = "Очистить корзину";
                btnSifaris.Text = "Оформить заказ";
                btnBagla.Text = "Закрыть";
            }

            else if (dil == "DE")
            {
                this.Text = "Warenkorb";
                lblBasliq.Text = "🛒  Mein Warenkorb";

                dgvSebet.Columns["Ad"].HeaderText = "Produktname";
                dgvSebet.Columns["Qiymet"].HeaderText = "Preis (AZN)";
                dgvSebet.Columns["Say"].HeaderText = "Menge";
                dgvSebet.Columns["Mebleg"].HeaderText = "Betrag (AZN)";

                btnSil.Text = "Produkt löschen";
                btnTemizle.Text = "Warenkorb leeren";
                btnSifaris.Text = "Bestellung abschließen";
                btnBagla.Text = "Schließen";
            }

            UmumiHesabla();
        }

        // MƏHSULU SİL
        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvSebet.SelectedRows.Count > 0)
            {
                dgvSebet.Rows.RemoveAt(
                    dgvSebet.SelectedRows[0].Index);

                UmumiHesabla();
            }
            else
            {
                string mesaj =
                    aktivDil == "ENG" ? "Select a product to remove!" :
                    aktivDil == "RU" ? "Выберите товар для удаления!" :
                    aktivDil == "DE" ? "Wählen Sie ein Produkt zum Löschen!" :
                    "Silmək üçün məhsul seç!";

                MessageBox.Show(mesaj);
            }
        }

        // SƏBƏTİ TƏMİZLƏ
        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            dgvSebet.Rows.Clear();
            UmumiHesabla();
        }

        // SİFARİŞİ TAMAMLA
        private void BtnSifaris_Click(object? sender, EventArgs e)
        {
            if (dgvSebet.Rows.Count == 0)
            {
                string mesaj =
                    aktivDil == "ENG" ? "Your cart is empty!" :
                    aktivDil == "RU" ? "Ваша корзина пуста!" :
                    aktivDil == "DE" ? "Ihr Warenkorb ist leer!" :
                    "Səbət boşdur!";

                MessageBox.Show(mesaj);
                return;
            }

            string bildiris =
                aktivDil == "ENG" ? "Your order has been completed successfully!" :
                aktivDil == "RU" ? "Ваш заказ успешно оформлен!" :
                aktivDil == "DE" ? "Ihre Bestellung wurde erfolgreich abgeschlossen!" :
                "Sifarişiniz uğurla tamamlandı!";

            string basliq =
                aktivDil == "ENG" ? "Order" :
                aktivDil == "RU" ? "Заказ" :
                aktivDil == "DE" ? "Bestellung" :
                "Sifariş";

            MessageBox.Show(
                bildiris,
                basliq,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            dgvSebet.Rows.Clear();
            UmumiHesabla();
        }

        // ÜMUMİ MƏBLƏĞİ HESABLA
        private void UmumiHesabla()
        {
            decimal umumi = 0;

            foreach (DataGridViewRow row in dgvSebet.Rows)
            {
                if (decimal.TryParse(
                    Convert.ToString(row.Cells["Mebleg"].Value),
                    out decimal mebleg))
                {
                    umumi += mebleg;
                }
            }

            string basliq =
                aktivDil == "ENG" ? "Total: " :
                aktivDil == "RU" ? "Итого: " :
                aktivDil == "DE" ? "Gesamtbetrag: " :
                "Ümumi məbləğ: ";

            lblUmumi.Text = basliq +
                umumi.ToString("0.00") + " AZN";

            UmumiMeblegDeyisdi?.Invoke(umumi);
        }

        // FORM1-DƏN MƏHSUL QƏBUL ET
        public void SebeteElaveEt(
            string ad, decimal qiymet, int say)
        {
            decimal mebleg = qiymet * say;

            dgvSebet.Rows.Add(
                ad,
                qiymet.ToString("0.00"),
                say,
                mebleg.ToString("0.00"));

            UmumiHesabla();
        }
    }
}
