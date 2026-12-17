using System;
using System.Collections.Generic;

namespace aptek
{
    /// <summary>
    /// Kataloq menyularının və Form8 başlıqlarının orijinal AZ adları üzrə tərcüməsi.
    /// Açar həmişə orijinal Azərbaycan mətnidir (ToolStripMenuItem.Tag-də saxlanılır).
    /// </summary>
    public static class Tercume
    {
        public static readonly Dictionary<string, (string ENG, string RU, string DE)> Kataloq =
            new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["İnfeksion və parazitar xəstəliklər"] = ("Infectious and parasitic diseases", "Инфекционные и паразитарные болезни", "Infektions- und Parasitenkrankheiten"),
            ["Bakterial xəstəliklər əleyhinə vasitələr"] = ("Antibacterial agents", "Антибактериальные средства", "Antibakterielle Mittel"),
            ["Cinsi yolla keçən infeksiyaların müalicə və profilaktikası üçün vasitələr"] = ("Agents for treatment and prevention of sexually transmitted infections", "Средства для лечения и профилактики инфекций, передаваемых половым путём", "Mittel zur Behandlung und Vorbeugung sexuell übertragbarer Infektionen"),
            ["Protozoy infeksiyası əleyhinə vasitələr"] = ("Antiprotozoal agents", "Противопротозойные средства", "Antiprotozoika"),
            ["Pedikulyoz zamanı istifadə olunan vasitələr"] = ("Products for lice treatment", "Средства при педикулёзе", "Mittel gegen Kopfläuse"),
            ["Qurd xəstəliklərində istifadə olunan (antihelmint) vasitələr"] = ("Anthelmintic agents", "Антигельминтные средства", "Anthelmintika"),
            ["Göbələk əleyhinə vasitələr"] = ("Antifungal agents", "Противогрибковые средства", "Antimykotika"),
            ["Virus infeksiyası əleyhinə vasitələr"] = ("Antiviral agents", "Противовирусные средства", "Antiviralmittel"),
            ["Qoturluq zamanı istifadə olunan vasitələr"] = ("Products for scabies", "Средства при чесотке", "Mittel gegen Krätze"),
            ["Allergiya əleyhinə preparatlar"] = ("Anti-allergy preparations", "Противоаллергические препараты", "Antiallergika"),

            ["Onkoloji xəstəliklər"] = ("Oncological diseases", "Онкологические заболевания", "Onkologische Erkrankungen"),
            ["Kimyaterapiya preparatları"] = ("Chemotherapy drugs", "Химиотерапевтические препараты", "Chemotherapeutika"),
            ["Hormonoterapiya preparatları"] = ("Hormone therapy drugs", "Гормональные препараты", "Hormontherapeutika"),
            ["İmmunoterapiya preparatları"] = ("Immunotherapy drugs", "Иммунотерапевтические препараты", "Immuntherapeutika"),
            ["Hədəfli terapiya preparatları"] = ("Targeted therapy drugs", "Таргетные препараты", "Zielgerichtete Therapeutika"),
            ["Antineoplastik preparatlar"] = ("Antineoplastic agents", "Противоопухолевые препараты", "Antineoplastika"),
            ["Şiş əleyhinə hormonal vasitələr"] = ("Antitumour hormonal agents", "Противоопухолевые гормональные средства", "Antitumorale Hormonmittel"),
            ["Onkoloji xəstələr üçün dəstəkləyici preparatlar"] = ("Supportive care products for cancer patients", "Поддерживающие препараты для онкологических больных", "Unterstützende Präparate für Krebspatienten"),
            ["Xərçəng müalicəsi zamanı istifadə olunan köməkçi vasitələr"] = ("Adjuvant products used during cancer treatment", "Вспомогательные средства при лечении рака", "Hilfsmittel während der Krebsbehandlung"),

