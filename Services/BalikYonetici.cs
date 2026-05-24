using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Project3.DataStructures;
using Project3.Models;

namespace Project3.Services;

/// <summary>
/// Tüm balık CRUD, arama, istatistik ve dışa aktarma işlemlerini yönetir.
/// </summary>
public class BalikYonetici
{
    private AvlTree<EgeDeniziBalik> _baliklar;
    private Dictionary<string, EgeDeniziBalik> _hashTable;
    private Trie _trie;
    private readonly string _dosyaYolu;

    public string DosyaYolu => _dosyaYolu;

    public BalikYonetici(string dosyaYolu = "baliklar.txt")
    {
        _dosyaYolu = dosyaYolu;
        _baliklar = new AvlTree<EgeDeniziBalik>();
        _hashTable = new Dictionary<string, EgeDeniziBalik>(StringComparer.OrdinalIgnoreCase);
        _trie = new Trie();
    }

    // ────────────────────────────────────────
    //  DOSYA İŞLEMLERİ
    // ────────────────────────────────────────

    /// <summary>
    /// Dosyadan tüm verileri yükler. Dosya yoksa FileNotFoundException fırlatır.
    /// </summary>
    public void DosyadanYukle()
    {
        if (!File.Exists(_dosyaYolu))
            throw new FileNotFoundException($"'{_dosyaYolu}' dosyası bulunamadı. Lütfen dosyayı oluşturun.");

        _baliklar = new AvlTree<EgeDeniziBalik>();
        _hashTable = new Dictionary<string, EgeDeniziBalik>(StringComparer.OrdinalIgnoreCase);
        _trie = new Trie();

        int satirNo = 0;
        foreach (var satir in File.ReadLines(_dosyaYolu, Encoding.UTF8))
        {
            satirNo++;
            if (string.IsNullOrWhiteSpace(satir) || satir.StartsWith('#'))
                continue; // Boş satır veya yorum satırı atla

            var parcalar = satir.Split(':', 2, StringSplitOptions.RemoveEmptyEntries);
            if (parcalar.Length != 2)
                continue; // Geçersiz format — atla

            string ad = parcalar[0].Trim();
            string aciklama = parcalar[1].Trim();

            if (string.IsNullOrWhiteSpace(ad)) continue;

            var balik = new EgeDeniziBalik(ad, aciklama);
            EkleInternal(balik);
        }
    }

    /// <summary>
    /// Güncel veriyi orijinal dosyaya yazar.
    /// </summary>
    public void DosyayaKaydet()
    {
        using var writer = new StreamWriter(_dosyaYolu, append: false, Encoding.UTF8);
        foreach (var balik in _baliklar)
            writer.WriteLine($"{balik.BalikAdi}: {balik.OriginalAciklama}");
    }

    /// <summary>
    /// JSON formatında dışa aktarır.
    /// </summary>
    public void JsonKaydet(string jsonYolu)
    {
        var data = _baliklar.Select(b => new
        {
            BalikAdi = b.BalikAdi,
            Aciklama = b.OriginalAciklama,
            KelimeSayisi = b.GetKelimeAgaciDugumSayisi(),
            AgacDerinligi = b.GetKelimeAgaciDerinligi(),
            NormalizeKelimeler = b.Kelimeler.ToSortedList()
        }).ToList();

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        File.WriteAllText(jsonYolu, JsonSerializer.Serialize(data, options), Encoding.UTF8);
    }

    /// <summary>
    /// CSV formatında dışa aktarır.
    /// </summary>
    public void CsvKaydet(string csvYolu)
    {
        using var writer = new StreamWriter(csvYolu, append: false, Encoding.UTF8);
        writer.WriteLine("BalikAdi,KelimeSayisi,AgacDerinligi,OriginalAciklama");
        foreach (var balik in _baliklar)
        {
            string aciklama = balik.OriginalAciklama.Replace("\"", "\"\"");
            writer.WriteLine(
                $"\"{balik.BalikAdi}\",{balik.GetKelimeAgaciDugumSayisi()}," +
                $"{balik.GetKelimeAgaciDerinligi()},\"{aciklama}\"");
        }
    }

    // ────────────────────────────────────────
    //  CRUD
    // ────────────────────────────────────────

    /// <summary>
    /// Yeni balık ekler. Ad zaten varsa false döner.
    /// </summary>
    public bool BalikEkle(string balikAdi, string aciklama)
    {
        if (_hashTable.ContainsKey(balikAdi)) return false;
        var balik = new EgeDeniziBalik(balikAdi, aciklama);
        EkleInternal(balik);
        return true;
    }

    /// <summary>
    /// Balığı her iki veri yapısından siler.
    /// </summary>
    public bool BalikSil(string balikAdi)
    {
        if (!_hashTable.TryGetValue(balikAdi, out var balik)) return false;
        _baliklar.Delete(balik);
        _hashTable.Remove(balikAdi);
        TrieYenidenOlustur();
        return true;
    }

