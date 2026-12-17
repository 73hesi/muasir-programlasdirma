using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace aptek
{
    /// <summary>
    /// Qısa məhsul təsvirlərinin 4 dil variantı. Kataloqda təkrarlanmaması üçün ayrı saxlanılır.
    /// </summary>
    public static class Tesvirler
    {
        public static readonly (string AZ, string ENG, string RU, string DE) Agri =
            ("Ağrıkəsicilər", "Pain relief", "Обезболивающее", "Schmerzlinderung");
        public static readonly (string AZ, string ENG, string RU, string DE) BasAgrisi =
            ("Baş ağrısı və miqren", "Headache and migraine", "Головная боль и мигрень", "Kopfschmerzen und Migräne");
        public static readonly (string AZ, string ENG, string RU, string DE) Qizdirma =
            ("Ağrı və qızdırma", "Pain and fever", "Боль и лихорадка", "Schmerzen und Fieber");
        public static readonly (string AZ, string ENG, string RU, string DE) Spazm =
            ("Spazmolitik təsir", "Antispasmodic", "Спазмолитическое средство", "Krampflösend");
        public static readonly (string AZ, string ENG, string RU, string DE) Ilitihab =
            ("İltihab əleyhinə", "Anti-inflammatory", "Противовоспалительное", "Entzündungshemmend");
        public static readonly (string AZ, string ENG, string RU, string DE) Mide =
            ("Mədə və onikibarmaq bağırsaq", "Stomach and duodenum", "Желудок и двенадцатиперстная кишка", "Magen und Zwölffingerdarm");
        public static readonly (string AZ, string ENG, string RU, string DE) Hazim =
            ("Həzmi yaxşılaşdırır", "Improves digestion", "Улучшает пищеварение", "Fördert die Verdauung");
        public static readonly (string AZ, string ENG, string RU, string DE) Ishal =
            ("İshal əleyhinə", "Anti-diarrheal", "Противодиарейное", "Gegen Durchfall");
        public static readonly (string AZ, string ENG, string RU, string DE) Kope =
            ("Köp və meteorizm", "Bloating and flatulence", "Вздутие и метеоризм", "Blähungen");
        public static readonly (string AZ, string ENG, string RU, string DE) Nefes =
            ("Tənəffüs yolları", "Respiratory tract", "Дыхательные пути", "Atemwege");
        public static readonly (string AZ, string ENG, string RU, string DE) Oskurek =
            ("Öskürək əleyhinə", "Cough relief", "От кашля", "Hustenlinderung");
        public static readonly (string AZ, string ENG, string RU, string DE) Burun =
            ("Burun tıkanıklığı", "Nasal congestion", "Заложенность носа", "Verstopfte Nase");
        public static readonly (string AZ, string ENG, string RU, string DE) Bogaz =
            ("Boğaz ağrısı", "Sore throat", "Боль в горле", "Halsschmerzen");
        public static readonly (string AZ, string ENG, string RU, string DE) Yara =
            ("Yara və dəri baxımı", "Wound and skin care", "Уход за ранами и кожей", "Wund- und Hautpflege");
        public static readonly (string AZ, string ENG, string RU, string DE) Antibiotik =
            ("Bakterial infeksiyalar", "Bacterial infections", "Бактериальные инфекции", "Bakterielle Infektionen");
        public static readonly (string AZ, string ENG, string RU, string DE) Allergiya =
            ("Allergiya əleyhinə", "Anti-allergy", "Противоаллергическое", "Antiallergisch");
        public static readonly (string AZ, string ENG, string RU, string DE) Vitamin =
            ("Vitamin və mineral", "Vitamin and mineral", "Витамин и минерал", "Vitamin und Mineral");
        public static readonly (string AZ, string ENG, string RU, string DE) Probiyotik =
            ("Bağırsaq mikroflorası", "Gut microflora", "Микрофлора кишечника", "Darmflora");
    }

    /// <summary>
    /// Şəkli gömülü resurslardan (aptek.Images.*) oxuyur; yoxdursa mavi-oranj placeholder qaytarır.
    /// </summary>
    public static class MehsulSekilleri
    {
        private static readonly Dictionary<string, Image?> Cache =
            new Dictionary<string, Image?>(StringComparer.OrdinalIgnoreCase);

        public static Image? Yukle(string sekilAdi, string mehsulAdi)
        {
            if (string.IsNullOrWhiteSpace(sekilAdi)) return Placeholder(mehsulAdi);
            if (Cache.TryGetValue(sekilAdi, out var hazir)) return hazir;

            Image? sekil = null;
            try
            {
                using var stream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("aptek.Images." + sekilAdi);
                if (stream != null)
                    sekil = Image.FromStream(stream);
            }
            catch
            {
                sekil = null;
            }

            sekil ??= Placeholder(mehsulAdi);
            Cache[sekilAdi] = sekil;
            return sekil;
        }

        private static Image Placeholder(string ad)
        {
            var bmp = new Bitmap(200, 200);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 184, 122));
                using var font = new Font("Segoe UI", 13, FontStyle.Bold);
                using var brush = new SolidBrush(Color.FromArgb(170, 70, 0));
                var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                string qisa = string.IsNullOrWhiteSpace(ad) ? "?" :
                              ad.Length <= 2 ? ad : ad.Substring(0, 2);
                g.DrawString(qisa, font, brush, new RectangleF(0, 0, 200, 200), format);
            }
            return bmp;
        }
    }

    /// <summary>
    /// Bütün formaların istifadə etdiyi vahid məhsul modeli.
    /// </summary>
    public sealed class Mehsul
    {
        public string Ad { get; }
        public string Kateqoriya { get; }   // həmişə orijinal AZ açar (Tercume lüğəti üçün)
        public string Brend { get; }
        public decimal Qiymet { get; }
        public string SekilAdi { get; }
        public bool YuxariSira { get; }
        public (string AZ, string ENG, string RU, string DE) Tesvir { get; }

        // Endirim və reytinq məlumatları (kataloq tərəfindən doldurulur)
        public decimal KohnəQiymet { get; internal set; }
        public double Reytinq { get; internal set; } = 4.5;

        public int EndirimFaiz => KohnəQiymet > Qiymet
            ? (int)Math.Round((1m - Qiymet / KohnəQiymet) * 100m)
            : 0;
        public bool Endirimli => EndirimFaiz > 0;

        public string KohnəQiymetMetni =>
            KohnəQiymet.ToString("0.00", CultureInfo.InvariantCulture) + " AZN";

        public string ReytinqMetni
        {
            get
            {
                int tam = (int)Math.Floor(Reytinq);
                return new string('★', tam) + new string('☆', 5 - tam) +
                       " " + Reytinq.ToString("0.0", CultureInfo.InvariantCulture);
            }
        }

        public Mehsul(
            string ad, string kateqoriya, string brend, decimal qiymet,
            string sekilAdi, bool yuxariSira,
            (string AZ, string ENG, string RU, string DE) tesvir)
        {
            Ad = ad;
            Kateqoriya = kateqoriya;
            Brend = brend;
            Qiymet = qiymet;
            SekilAdi = sekilAdi;
            YuxariSira = yuxariSira;
            Tesvir = tesvir;
        }

        public string QiymetMetni =>
            Qiymet.ToString("0.00", CultureInfo.InvariantCulture) + " AZN";

        public string TesvirAl(string dil) => dil switch
        {
            "ENG" => Tesvir.ENG,
            "RU" => Tesvir.RU,
            "DE" => Tesvir.DE,
            _ => Tesvir.AZ
        };

        private Image? _sekil;
        public Image? Sekil => _sekil ??= MehsulSekilleri.Yukle(SekilAdi, Ad);
    }

    /// <summary>
    /// 40 məhsulluq vahid kataloq. Form1 karuselləri və Form8 filtri bundan istifadə edir.
    /// </summary>
    public static class MehsulKataloqu
    {
        static MehsulKataloqu()
        {
            // Hər 3-cü məhsula endirim, hamısına isə sabit reytinq veririk
            for (int i = 0; i < Tum.Count; i++)
            {
                var m = Tum[i];
                if (i % 3 == 0 && m.Qiymet >= 2m)
                    m.KohnəQiymet = Math.Round(m.Qiymet * (1.15m + (i % 4) * 0.05m), 2);

                m.Reytinq = Math.Round(3.6 + (i % 8) * 0.18, 1);
            }
        }

        public static readonly IReadOnlyList<Mehsul> Tum = new List<Mehsul>
        {
            // ---- Yuxarı sıra (ən çox satılanlar) ----
            new Mehsul("Nimesil", "Ağrıkəsicilər", "PharmaPlus", 0.80m, "01_nimesil", true, Tesvirler.Qizdirma),
            new Mehsul("Nurafen", "Baş ağrısı üçün vasitələr", "MediLine", 8.60m, "02_nurafen", true, Tesvirler.BasAgrisi),
            new Mehsul("Nivea man", "Üz və bədən üçün qulluq vasitələri", "VitaMed", 4.40m, "03_nivea_man", true, Tesvirler.Yara),
            new Mehsul("Ketonal", "Bel və boyun ağrıları üçün vasitələr", "VitaMed", 3.50m, "04_ketonal", true, Tesvirler.Ilitihab),
            new Mehsul("Paracetamol", "Baş ağrısı üçün vasitələr", "BioMed", 0.20m, "05_paracetamol", true, Tesvirler.Qizdirma),
            new Mehsul("Sekrazol", "Mədə xorası əleyhinə vasitələr", "NovaCare", 2.20m, "06_sekrazol", true, Tesvirler.Mide),
            new Mehsul("Aspirin Cardio", "Ağrıkəsicilər", "BioMed", 3.90m, "07_aspirin", true, Tesvirler.Agri),
            new Mehsul("Ibuprofen 400", "Baş ağrısı üçün vasitələr", "MediCore", 2.80m, "08_ibuprofen", true, Tesvirler.Ilitihab),
            new Mehsul("Voltaren Emulgel", "Əzələ və oynaq ağrıları üçün vasitələr", "PharmaPlus", 7.50m, "09_voltaren", true, Tesvirler.Ilitihab),
            new Mehsul("No-Spa", "Spazmolitik vasitələr", "MediCore", 4.10m, "10_nospa", true, Tesvirler.Spazm),
            new Mehsul("Spazmalgon", "Spazmolitik vasitələr", "PharmaPro", 3.20m, "11_spazmalgon", true, Tesvirler.Spazm),
            new Mehsul("Analgin", "Ağrıkəsicilər", "BioMed", 1.50m, "12_analgin", true, Tesvirler.Agri),
            new Mehsul("Citramon", "Baş ağrısı üçün vasitələr", "MediPoint", 1.80m, "13_citramon", true, Tesvirler.BasAgrisi),
            new Mehsul("Pentalgin", "Ağrıkəsicilər", "PharmaPro", 5.40m, "14_pentalgin", true, Tesvirler.Agri),
            new Mehsul("Nurofen Express", "Baş ağrısı üçün vasitələr", "MediLine", 6.90m, "15_nurofen", true, Tesvirler.BasAgrisi),
            new Mehsul("Panadol Extra", "Baş ağrısı üçün vasitələr", "BioMed", 4.70m, "16_panadol", true, Tesvirler.Qizdirma),

            // ---- Aşağı sıra (endirimlilər) ----
            new Mehsul("ACC 600 mq", "Tənəffüs sistemi xəstəlikləri", "PharmaPlus", 9.50m, "17_acc", false, Tesvirler.Nefes),
            new Mehsul("Tantum Verde sprey", "Boğaz ağrısı üçün vasitələr", "MediPoint", 12.00m, "18_tantum", false, Tesvirler.Bogaz),
            new Mehsul("Linex Forte", "İshal əleyhinə vasitələr", "NovaCare", 15.00m, "19_linex", false, Tesvirler.Probiyotik),
            new Mehsul("Enterogermina", "İshal əleyhinə vasitələr", "BioMed", 13.50m, "20_enterogermina", false, Tesvirler.Probiyotik),
            new Mehsul("Otrivin burun spreyi", "Burun tutulmasına qarşı vasitələr", "MediLine", 8.50m, "21_otrivin", false, Tesvirler.Burun),
            new Mehsul("Panthenol krem", "Yara baxımı üçün vasitələr", "PharmaZone", 7.00m, "22_panthenol", false, Tesvirler.Yara),
            new Mehsul("Nazol Advance", "Burun spreyləri və damcıları", "MediCore", 6.80m, "23_nazol", false, Tesvirler.Burun),
            new Mehsul("Lazolvan sirop", "Bəlğəmgətirici preparatlar", "NovaCare", 9.90m, "24_lazolvan", false, Tesvirler.Nefes),
            new Mehsul("Smecta", "İshal əleyhinə vasitələr", "MediPoint", 4.30m, "25_smecta", false, Tesvirler.Ishal),
            new Mehsul("Espumisan", "Köp əleyhinə vasitələr", "BioMed", 8.20m, "26_espumisan", false, Tesvirler.Kope),
            new Mehsul("Mezim Forte", "Həzm fermentləri", "NovaCare", 5.60m, "27_mezim", false, Tesvirler.Hazim),
            new Mehsul("Festal", "Həzm fermentləri", "MediCore", 7.40m, "28_festal", false, Tesvirler.Hazim),
            new Mehsul("Rinofluimucil", "Burun spreyləri və damcıları", "MediLine", 11.30m, "29_rinofluimucil", false, Tesvirler.Burun),
            new Mehsul("Sinecod", "Öskürək əleyhinə vasitələr", "PharmaPro", 10.50m, "30_sinecod", false, Tesvirler.Oskurek),
            new Mehsul("Bepanthen", "Yara baxımı üçün vasitələr", "VitaMed", 9.20m, "31_bepanthen", false, Tesvirler.Yara),
            new Mehsul("Hexoral sprey", "Boğaz ağrısı üçün vasitələr", "MediCore", 8.90m, "32_hexoral", false, Tesvirler.Bogaz),

            // ---- Yalnız kataloq filtrində görünən əlavə məhsullar ----
            new Mehsul("Amoxicillin", "Bakterial xəstəliklər əleyhinə vasitələr", "MediCore", 6.40m, "33_amoxicillin", false, Tesvirler.Antibiotik),
            new Mehsul("Azithromycin", "Bakterial xəstəliklər əleyhinə vasitələr", "PharmaPro", 8.70m, "34_azithromycin", false, Tesvirler.Antibiotik),
            new Mehsul("Ciprofloxacin", "Bakterial xəstəliklər əleyhinə vasitələr", "NovaCare", 5.90m, "35_ciprofloxacin", false, Tesvirler.Antibiotik),
            new Mehsul("Cetirizine", "Allergiya əleyhinə preparatlar", "BioMed", 3.80m, "36_cetirizine", false, Tesvirler.Allergiya),
            new Mehsul("Loratadine", "Allergiya əleyhinə preparatlar", "MediPoint", 2.90m, "37_loratadine", false, Tesvirler.Allergiya),
            new Mehsul("Vitamin C", "Virus infeksiyası əleyhinə vasitələr", "VitaMed", 4.50m, "38_vitamin_c", false, Tesvirler.Vitamin),
            new Mehsul("Vitamin D3", "D vitamini preparatları", "PharmaZone", 7.80m, "39_vitamin_d", false, Tesvirler.Vitamin),
            new Mehsul("Dəmir preparatı", "Dəmir preparatları", "NovaCare", 6.20m, "40_iron", false, Tesvirler.Vitamin)
        };

        public static IReadOnlyList<Mehsul> Yuxari =>
            Tum.Where(m => m.YuxariSira).ToList();

        public static IReadOnlyList<Mehsul> Asagi =>
            Tum.Where(m => !m.YuxariSira).ToList();

        public static IReadOnlyList<Mehsul> Filtrle(string acar)
        {
            if (string.IsNullOrWhiteSpace(acar)) return Tum;

            var tapilanlar = Tum.Where(m =>
                m.Kateqoriya.Equals(acar, StringComparison.OrdinalIgnoreCase) ||
                m.Brend.Equals(acar, StringComparison.OrdinalIgnoreCase)).ToList();

            return tapilanlar.Count > 0 ? tapilanlar : Tum.Take(5).ToList();
        }

        /// <summary>
        /// 40 məhsulun hamısında ad, brend, kateqoriya və 4-dilli təsvir üzrə axtarış.
        /// </summary>
        public static IReadOnlyList<Mehsul> Axtar(string metn)
        {
            if (string.IsNullOrWhiteSpace(metn)) return Tum;

            string q = metn.Trim();
            bool Var(string? s) => s != null && s.Contains(q, StringComparison.OrdinalIgnoreCase);

            return Tum.Where(m =>
                Var(m.Ad) || Var(m.Brend) || Var(m.Kateqoriya) ||
                Var(Tercume.T(m.Kateqoriya, "ENG")) ||
                Var(Tercume.T(m.Kateqoriya, "RU")) ||
                Var(Tercume.T(m.Kateqoriya, "DE")) ||
                Var(m.Tesvir.AZ) || Var(m.Tesvir.ENG) ||
                Var(m.Tesvir.RU) || Var(m.Tesvir.DE)).ToList();
        }

        public static Mehsul? AdTap(string ad) =>
            Tum.FirstOrDefault(m => m.Ad.Equals(ad, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Favori məhsullar. SekilAdi sabit açar kimi istifadə olunur.
    /// </summary>
    public static class Favoriler
    {
        private static readonly HashSet<string> Secilenler =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static event Action? Degisdi;

        public static bool Bu(Mehsul m) => Secilenler.Contains(m.SekilAdi);

        public static bool Degistir(Mehsul m)
        {
            bool indi = !Bu(m);
            if (indi) Secilenler.Add(m.SekilAdi);
            else Secilenler.Remove(m.SekilAdi);
            Degisdi?.Invoke();
            return indi;
        }

        public static IReadOnlyList<Mehsul> Hamisi =>
            MehsulKataloqu.Tum.Where(Bu).ToList();
    }

    /// <summary>
    /// Satış statistikası — səbətə əlavə edilən məhsullar sayılır, qrafik buna əsaslanır.
    /// </summary>
    public static class SatisStatistikasi
    {
        private static readonly Dictionary<string, int> Saylar =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public static void QeydEt(Mehsul m, int say = 1)
        {
            if (Saylar.TryGetValue(m.SekilAdi, out int hazir)) Saylar[m.SekilAdi] = hazir + say;
            else Saylar[m.SekilAdi] = say;
        }

        public static IReadOnlyList<(Mehsul Mehsul, int Say)> EnCoxSatilanlar(int limit = 8) =>
            MehsulKataloqu.Tum
                .Select(m => (Mehsul: m, Say: Saylar.TryGetValue(m.SekilAdi, out int s) ? s : 0))
                .Where(x => x.Say > 0)
                .OrderByDescending(x => x.Say)
                .Take(limit)
                .ToList();

        public static int UmumiSatish => Saylar.Values.Sum();

        public static void Sifirla() => Saylar.Clear();
    }
}