            ["Sinir sistemi xəstəlikləri"] = ("Nervous system diseases", "Болезни нервной системы", "Erkrankungen des Nervensystems"),
            ["Baş ağrısı və miqren əleyhinə vasitələr"] = ("Headache and migraine remedies", "Средства от головной боли и мигрени", "Mittel gegen Kopfschmerzen und Migräne"),
            ["Epilepsiya əleyhinə preparatlar"] = ("Antiepileptic drugs", "Противоэпилептические препараты", "Antiepileptika"),
            ["Parkinson xəstəliyinin müalicəsi üçün vasitələr"] = ("Products for Parkinson's disease treatment", "Средства для лечения болезни Паркинсона", "Mittel zur Behandlung der Parkinson-Krankheit"),
            ["Sakitləşdirici vasitələr"] = ("Sedatives", "Успокоительные средства", "Beruhigungsmittel"),
            ["Antidepressant preparatlar"] = ("Antidepressants", "Антидепрессанты", "Antidepressiva"),
            ["Yuxu pozğunluqları üçün vasitələr"] = ("Sleep disorder remedies", "Средства при нарушениях сна", "Mittel bei Schlafstörungen"),
            ["Nevralgiya əleyhinə vasitələr"] = ("Neuralgia remedies", "Средства при невралгии", "Mittel bei Neuralgie"),
            ["Başgicəllənmə əleyhinə vasitələr"] = ("Vertigo remedies", "Средства при головокружении", "Mittel gegen Schwindel"),
            ["Sinir sistemi üçün vitaminlər"] = ("Vitamins for the nervous system", "Витамины для нервной системы", "Vitamine für das Nervensystem"),
            ["Yaddaş və diqqət pozğunluqları üçün preparatlar"] = ("Memory and concentration products", "Препараты при нарушениях памяти и внимания", "Präparate bei Gedächtnis- und Konzentrationsstörungen"),

            ["Həzm sistemi xəstəlikləri"] = ("Digestive system diseases", "Болезни органов пищеварения", "Erkrankungen des Verdauungssystems"),
            ["Mədə xorası əleyhinə vasitələr"] = ("Anti-ulcer agents", "Противоязвенные средства", "Antiulcerosa"),
            ["Reflüks əleyhinə vasitələr"] = ("Anti-reflux agents", "Антирефлюксные средства", "Antireflux-Mittel"),
            ["İshal əleyhinə vasitələr"] = ("Anti-diarrheal agents", "Противодиарейные средства", "Mittel gegen Durchfall"),
            ["Qəbizlik əleyhinə vasitələr"] = ("Laxatives", "Слабительные средства", "Abführmittel"),
            ["Həzm fermentləri"] = ("Digestive enzymes", "Пищеварительные ферменты", "Verdauungsenzyme"),
            ["Ürəkbulanma və qusma əleyhinə vasitələr"] = ("Anti-nausea and anti-vomiting agents", "Противорвотные средства", "Mittel gegen Übelkeit und Erbrechen"),
            ["Babasil əleyhinə vasitələr"] = ("Hemorrhoid remedies", "Средства при геморрое", "Hämorrhoiden-Mittel"),
            ["Köp əleyhinə vasitələr"] = ("Anti-bloating remedies", "Средства от вздутия", "Mittel gegen Blähungen"),

            ["Sidik-cinsiyyət sistemi xəstəlikləri"] = ("Genitourinary system diseases", "Заболевания мочеполовой системы", "Erkrankungen des Urogenitalsystems"),
            ["Sidik yolları infeksiyalarına qarşı vasitələr"] = ("Urinary tract infection remedies", "Средства при инфекциях мочевыводящих путей", "Mittel bei Harnwegsinfekten"),
            ["Böyrək xəstəlikləri üçün preparatlar"] = ("Kidney disease products", "Препараты при заболеваниях почек", "Präparate bei Nierenerkrankungen"),
            ["Sidik kisəsi xəstəlikləri üçün vasitələr"] = ("Bladder disease remedies", "Средства при заболеваниях мочевого пузыря", "Mittel bei Blasenerkrankungen"),
            ["Prostat vəzi xəstəlikləri üçün preparatlar"] = ("Prostate gland products", "Препараты при заболеваниях предстательной железы", "Präparate bei Prostataerkrankungen"),
            ["Sidikqovucu vasitələr"] = ("Diuretics", "Мочегонные средства", "Diuretika"),
            ["Böyrək daşlarına qarşı istifadə olunan vasitələr"] = ("Kidney stone remedies", "Средства при камнях в почках", "Mittel bei Nierensteinen"),
            ["Cinsi sağlamlıq üçün preparatlar"] = ("Sexual health products", "Препараты для сексуального здоровья", "Präparate für die sexuelle Gesundheit"),

