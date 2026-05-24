using Project3.DataStructures;
using Project3.Models;
using Project3.Services;

namespace Project3.UI;

/// <summary>
/// Renkli, menü tabanlı konsol arayüzü.
/// </summary>
public class ConsoleUI
{
    private readonly BalikYonetici _yonetici;
    private bool _kaydedilmemisDeğişiklik;

    public ConsoleUI(BalikYonetici yonetici)
    {
        _yonetici = yonetici;
    }

    // ════════════════════════════════════════
    //  ANA DÖNGÜ
    // ════════════════════════════════════════

    public void Calistir()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        while (true)
        {
            AnaMenuGoster();
            var secim = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine();
            switch (secim)
            {
                case "1":  TumBalikListele(); break;
                case "2":  BalikAra(); break;
                case "3":  BalikEkle(); break;
                case "4":  BalikSil(); break;
                case "5":  BalikGuncelle(); break;
                case "6":  HarfAraligiListele(); break;
                case "7":  PrefixArama(); break;
                case "8":  KelimeArama(); break;
                case "9":  IstatistikGoster(); break;
                case "10": DengeliAgacGoster(); break;
                case "11": DisaAktar(); break;
                case "12": DosyayaKaydet(); break;
                case "0":  Cikis(); return;
                default:
                    HataYaz("Geçersiz seçim! Lütfen menüden bir numara girin.");
                    break;
            }

            if (secim != "0")
            {
                Console.WriteLine();
                GriYaz("  [ Devam etmek için ENTER'a basın... ]");
                Console.ReadLine();
            }
        }
    }

    // ════════════════════════════════════════
    //  MENÜ
    // ════════════════════════════════════════

    private void AnaMenuGoster()
    {
        Console.Clear();
        RenkliYaz("╔══════════════════════════════════════════════════════════╗", ConsoleColor.Cyan);
        RenkliYaz("║     🐟  EGE DENİZİ BALIK YÖNETİM SİSTEMİ v2.0  🐟      ║", ConsoleColor.Cyan);
        RenkliYaz("╚══════════════════════════════════════════════════════════╝", ConsoleColor.Cyan);
        Console.WriteLine();

        MenuSatir("1", "Tüm Balıkları Listele");
        MenuSatir("2", "Balık Ara (Ada Göre)");
        MenuSatir("3", "Yeni Balık Ekle");
        MenuSatir("4", "Balık Sil");
        MenuSatir("5", "Balık Açıklamasını Güncelle");
        Console.WriteLine();
        MenuSatir("6", "Harf Aralığında Listele");
        MenuSatir("7", "Trie — Prefix ile Kelime Arama");
        MenuSatir("8", "Kelimeye Göre Balık Arama");
        Console.WriteLine();
        MenuSatir("9", "İstatistikler");
        MenuSatir("10", "Dengeli Ağaç Görünümü");
        MenuSatir("11", "Dışa Aktar (JSON / CSV)");
        MenuSatir("12", "Dosyaya Kaydet");
        Console.WriteLine();
        MenuSatir("0", "Çıkış");
        Console.WriteLine();

        if (_kaydedilmemisDeğişiklik)
            RenkliYaz("  ⚠  Kaydedilmemiş değişiklik var!", ConsoleColor.Yellow);

        Console.Write("  Seçiminiz: ");
    }

    private static void MenuSatir(string no, string aciklama)
    {
        Console.Write("  ");
        RenkliYaz($"[{no,2}]", ConsoleColor.Yellow);
        Console.WriteLine($"  {aciklama}");
    }

    // ════════════════════════════════════════
    //  1. TÜM BALIK LİSTELE
    // ════════════════════════════════════════

    private void TumBalikListele()
    {
        BashlikYaz("📋 TÜM BALIKLAR (AVL Ağacı — Alfabetik)");
        var baliklar = _yonetici.TumBaliklar().ToList();

        if (!baliklar.Any())
        {
            BilgiYaz("Kayıt bulunamadı.");
            return;
        }

        int i = 1;
        foreach (var balik in baliklar)
        {
            BalikKartıYaz(i++, balik, detay: false);
        }

        Console.WriteLine();
        BasariYaz($"  Toplam {baliklar.Count} balık listelendi.");
    }

    // ════════════════════════════════════════
    //  2. BALIK ARA
    // ════════════════════════════════════════

    private void BalikAra()
    {
        BashlikYaz("🔍 BALIK ARA");
        Console.Write("  Balık adını girin: ");
        var ad = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(ad)) { HataYaz("Ad boş olamaz."); return; }

        var balik = _yonetici.BalikBul(ad);
        if (balik is null)
        {
            HataYaz($"'{ad}' adında bir balık bulunamadı.");
            return;
        }

        BalikKartıYaz(1, balik, detay: true);
    }

    // ════════════════════════════════════════
    //  3. BALIK EKLE
    // ════════════════════════════════════════

    private void BalikEkle()
    {
        BashlikYaz("➕ YENİ BALIK EKLE");

        Console.Write("  Balık adı: ");
        var ad = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(ad)) { HataYaz("Ad boş olamaz."); return; }

        Console.Write("  Açıklama : ");
        var aciklama = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(aciklama)) { HataYaz("Açıklama boş olamaz."); return; }

        if (_yonetici.BalikEkle(ad, aciklama))
        {
            BasariYaz($"✔ '{ad}' başarıyla eklendi!");
            _kaydedilmemisDeğişiklik = true;
        }
        else
        {
            HataYaz($"'{ad}' adında balık zaten mevcut.");
        }
    }

    // ════════════════════════════════════════
    //  4. BALIK SİL
    // ════════════════════════════════════════

    private void BalikSil()
    {
        BashlikYaz("🗑  BALIK SİL");
        Console.Write("  Silinecek balığın adı: ");
        var ad = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(ad)) { HataYaz("Ad boş olamaz."); return; }

        Console.Write($"  '{ad}' silinsin mi? (E/H): ");
        var onay = Console.ReadLine()?.Trim().ToUpperInvariant();
        if (onay != "E") { BilgiYaz("Silme iptal edildi."); return; }

        if (_yonetici.BalikSil(ad))
        {
            BasariYaz($"✔ '{ad}' başarıyla silindi.");
            _kaydedilmemisDeğişiklik = true;
        }
        else
        {
            HataYaz($"'{ad}' bulunamadı.");
        }
    }

    // ════════════════════════════════════════
    //  5. GÜNCELLE
    // ════════════════════════════════════════

    private void BalikGuncelle()
    {
        BashlikYaz("✏  BALIK GÜNCELLE");
        Console.Write("  Güncellenecek balığın adı: ");
        var ad = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(ad)) { HataYaz("Ad boş olamaz."); return; }

        var balik = _yonetici.BalikBul(ad);
        if (balik is null) { HataYaz($"'{ad}' bulunamadı."); return; }

        BilgiYaz($"  Mevcut açıklama: {balik.OriginalAciklama}");
        Console.Write("  Yeni açıklama : ");
        var yeni = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(yeni)) { HataYaz("Açıklama boş olamaz."); return; }

        _yonetici.BalikGuncelle(ad, yeni);
        BasariYaz($"✔ '{ad}' güncellendi.");
        _kaydedilmemisDeğişiklik = true;
    }

    // ════════════════════════════════════════
    //  6. HARF ARALIĞI
    // ════════════════════════════════════════

    private void HarfAraligiListele()
    {
        BashlikYaz("🔤 HARF ARALIĞINDA LİSTELE");
        Console.Write("  Başlangıç harfi: ");
        var bas = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";
        Console.Write("  Bitiş harfi    : ");
        var bit = Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

        if (bas.Length == 0 || bit.Length == 0) { HataYaz("Harf boş olamaz."); return; }

        var sonuc = _yonetici.HarfAraligindaListele(bas[0], bit[0]);
        if (!sonuc.Any())
        {
            BilgiYaz($"  '{bas}' ile '{bit}' arasında balık bulunamadı.");
            return;
        }

        Console.WriteLine($"  '{bas}' — '{bit}' arasındaki balıklar ({sonuc.Count} adet):");
        Console.WriteLine();
        int i = 1;
        foreach (var b in sonuc)
            BalikKartıYaz(i++, b, detay: false);
    }

    // ════════════════════════════════════════
    //  7. TRİE PREFIX ARAMA
    // ════════════════════════════════════════

    private void PrefixArama()
    {
        BashlikYaz("🌳 TRİE — PREFIX ARAMASI");
        Console.Write("  Kelime prefix'i girin (ör: 'de', 'le'): ");
        var prefix = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(prefix)) { HataYaz("Prefix boş olamaz."); return; }

        var sonuclar = _yonetici.PrefixAra(prefix);
        if (!sonuclar.Any())
        {
            BilgiYaz($"  '{prefix}' prefix'i ile başlayan kelime bulunamadı.");
            return;
        }

        Console.WriteLine();
        RenkliYaz($"  '{prefix}' ile başlayan {sonuclar.Count} kelime:", ConsoleColor.Cyan);
        Console.WriteLine();
        foreach (var (kelime, balikAdlari) in sonuclar.OrderBy(r => r.Kelime))
        {
            Console.Write("  ");
            RenkliYaz($"  {kelime,-20}", ConsoleColor.Green);
            Console.WriteLine($"  → [{string.Join(", ", balikAdlari)}]");
        }
    }

    // ════════════════════════════════════════
    //  8. KELİME ARAMASIYLA BALIK
    // ════════════════════════════════════════

    private void KelimeArama()
    {
        BashlikYaz("🔎 KELİMEYE GÖRE BALIK ARA");
        Console.Write("  Aranacak kelime: ");
        var kelime = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(kelime)) { HataYaz("Kelime boş olamaz."); return; }

        var baliklar = _yonetici.KelimeyeGoreBaliklar(kelime);
        if (!baliklar.Any())
        {
            BilgiYaz($"  '{kelime}' kelimesi hiçbir balık açıklamasında bulunamadı.");
            return;
        }

        BasariYaz($"  '{kelime}' kelimesini içeren balıklar ({baliklar.Count} adet):");
        Console.WriteLine();
        foreach (var ad in baliklar)
            Console.WriteLine($"    🐟 {ad}");
    }

    // ════════════════════════════════════════
    //  9. İSTATİSTİKLER
    // ════════════════════════════════════════

    private void IstatistikGoster()
    {
        BashlikYaz("📊 İSTATİSTİKLER");
        var ist = _yonetici.GetIstatistik();

        if (ist.ToplamBalikSayisi == 0)
        {
            BilgiYaz("Gösterilecek veri yok.");
            return;
        }

        RenkliYaz("  ┌─ Ana AVL Ağacı ─────────────────────────────┐", ConsoleColor.Cyan);
        IstSatir("Toplam Balık",          $"{ist.ToplamBalikSayisi}");
        IstSatir("AVL Ağaç Derinliği",    $"{ist.AnaBSTDerinligi}");
        IstSatir("Dengeli mi?",           ist.AnaBSTDengeli ? "✔ Evet (AVL garantisi)" : "✘ Hayır");
        IstSatir("İdeal Min Derinlik",    $"{ist.IdealDengeTahminiDerinligi:F0}  (⌈log₂(n+1)⌉)");
        RenkliYaz("  ├─ Kelime Ağaçları ───────────────────────────┤", ConsoleColor.Cyan);
        IstSatir("Ort. Kelime Sayısı",    $"{ist.OrtalamaKelimeSayisi:F1}");
        IstSatir("Max Kelime Sayısı",     $"{ist.MaxKelimeSayisi}  ({ist.EnCokKelimeli})");
        IstSatir("Min Kelime Sayısı",     $"{ist.MinKelimeSayisi}  ({ist.EnAzKelimeli})");
        IstSatir("Ort. Ağaç Derinliği",  $"{ist.OrtalamaKelimeAgaciDerinligi:F1}");
        IstSatir("Max Ağaç Derinliği",   $"{ist.MaxKelimeAgaciDerinligi}");
        RenkliYaz("  └─────────────────────────────────────────────┘", ConsoleColor.Cyan);
    }

    private static void IstSatir(string etiket, string deger)
    {
        Console.Write($"  │  {etiket,-28}: ");
        RenkliYaz($"{deger}", ConsoleColor.White);
        Console.WriteLine();
    }

    // ════════════════════════════════════════
    //  10. DENGELİ AĞAÇ
    // ════════════════════════════════════════

    private void DengeliAgacGoster()
    {
        BashlikYaz("⚖  DENGELİ AĞAÇ (BST.BuildBalanced)");

        var dengeliAgac = _yonetici.DengeliAgacOlustur();
        BilgiYaz($"  Yeni dengeli BST derinliği : {dengeliAgac.GetHeight()}");
        BilgiYaz($"  Düğüm sayısı              : {dengeliAgac.GetNodeCount()}");
        BilgiYaz($"  Dengeli mi?               : {(dengeliAgac.IsBalanced() ? "✔ Evet" : "✘ Hayır")}");
        Console.WriteLine();
        BilgiYaz("  Sıralı balık listesi (in-order):");
        int i = 1;
        foreach (var balik in dengeliAgac)
            Console.WriteLine($"    {i++,3}. {balik.BalikAdi}");
    }

    // ════════════════════════════════════════
    //  11. DIŞA AKTAR
    // ════════════════════════════════════════

    private void DisaAktar()
    {
        BashlikYaz("💾 DIŞA AKTAR");
        Console.WriteLine("  Hangi format?");
        MenuSatir("1", "JSON");
        MenuSatir("2", "CSV");
        MenuSatir("3", "Her ikisi");
        Console.Write("  Seçim: ");
        var sec = Console.ReadLine()?.Trim() ?? "";

        if (sec is "1" or "3") JsonAktar();
        if (sec is "2" or "3") CsvAktar();
        if (sec is not ("1" or "2" or "3")) HataYaz("Geçersiz seçim.");
    }

    private void JsonAktar()
    {
        string yol = "baliklar_export.json";
        _yonetici.JsonKaydet(yol);
        BasariYaz($"  ✔ JSON kaydedildi: {Path.GetFullPath(yol)}");
    }

    private void CsvAktar()
    {
        string yol = "baliklar_export.csv";
        _yonetici.CsvKaydet(yol);
        BasariYaz($"  ✔ CSV kaydedildi : {Path.GetFullPath(yol)}");
    }

    // ════════════════════════════════════════
    //  12. DOSYAYA KAYDET
    // ════════════════════════════════════════

    private void DosyayaKaydet()
    {
        _yonetici.DosyayaKaydet();
        _kaydedilmemisDeğişiklik = false;
        BasariYaz($"  ✔ Veriler '{_yonetici.DosyaYolu}' dosyasına kaydedildi.");
    }

    // ════════════════════════════════════════
    //  ÇIKIŞ
    // ════════════════════════════════════════

    private void Cikis()
    {
        if (_kaydedilmemisDeğişiklik)
        {
            Console.WriteLine();
            RenkliYaz("  ⚠  Kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz? (E/H): ",
                ConsoleColor.Yellow);
            var cevap = Console.ReadLine()?.Trim().ToUpperInvariant();
            if (cevap == "E") DosyayaKaydet();
        }
        Console.WriteLine();
        BasariYaz("  Güle güle! 🐟");
        Console.WriteLine();
    }

    // ════════════════════════════════════════
    //  UI YARDIMCI METODLAR
    // ════════════════════════════════════════

    private static void BashlikYaz(string metin)
    {
        Console.WriteLine();
        RenkliYaz($"  ══ {metin} ", ConsoleColor.Cyan);
        Console.WriteLine();
        Console.WriteLine();
    }

    private static void BasariYaz(string metin)
    {
        RenkliYaz(metin, ConsoleColor.Green);
        Console.WriteLine();
    }

    private static void HataYaz(string metin)
    {
        RenkliYaz($"  ✘ Hata: {metin}", ConsoleColor.Red);
        Console.WriteLine();
    }

    private static void BilgiYaz(string metin)
    {
        RenkliYaz(metin, ConsoleColor.DarkCyan);
        Console.WriteLine();
    }

    private static void GriYaz(string metin)
    {
        RenkliYaz(metin, ConsoleColor.DarkGray);
        Console.WriteLine();
    }

    private static void RenkliYaz(string metin, ConsoleColor renk)
    {
        var onceki = Console.ForegroundColor;
        Console.ForegroundColor = renk;
        Console.Write(metin);
        Console.ForegroundColor = onceki;
    }

    private static void BalikKartıYaz(int sira, EgeDeniziBalik balik, bool detay)
    {
        Console.Write($"  {sira,3}. ");
        RenkliYaz($"{balik.BalikAdi,-18}", ConsoleColor.Yellow);

        if (detay)
        {
            Console.WriteLine();
            BilgiYaz($"       Açıklama : {balik.OriginalAciklama}");
            BilgiYaz($"       Kelimeler : {string.Join(", ", balik.Kelimeler)}");
            BilgiYaz($"       AVL Derinliği    : {balik.GetKelimeAgaciDerinligi()}");
            BilgiYaz($"       Düğüm Sayısı     : {balik.GetKelimeAgaciDugumSayisi()}");
            double ideal = balik.GetKelimeAgaciDugumSayisi() > 0
                ? Math.Ceiling(Math.Log2(balik.GetKelimeAgaciDugumSayisi() + 1))
                : 0;
            BilgiYaz($"       İdeal Min Derinlik: {ideal:F0}");
        }
        else
        {
            Console.Write($"  Kelime:{balik.GetKelimeAgaciDugumSayisi(),3}  ");
            Console.Write($"Derinlik:{balik.GetKelimeAgaciDerinligi(),2}  ");
            GriYaz(balik.OriginalAciklama.Length > 50
                ? balik.OriginalAciklama[..47] + "..."
                : balik.OriginalAciklama);
        }
    }
}
