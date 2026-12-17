using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace aptek
{
    public partial class Form1 : Form
    {
        private Form2 sebetForm = null!;
        private string aktivDil = "AZ";

        // Məhsul modeli və şəkillər artıq vahid MehsulKataloqu.cs-dadır
        // Yuxarı sıra (Ən çox satılanlar)
        private List<Mehsul> yuxariMehsullar = new List<Mehsul>();
        private int yuxariIndex = 0;

        // Aşağı sıra (Endirimli məhsullar)
        private List<Mehsul> asagiMehsullar = new List<Mehsul>();
        private int asagiIndex = 0;

        private const int GosterilenSay = 6;

        public Form1()
        {
            InitializeComponent();

            // Qeydiyyat və Daxil ol menyuları
            qeydiyyatdanKeçToolStripMenuItem.Click -= qeydiyyatdanKeçToolStripMenuItem_Click;
            qeydiyyatdanKeçToolStripMenuItem.Click += qeydiyyatdanKeçToolStripMenuItem_Click;

            // Daxil ol (Login) menyusu — əvvəllər Click hadisəsi bağlanmamışdı
            daxilOlToolStripMenuItem.Click -= daxilOlToolStripMenuItem_Click;
            daxilOlToolStripMenuItem.Click += daxilOlToolStripMenuItem_Click;

            // Yeni əlavə olunan menyular (Apteklər, Kampaniyalar, Sifariş qaydası)
            apteklərToolStripMenuItem.Click += apteklərToolStripMenuItem_Click;
            kampaniyalarToolStripMenuItem.Click += kampaniyalarToolStripMenuItem_Click;
            sifarişQaydasıToolStripMenuItem.Click += sifarişQaydasıToolStripMenuItem_Click;

            // Kataloq və Brendlər alt menyularının avtomatik bağlanması
            MenyuAltlariniBagla(kataloqToolStripMenuItem);
            MenyuAltlariniBagla(brendlərToolStripMenuItem);

            sebetForm = new Form2();

            sebetForm.UmumiMeblegDeyisdi += (mebleg) =>
            {
                button1.Text = mebleg.ToString("0.00") + " AZN";
            };

            // Səbətə əlavə et düymələri
            MehsulBagla(button2, label4, label5);
            MehsulBagla(button3, label7, label6);
            MehsulBagla(button4, label9, label8);
            MehsulBagla(button5, label11, label10);
            MehsulBagla(button6, label13, label12);
            MehsulBagla(button7, label15, label14);

            MehsulBagla(button9, label17, label16);
            MehsulBagla(button10, label19, label18);
            MehsulBagla(button11, label21, label20);
            MehsulBagla(button12, label23, label22);
            MehsulBagla(button13, label25, label24);
            MehsulBagla(button14, label27, label26);

            button1.Click += button1_Click;

            // Dil seçimi menyuları
            eNGToolStripMenuItem.Click += (s, e) => DilDeyis("ENG");
            rUToolStripMenuItem.Click += (s, e) => DilDeyis("RU");
            dOUTCHToolStripMenuItem.Click += (s, e) => DilDeyis("DE");
            aZToolStripMenuItem.Click += (s, e) => DilDeyis("AZ");

            DilDeyis("AZ");
        }

     
        private void Form1_Load(object sender, EventArgs e)
        {
            YuxariMehsullariYukle();
            AsagiMehsullariYukle();

            pictureBox12.Click += YuxariSaga_Click;
            pictureBox21.Click += YuxariSola_Click;
            pictureBox20.Click += AsagiSaga_Click;
            pictureBox22.Click += AsagiSola_Click;

            pictureBox12.Cursor = Cursors.Hand;
            pictureBox21.Cursor = Cursors.Hand;
            pictureBox20.Cursor = Cursors.Hand;
            pictureBox22.Cursor = Cursors.Hand;
        }

        //KATALOQ VƏ BREND ALT MENYULARI
        private void MenyuAltlariniBagla(ToolStripMenuItem anaMenyu)
        {
            foreach (ToolStripItem item in anaMenyu.DropDownItems)
            {
                if (item is ToolStripMenuItem altMenyu)
                {
                    if (altMenyu.HasDropDownItems)
                    {
                        MenyuAltlariniBagla(altMenyu);
                    }
                    else
                    {
                        altMenyu.Click += (s, e) =>
                        {
                            if (string.IsNullOrWhiteSpace(altMenyu.Text)) return;

                           
                            string orijinalAd = altMenyu.Tag?.ToString() ?? altMenyu.Text;
                            // Başlıq üçün həmişə orijinal AZ adı veririk ki, dil dəyişəndə tərcümə olunsun
                            using (Form8 filtrForm = new Form8(orijinalAd, sebetForm, aktivDil, orijinalAd))
                            {
                                filtrForm.ShowDialog(this);
                            }
                        };
                    }
                }
            }
        }

        //MƏHSUL SİYAHILARI
        private void YuxariMehsullariYukle()
        {
            yuxariMehsullar.Clear();
            yuxariMehsullar.AddRange(MehsulKataloqu.Yuxari);
        }

        private void AsagiMehsullariYukle()
        {
            asagiMehsullar.Clear();
            asagiMehsullar.AddRange(MehsulKataloqu.Asagi);
        }

        //YUXARI SIRA
        private void YuxariGoster()
        {
            var slots = new[]
            {
                (pictureBox6,  label4,  label5),
                (pictureBox7,  label7,  label6),
                (pictureBox8,  label9,  label8),
                (pictureBox11, label15, label14),
                (pictureBox10, label13, label12),
                (pictureBox9,  label11, label10)
            };

            for (int i = 0; i < GosterilenSay; i++)
            {
                int idx = (yuxariIndex + i) % yuxariMehsullar.Count;
                var m = yuxariMehsullar[idx];

                slots[i].Item1.Image = m.Sekil;
                slots[i].Item2.Text = m.Ad;
                slots[i].Item3.Text = m.QiymetMetni;
            }
        }

        private void YuxariSaga_Click(object? sender, EventArgs e)
        {
            if (yuxariMehsullar.Count == 0) return;

            yuxariIndex = (yuxariIndex + GosterilenSay) % yuxariMehsullar.Count;
            YuxariGoster();
        }

        private void YuxariSola_Click(object? sender, EventArgs e)
        {
            if (yuxariMehsullar.Count == 0) return;

            yuxariIndex = (yuxariIndex - GosterilenSay + yuxariMehsullar.Count) % yuxariMehsullar.Count;
            YuxariGoster();
        }

        //AŞAĞI SIRA
        private void AsagiGoster()
        {
            var slots = new[]
            {
                (pictureBox18, label27, label26),
                (pictureBox16, label23, label22),
                (pictureBox14, label19, label18),
                (pictureBox17, label25, label24),
                (pictureBox15, label21, label20),
                (pictureBox13, label17, label16)
            };

            for (int i = 0; i < GosterilenSay; i++)
            {
                int idx = (asagiIndex + i) % asagiMehsullar.Count;
                var m = asagiMehsullar[idx];

                slots[i].Item1.Image = m.Sekil;
                slots[i].Item2.Text = m.Ad;
                slots[i].Item3.Text = m.QiymetMetni;
            }
        }

        private void AsagiSaga_Click(object? sender, EventArgs e)
        {
            if (asagiMehsullar.Count == 0) return;

            asagiIndex = (asagiIndex + GosterilenSay) % asagiMehsullar.Count;
            AsagiGoster();
        }

        private void AsagiSola_Click(object? sender, EventArgs e)
        {
            if (asagiMehsullar.Count == 0) return;

            asagiIndex = (asagiIndex - GosterilenSay + asagiMehsullar.Count) % asagiMehsullar.Count;
            AsagiGoster();
        }

        //AXTARIŞ
        private void MehsulAxtar(string metn)
        {
            metn = metn.Trim().ToLower();

            if (string.IsNullOrEmpty(metn))
            {
                groupBox1.Visible = true;
                groupBox2.Visible = true;
                groupBox3.Visible = true;
                groupBox4.Visible = true;
                groupBox5.Visible = true;
                groupBox6.Visible = true;
                groupBox7.Visible = true;
                groupBox8.Visible = true;
                groupBox9.Visible = true;
                groupBox10.Visible = true;
                groupBox11.Visible = true;
                groupBox12.Visible = true;
                return;
            }

            groupBox1.Visible = label4.Text.ToLower().Contains(metn);
            groupBox2.Visible = label7.Text.ToLower().Contains(metn);
            groupBox3.Visible = label9.Text.ToLower().Contains(metn);
            groupBox4.Visible = label11.Text.ToLower().Contains(metn);
            groupBox5.Visible = label13.Text.ToLower().Contains(metn);
            groupBox6.Visible = label15.Text.ToLower().Contains(metn);
            groupBox7.Visible = label17.Text.ToLower().Contains(metn);
            groupBox8.Visible = label19.Text.ToLower().Contains(metn);
            groupBox9.Visible = label21.Text.ToLower().Contains(metn);
            groupBox10.Visible = label23.Text.ToLower().Contains(metn);
            groupBox11.Visible = label25.Text.ToLower().Contains(metn);
            groupBox12.Visible = label27.Text.ToLower().Contains(metn);
        }

        //SƏBƏTƏ ƏLAVƏ
        private void MehsulBagla(Button btn, Label adLabel, Label qiymetLabel)
        {
            btn.Click += (s, e) =>
            {
                string ad = adLabel.Text;

                string qiymetMetni = qiymetLabel.Text
                    .Replace("AZN", "")
                    .Trim()
                    .Replace(',', '.');

                if (decimal.TryParse(qiymetMetni, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal qiymet))
                {
                    sebetForm.SebeteElaveEt(ad, qiymet, 1);
                }
                else
                {
                    MessageBox.Show(
                        aktivDil == "ENG" ? "Invalid price!" :
                        aktivDil == "RU" ? "Неверная цена!" :
                        aktivDil == "DE" ? "Ungültiger Preis!" :
                        "Qiymət düzgün deyil!");
                }
            };
        }

        //DİL DƏYİŞMƏ
        private void DilDeyis(string dil)
        {
            aktivDil = dil;

            if (dil == "AZ")
            {
                kataloqToolStripMenuItem.Text = "Kataloq";
                apteklərToolStripMenuItem.Text = "Apteklər";
                kampaniyalarToolStripMenuItem.Text = "Kampaniyalar";
                brendlərToolStripMenuItem.Text = "Brendlər";
                sifarişQaydasıToolStripMenuItem.Text = "Sifariş qaydası";
                şəxsiKabinetToolStripMenuItem.Text = "Şəxsi kabinet";
                qeydiyyatdanKeçToolStripMenuItem.Text = "Qeydiyyatdan keç";
                daxilOlToolStripMenuItem.Text = "Daxil ol";
                çıxToolStripMenuItem.Text = "AZ";
                çıxToolStripMenuItem1.Text = "Fayl";
                çıxToolStripMenuItem2.Text = "Çıx";
                printToolStripMenuItem.Text = "Çap et";
                label3.Text = "Ən çox satılanlar";
                label28.Text = "Endirimli məhsullar";
                textBox1.PlaceholderText = "Axtar...";
                SebetDuymeYaz("Səbətə");
            }
            else if (dil == "ENG")
            {
                kataloqToolStripMenuItem.Text = "Catalog";
                apteklərToolStripMenuItem.Text = "Pharmacies";
                kampaniyalarToolStripMenuItem.Text = "Campaigns";
                brendlərToolStripMenuItem.Text = "Brands";
                sifarişQaydasıToolStripMenuItem.Text = "Ordering";
                şəxsiKabinetToolStripMenuItem.Text = "My Account";
                qeydiyyatdanKeçToolStripMenuItem.Text = "Register";
                daxilOlToolStripMenuItem.Text = "Log in";
                çıxToolStripMenuItem.Text = "ENG";
                çıxToolStripMenuItem1.Text = "File";
                çıxToolStripMenuItem2.Text = "Exit";
                printToolStripMenuItem.Text = "Print";
                label3.Text = "Best Sellers";
                label28.Text = "Discounted Products";
                textBox1.PlaceholderText = "Search...";
                SebetDuymeYaz("Add to Cart");
            }
            else if (dil == "RU")
            {
                kataloqToolStripMenuItem.Text = "Каталог";
                apteklərToolStripMenuItem.Text = "Аптеки";
                kampaniyalarToolStripMenuItem.Text = "Акции";
                brendlərToolStripMenuItem.Text = "Бренды";
                sifarişQaydasıToolStripMenuItem.Text = "Правила заказа";
                şəxsiKabinetToolStripMenuItem.Text = "Личный кабинет";
                qeydiyyatdanKeçToolStripMenuItem.Text = "Регистрация";
                daxilOlToolStripMenuItem.Text = "Войти";
                çıxToolStripMenuItem.Text = "RU";
                çıxToolStripMenuItem1.Text = "Файл";
                çıxToolStripMenuItem2.Text = "Выход";
                printToolStripMenuItem.Text = "Печать";
                label3.Text = "Лидеры продаж";
                label28.Text = "Товары со скидкой";
                textBox1.PlaceholderText = "Поиск...";
                SebetDuymeYaz("В корзину");
            }
            else if (dil == "DE")
            {
                kataloqToolStripMenuItem.Text = "Katalog";
                apteklərToolStripMenuItem.Text = "Apotheken";
                kampaniyalarToolStripMenuItem.Text = "Aktionen";
                brendlərToolStripMenuItem.Text = "Marken";
                sifarişQaydasıToolStripMenuItem.Text = "Bestellregeln";
                şəxsiKabinetToolStripMenuItem.Text = "Mein Konto";
                qeydiyyatdanKeçToolStripMenuItem.Text = "Registrieren";
                daxilOlToolStripMenuItem.Text = "Anmelden";
                çıxToolStripMenuItem.Text = "DE";
                çıxToolStripMenuItem1.Text = "Datei";
                çıxToolStripMenuItem2.Text = "Beenden";
                printToolStripMenuItem.Text = "Drucken";
                label3.Text = "Bestseller";
                label28.Text = "Angebote";
                textBox1.PlaceholderText = "Suchen...";
                SebetDuymeYaz("In den Warenkorb");
            }

            KataloqAltlariniTercumeEt(kataloqToolStripMenuItem, dil);
            KataloqAltlariniTercumeEt(brendlərToolStripMenuItem, dil);
            sebetForm.DilDeyis(dil);

            // Açıq qalan köməkçi formaların yazılarını da yenilə
            AcikFormalariYenile(dil);
        }

        // Açıq formalara yeni dili ötürür
        private void AcikFormalariYenile(string dil)
        {
            foreach (Form aciq in Application.OpenForms)
            {
                if (aciq is Form3 f3) f3.DilDeyis(dil);
                else if (aciq is Form4 f4) f4.DilDeyis(dil);
                else if (aciq is Form5 f5) f5.DilDeyis(dil);
                else if (aciq is Form6 f6) f6.DilDeyis(dil);
                else if (aciq is Form7 f7) f7.DilDeyis(dil);
                else if (aciq is Form8 f8) f8.DilDeyis(dil);
            }
        }

        // Kataloqun bütün alt menyularını (bütün səviyyələr) 4 dilə çevirir
        private void KataloqAltlariniTercumeEt(ToolStripMenuItem anaMenyu, string dil)
        {
            foreach (ToolStripItem item in anaMenyu.DropDownItems)
            {
                if (item is ToolStripMenuItem alt)
                {
                    if (alt.Tag == null && !string.IsNullOrWhiteSpace(alt.Text))
                        alt.Tag = alt.Text.Trim();

                    string azAd = (alt.Tag?.ToString() ?? alt.Text).Trim();
                    alt.Text = Tercume.T(azAd, dil);

                    if (alt.HasDropDownItems)
                        KataloqAltlariniTercumeEt(alt, dil);
                }
            }
        }

        private void SebetDuymeYaz(string metn)
        {
            button2.Text = metn;
            button3.Text = metn;
            button4.Text = metn;
            button5.Text = metn;
            button6.Text = metn;
            button7.Text = metn;
            button9.Text = metn;
            button10.Text = metn;
            button11.Text = metn;
            button12.Text = metn;
            button13.Text = metn;
            button14.Text = metn;
        }

        //SƏBƏTİ AÇ
        private void button1_Click(object? sender, EventArgs e)
        {
            if (!sebetForm.Visible)
                sebetForm.Show();
            sebetForm.BringToFront();
        }

        //QEYDİYYAT
        private void qeydiyyatdanKeçToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (Form3 qeydiyyat = new Form3(aktivDil))
            {
                qeydiyyat.ShowDialog(this);
            }
        }

        //DAXİL OL
        private void daxilOlToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (Form4 giris = new Form4(aktivDil))
            {
                giris.ShowDialog(this);
            }
        }

        //APTEKLƏR
        private void apteklərToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (Form5 apteklerForm = new Form5(aktivDil))
            {
                apteklerForm.ShowDialog(this);
            }
        }

        //KAMPANİYALAR
        private void kampaniyalarToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (Form6 kampaniyalarForm = new Form6(aktivDil))
            {
                kampaniyalarForm.ShowDialog(this);
            }
        }

        //SİFARİŞ QAYDASI
        private void sifarişQaydasıToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            using (Form7 sifarisForm = new Form7(aktivDil))
            {
                sifarisForm.ShowDialog(this);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            MehsulAxtar(textBox1.Text);
        }

        private void çıxToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show(
                aktivDil == "ENG" ? "Exit the application?" :
                aktivDil == "RU" ? "Выйти из приложения?" :
                aktivDil == "DE" ? "Anwendung beenden?" :
                "Tətbiqdən çıxılsınmı?",
                aktivDil == "ENG" ? "Notice" :
                aktivDil == "RU" ? "Уведомление" :
                aktivDil == "DE" ? "Hinweis" :
                "Bildiriş",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (d == DialogResult.Yes)
                Close();
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PrintDialog print = new PrintDialog();
            print.ShowDialog();
        }

        // Boş event handler-lar (designer-dən gələnlər üçün)
        private void çıxToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
    }
}