            ["Hamiləlik"] = ("Pregnancy", "Беременность", "Schwangerschaft"),
            ["Hamiləlik vitaminləri"] = ("Pregnancy vitamins", "Витамины для беременных", "Vitamine für Schwangere"),
            ["Fol turşusu preparatları"] = ("Folic acid preparations", "Препараты фолиевой кислоты", "Folsäurepräparate"),
            ["Dəmir preparatları"] = ("Iron preparations", "Препараты железа", "Eisenpräparate"),
            ["Kalsium və D vitamini"] = ("Calcium and vitamin D", "Кальций и витамин D", "Calcium und Vitamin D"),
            ["Hamiləlik zamanı ürəkbulanma üçün vasitələr"] = ("Morning sickness remedies", "Средства от тошноты при беременности", "Mittel gegen Übelkeit in der Schwangerschaft"),
            ["Hamiləlikdə dəriyə qulluq vasitələri"] = ("Skin care products during pregnancy", "Средства по уходу за кожей при беременности", "Hautpflegemittel während der Schwangerschaft"),
            ["Ana və körpə üçün gigiyenik vasitələr"] = ("Hygiene products for mother and baby", "Гигиенические средства для матери и малыша", "Hygieneartikel für Mutter und Kind"),
            ["Süd artırıcı vasitələr"] = ("Milk supply boosters", "Средства для увеличения количества молока", "Mittel zur Steigerung der Milchmenge"),

            ["Cərrahiyyə"] = ("Surgery", "Хирургия", "Chirurgie"),
            ["Sarğı materialları"] = ("Dressing materials", "Перевязочные материалы", "Verbandmaterialien"),
            ["Tibbi plastırlar"] = ("Medical plasters", "Медицинские пластыри", "Medizinische Pflaster"),
            ["Steril bintlər və tənziflər"] = ("Sterile bandages and gauze", "Стерильные бинты и марля", "Sterile Verbände und Gaze"),
            ["Cərrahi əlcəklər"] = ("Surgical gloves", "Хирургические перчатки", "Chirurgische Handschuhe"),
            ["Antiseptik və dezinfeksiyaedici vasitələr"] = ("Antiseptic and disinfectant agents", "Антисептические и дезинфицирующие средства", "Antiseptika und Desinfektionsmittel"),
            ["Yara baxımı üçün vasitələr"] = ("Wound care products", "Средства для ухода за ранами", "Wundpflegemittel"),
            ["Tikiş materialları"] = ("Suture materials", "Шовный материал", "Nahtmaterialien"),
            ["Tibbi maskalar"] = ("Medical masks", "Медицинские маски", "Medizinische Masken"),
            ["Şprislər və iynələr"] = ("Syringes and needles", "Шприцы и иглы", "Spritzen und Nadeln"),

            ["Tənəffüs sistemi xəstəlikləri"] = ("Respiratory system diseases", "Болезни органов дыхания", "Erkrankungen der Atemwege"),
            ["Öskürək əleyhinə vasitələr"] = ("Cough remedies", "Средства от кашля", "Hustenmittel"),
            ["Bəlğəmgətirici preparatlar"] = ("Expectorants", "Отхаркивающие препараты", "Schleimlöser"),
            ["Bəlğəmi duruldan vasitələr"] = ("Mucolytics", "Муколитические средства", "Mukolytika"),
            ["Soyuqdəymə və qrip əleyhinə vasitələr"] = ("Cold and flu remedies", "Средства от простуды и гриппа", "Mittel gegen Erkältung und Grippe"),
            ["Burun tutulmasına qarşı vasitələr"] = ("Nasal congestion remedies", "Средства при заложенности носа", "Mittel bei verstopfter Nase"),
            ["Burun spreyləri və damcıları"] = ("Nasal sprays and drops", "Назальные спреи и капли", "Nasensprays und -tropfen"),
            ["Boğaz ağrısı üçün vasitələr"] = ("Sore throat remedies", "Средства при боли в горле", "Mittel bei Halsschmerzen"),
            ["Astma müalicəsində istifadə olunan preparatlar"] = ("Asthma medications", "Препараты для лечения астмы", "Präparate zur Asthmabehandlung"),