    /// <summary>
    /// Açıklamayı günceller (ad değiştirilemez).
    /// </summary>
    public bool BalikGuncelle(string balikAdi, string yeniAciklama)
    {
        if (!_hashTable.TryGetValue(balikAdi, out var balik)) return false;
        balik.AciklamaGuncelle(yeniAciklama);
        TrieYenidenOlustur();
        return true;
    }

    /// <summary>
    /// Ada göre balık arar (büyük/küçük harf duyarsız).
    /// </summary>
    public EgeDeniziBalik? BalikBul(string balikAdi)
        => _hashTable.TryGetValue(balikAdi, out var balik) ? balik : null;

    // ────────────────────────────────────────
    //  ARAMA & LİSTELEME
    // ────────────────────────────────────────

    /// <summary>
    /// İlk harfine göre aralık filtresi.
    /// FIX: Eski ListBetween(char, char) hatası — artık LINQ ile ilk harf karşılaştırması.
    /// </summary>
    public List<EgeDeniziBalik> HarfAraligindaListele(char baslangic, char bitis)
    {
        char bas = char.ToUpperInvariant(baslangic);
        char bit = char.ToUpperInvariant(bitis);

        return _baliklar
            .Where(b => b.BalikAdi.Length > 0 &&
                        char.ToUpperInvariant(b.BalikAdi[0]) >= bas &&
                        char.ToUpperInvariant(b.BalikAdi[0]) <= bit)
            .ToList();
    }

    /// <summary>
    /// Açıklamasında belirli kelime geçen balıkları döndürür (Trie ile).
    /// </summary>
    public List<string> KelimeyeGoreBaliklar(string kelime)
        => _trie.KelimeyeGoreBaliklar(kelime);

    /// <summary>
    /// Prefix ile başlayan tüm kelime+balık çiftleri (Trie prefix araması).
    /// </summary>
    public List<(string Kelime, List<string> BalikAdlari)> PrefixAra(string prefix)
        => _trie.PrefixAra(prefix);

    /// <summary>
    /// Sıralı tüm balık listesi (IEnumerable → in-order AVL traversal).
    /// </summary>
    public IEnumerable<EgeDeniziBalik> TumBaliklar() => _baliklar;

    /// <summary>
    /// AVL ağaç sırasından dengeli BST oluşturur (demonstrasyon).
    /// </summary>
    public BinarySearchTree<EgeDeniziBalik> DengeliAgacOlustur()
    {
        var sortedList = _baliklar.ToSortedList();
        return BinarySearchTree<EgeDeniziBalik>.BuildBalanced(sortedList);
    }

    // ────────────────────────────────────────
    //  İSTATİSTİK
    // ────────────────────────────────────────

    public BaliklarIstatistik GetIstatistik()
    {
        var liste = _baliklar.ToSortedList();
        if (liste.Count == 0) return BaliklarIstatistik.Bos;

        int n = liste.Count;
        return new BaliklarIstatistik
        {
            ToplamBalikSayisi      = n,
            AnaBSTDerinligi        = _baliklar.GetHeight(),
            AnaBSTDengeli          = _baliklar.IsBalanced(),
            AnaBSTDugumSayisi      = _baliklar.GetNodeCount(),
            IdealDengeTahminiDerinligi = Math.Ceiling(Math.Log2(n + 1)),
            OrtalamaKelimeSayisi   = liste.Average(b => b.GetKelimeAgaciDugumSayisi()),
            MaxKelimeSayisi        = liste.Max(b => b.GetKelimeAgaciDugumSayisi()),
            MinKelimeSayisi        = liste.Min(b => b.GetKelimeAgaciDugumSayisi()),
            EnCokKelimeli          = liste.MaxBy(b => b.GetKelimeAgaciDugumSayisi())?.BalikAdi ?? "-",
            EnAzKelimeli           = liste.MinBy(b => b.GetKelimeAgaciDugumSayisi())?.BalikAdi ?? "-",
            OrtalamaKelimeAgaciDerinligi = liste.Average(b => b.GetKelimeAgaciDerinligi()),
            MaxKelimeAgaciDerinligi = liste.Max(b => b.GetKelimeAgaciDerinligi()),
        };
    }

    // ────────────────────────────────────────
    //  PRIVATE YARDIMCI
    // ────────────────────────────────────────

    private void EkleInternal(EgeDeniziBalik balik)
    {
        _baliklar.Insert(balik);
        _hashTable[balik.BalikAdi] = balik;
        foreach (var kelime in balik.Kelimeler)
            _trie.Insert(kelime, balik.BalikAdi);
    }

    private void TrieYenidenOlustur()
    {
        _trie.Temizle();
        foreach (var balik in _baliklar)
            foreach (var kelime in balik.Kelimeler)
                _trie.Insert(kelime, balik.BalikAdi);
    }
}