            ["Ağrıkəsicilər"] = ("Painkillers", "Обезболивающие", "Schmerzmittel"),
            ["Baş ağrısı üçün vasitələr"] = ("Headache remedies", "Средства от головной боли", "Mittel gegen Kopfschmerzen"),
            ["Diş ağrısı üçün vasitələr"] = ("Toothache remedies", "Средства при зубной боли", "Mittel bei Zahnschmerzen"),
            ["Əzələ və oynaq ağrıları üçün vasitələr"] = ("Muscle and joint pain remedies", "Средства при мышечных и суставных болях", "Mittel bei Muskel- und Gelenkschmerzen"),
            ["Bel və boyun ağrıları üçün vasitələr"] = ("Back and neck pain remedies", "Средства при болях в спине и шее", "Mittel bei Rücken- und Nackenschmerzen"),
            ["Miqren əleyhinə preparatlar"] = ("Migraine medications", "Препараты при мигрени", "Migränemittel"),
            ["İltihabəleyhinə preparatlar"] = ("Anti-inflammatory drugs", "Противовоспалительные препараты", "Entzündungshemmende Präparate"),
            ["Spazmolitik vasitələr"] = ("Antispasmodics", "Спазмолитики", "Krampflösende Mittel"),
            ["Oynaq revmatizmi zamanı istifadə olunan vasitələr"] = ("Joint rheumatism remedies", "Средства при суставном ревматизме", "Mittel bei Gelenkrheumatismus"),

            ["Gigiyenik vasitələr"] = ("Hygiene products", "Гигиенические средства", "Hygieneartikel"),
            ["Şəxsi gigiyena vasitələri"] = ("Personal hygiene products", "Средства личной гигиены", "Artikel für die persönliche Hygiene"),
            ["Diş pastaları və diş fırçaları"] = ("Toothpastes and toothbrushes", "Зубные пасты и щётки", "Zahnpasten und Zahnbürsten"),
            ["Ağız yaxalayıcıları"] = ("Mouthwashes", "Полоскания для рта", "Mundspülungen"),
            ["Şampunlar və saç baxım vasitələri"] = ("Shampoos and hair care products", "Шампуни и средства по уходу за волосами", "Shampoos und Haarpflegemittel"),
            ["Sabunlar və duş gelləri"] = ("Soaps and shower gels", "Мыло и гели для душа", "Seifen und Duschgels"),
            ["Dezodorantlar və antiperspirantlar"] = ("Deodorants and antiperspirants", "Деодеранты и антиперспиранты", "Deodorants und Antitranspirante"),
            ["Üz və bədən üçün qulluq vasitələri"] = ("Face and body care products", "Средства по уходу за лицом и телом", "Pflegemittel für Gesicht und Körper"),
            ["Qadın gigiyenası vasitələri"] = ("Women's hygiene products", "Средства женской гигиены", "Hygieneartikel für Frauen"),
            ["Uşaq gigiyenası vasitələri"] = ("Children's hygiene products", "Средства детской гигиены", "Hygieneartikel für Kinder"),

            ["Sümük-əzələ sisteminin xəstəlikləri"] = ("Musculoskeletal system diseases", "Заболевания костно-мышечной системы", "Erkrankungen des Bewegungsapparates"),
            ["Oynaq xəstəlikləri üçün preparatlar"] = ("Joint disease preparations", "Препараты при заболеваниях суставов", "Präparate bei Gelenkerkrankungen"),
            ["Revmatizm əleyhinə vasitələr"] = ("Rheumatism remedies", "Средства при ревматизме", "Mittel bei Rheuma"),
            ["Artrit və artroz üçün preparatlar"] = ("Arthritis and osteoarthritis preparations", "Препараты при артрите и артрозе", "Präparate bei Arthritis und Arthrose"),
            ["Osteoporoz əleyhinə vasitələr"] = ("Osteoporosis remedies", "Средства при остеопорозе", "Mittel bei Osteoporose"),
            ["Əzələ ağrıları üçün vasitələr"] = ("Muscle pain remedies", "Средства при мышечных болях", "Mittel bei Muskelschmerzen"),
            ["Sümük möhkəmləndirici preparatlar"] = ("Bone-strengthening preparations", "Препараты для укрепления костей", "Knochenstärkende Präparate"),
            ["Kalsium preparatları"] = ("Calcium preparations", "Кальциевые препараты", "Calciumpräparate"),
            ["D vitamini preparatları"] = ("Vitamin D preparations", "Препараты витамина D", "Vitamin-D-Präparate"),

            ["Qulaq xəstəlikləri"] = ("Ear diseases", "Болезни уха", "Ohrenerkrankungen"),
            ["Qulaq infeksiyalarına qarşı vasitələr"] = ("Ear infection remedies", "Средства при инфекциях уха", "Mittel bei Ohrinfektionen"),
            ["Qulaq ağrısı üçün damcılar"] = ("Earache drops", "Капли при боли в ухе", "Tropfen bei Ohrenschmerzen"),
            ["Qulaq iltihabına qarşı preparatlar"] = ("Ear inflammation preparations", "Препараты при воспалении уха", "Präparate bei Ohrenentzündung"),
            ["Qulaq kiri təmizləyici vasitələr"] = ("Earwax removal products", "Средства для удаления серы из ушей", "Mittel zur Ohrenreinigung"),
            ["Qulaq gigiyenası vasitələri"] = ("Ear hygiene products", "Средства гигиены уха", "Ohrhygieneartikel"),
            ["Qulaq göbələyi əleyhinə vasitələr"] = ("Antifungal ear products", "Противогрибковые средства для уха", "Antimykotische Ohrenmittel"),
            ["Qulaq qaşınmasına qarşı vasitələr"] = ("Ear itching remedies", "Средства при зуде в ушах", "Mittel bei Juckreiz im Ohr"),
            ["Eşitmə cihazları və aksesuarları"] = ("Hearing aids and accessories", "Слуховые аппараты и аксессуары", "Hörgeräte und Zubehör"),

            ["Travmalar, zəhərlənmələr və digər xarici təsirlər"] = ("Injuries, poisonings and other external factors", "Травмы, отравления и другие внешние воздействия", "Verletzungen, Vergiftungen und andere äußere Einflüsse"),
            ["Yanıqlar üçün vasitələr"] = ("Burn remedies", "Средства при ожогах", "Mittel bei Verbrennungen"),
            ["Kəsik və yaralanmalar üçün vasitələr"] = ("Cuts and injuries remedies", "Средства при порезах и травмах", "Mittel bei Schnittwunden und Verletzungen"),
            ["Əzilmə və göyərmələr üçün vasitələr"] = ("Bruises and contusions remedies", "Средства при ушибах и синяках", "Mittel bei Prellungen und Blutergüssen"),
            ["Burxulma və dartılma üçün vasitələr"] = ("Sprains and strains remedies", "Средства при растяжениях и вывихах", "Mittel bei Zerrungen und Verstauchungen"),
            ["Sınıqlar zamanı istifadə olunan vasitələr"] = ("Fracture support products", "Средства при переломах", "Mittel bei Frakturen"),
            ["Yara sağaldıcı kremlər və məlhəmlər"] = ("Wound healing creams and ointments", "Заживляющие кремы и мази", "Wundheilungscremes und -salben"),
            ["Zəhərlənmə zamanı istifadə olunan vasitələr"] = ("Poisoning remedies", "Средства при отравлениях", "Mittel bei Vergiftungen"),
            ["Həşərat sancmaları üçün vasitələr"] = ("Insect bite remedies", "Средства при укусах насекомых", "Mittel bei Insektenstichen"),
            ["İlan və digər heyvan dişləmələri üçün ilkin yardım vasitələri"] = ("First aid products for snake and animal bites", "Средства первой помощи при укусах змей и животных", "Erste-Hilfe-Mittel bei Schlangen- und Tierbissen")
        };

        /// <summary>
        /// Yeni UI elementlərinin (detay, axtarış, statistika, tema) 4-dilli mətnləri.
        /// </summary>
        public static readonly Dictionary<string, (string ENG, string RU, string DE)> UI =
            new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["Məhsul detayları"] = ("Product details", "Детали товара", "Produktdetails"),
            ["Səbətə at"] = ("Add to cart", "В корзину", "In den Warenkorb"),
            ["Favori"] = ("Favorite", "Избранное", "Favorit"),
            ["Favorilərim"] = ("My favorites", "Моё избранное", "Meine Favoriten"),
            ["Endirim"] = ("Discount", "Скидка", "Rabatt"),
            ["Reytinq"] = ("Rating", "Рейтинг", "Bewertung"),
            ["Köhnə qiymət"] = ("Old price", "Старая цена", "Alter Preis"),
            ["Təsvir"] = ("Description", "Описание", "Beschreibung"),
            ["Brend"] = ("Brand", "Бренд", "Marke"),
            ["Kateqoriya"] = ("Category", "Категория", "Kategorie"),
            ["Bağla"] = ("Close", "Закрыть", "Schließen"),
            ["Tam axtarış"] = ("Full search", "Полный поиск", "Vollsuche"),
            ["Axtarış nəticələri"] = ("Search results", "Результаты поиска", "Suchergebnisse"),
            ["Axtar..."] = ("Search...", "Поиск...", "Suchen..."),
            ["Nəticə yoxdur"] = ("No results found", "Ничего не найдено", "Keine Ergebnisse"),
            ["Statistika"] = ("Statistics", "Статистика", "Statistik"),
            ["Satış statistikası"] = ("Sales statistics", "Статистика продаж", "Verkaufsstatistik"),
            ["Satış sayı"] = ("Units sold", "Продано", "Verkauft"),
            ["Məhsul"] = ("Product", "Товар", "Produkt"),
            ["Tema"] = ("Theme", "Тема", "Thema"),
            ["Qaranlıq tema"] = ("Dark theme", "Тёмная тема", "Dunkles Thema"),
            ["İşıqlı tema"] = ("Light theme", "Светлая тема", "Helles Thema"),
            ["Səbətə əlavə edildi"] = ("Added to cart", "Добавлено в корзину", "Zum Warenkorb hinzugefügt"),
            ["Favoriyə əlavə edildi"] = ("Added to favorites", "Добавлено в избранное", "Zu Favoriten hinzugefügt"),
            ["Favoridən çıxarıldı"] = ("Removed from favorites", "Удалено из избранного", "Aus Favoriten entfernt"),
            ["Çek"] = ("Receipt", "Чек", "Quittung"),
            ["Çap et"] = ("Print", "Печать", "Drucken"),
            ["Ümumi"] = ("Total", "Итого", "Gesamt"),
            ["Tarix"] = ("Date", "Дата", "Datum"),
            ["Sifariş"] = ("Order", "Заказ", "Bestellung"),
            ["Məhsul sayı"] = ("Items", "Товаров", "Artikel"),
            ["Satış yoxdur"] = ("No sales yet", "Пока нет продаж", "Noch keine Verkäufe"),
            ["Hamısını göstər"] = ("Show all", "Показать все", "Alle anzeigen"),
            ["Şəkil"] = ("Photo", "Фото", "Foto")
        };

        /// <summary>
        /// UI mətnini seçilmiş dilə çevirir (açar həmişə orijinal AZ mətn).
        /// </summary>
        public static string U(string azMetn, string dil)
        {
            if (string.IsNullOrWhiteSpace(azMetn) || dil == "AZ") return azMetn;
            if (!UI.TryGetValue(azMetn.Trim(), out var t)) return azMetn;
            return dil == "ENG" ? t.ENG : dil == "RU" ? t.RU : dil == "DE" ? t.DE : azMetn;
        }

        /// <summary>
        /// Orijinal AZ adını seçilmiş dilə çevirir. Lüğətdə yoxdursa (məs. brend adları) ad dəyişməz qalır.
        /// </summary>
        public static string T(string azAd, string dil)
        {
            if (string.IsNullOrWhiteSpace(azAd) || dil == "AZ")
                return azAd;

            if (!Kataloq.TryGetValue(azAd.Trim(), out var t))
                return azAd;

            return dil == "ENG" ? t.ENG : dil == "RU" ? t.RU : dil == "DE" ? t.DE : azAd;
        }
    }
}
