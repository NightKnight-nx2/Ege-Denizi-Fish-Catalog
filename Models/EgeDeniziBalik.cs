using Project3.DataStructures;

namespace Project3.Models;

/// <summary>
/// Ege Denizi balık varlığı.
/// Kelimeler AVL ağacında tutulur → her ekleme/silme sonrası otomatik dengeli.
/// OriginalAciklama dosyaya kaydetme sırasında kullanılır.
/// </summary>
public class EgeDeniziBalik : IComparable<EgeDeniziBalik>
{
    public string BalikAdi { get; }
    public string OriginalAciklama { get; private set; } = string.Empty;

    /// <summary>
    /// Açıklamadaki benzersiz, normalize edilmiş kelimeleri tutan AVL ağacı.
    /// </summary>
    public AvlTree<string> Kelimeler { get; private set; } = new();

    public EgeDeniziBalik(string balikAdi, string aciklama)
    {
        BalikAdi = balikAdi.Trim();
        AciklamaGuncelle(aciklama);
    }

    /// <summary>
    /// Açıklamayı günceller — AVL ağacı yeniden inşa edilir.
    /// </summary>
    public void AciklamaGuncelle(string yeniAciklama)
    {
        OriginalAciklama = yeniAciklama.Trim();
        Kelimeler = new AvlTree<string>();

        var gorulmuş = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var kelime in NormalizeEt(yeniAciklama))
        {
            if (gorulmuş.Add(kelime))
                Kelimeler.Insert(kelime);
        }
    }

    private static IEnumerable<string> NormalizeEt(string metin)
    {
        return metin
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(k => k.Trim('.', ',', ';', ':', '!', '?', '"', '\'', '(', ')', '-', '—', '…'))
            .Select(k => k.ToLowerInvariant())
            .Where(k => k.Length > 0);
    }

    /// <summary>
    /// AVL ağacındaki normalize kelimeleri sıralı birleştirir.
    /// </summary>
    public string GetNormalizeAciklama() => string.Join(" ", Kelimeler);

    public int GetKelimeAgaciDerinligi() => Kelimeler.GetHeight();
    public int GetKelimeAgaciDugumSayisi() => Kelimeler.GetNodeCount();

    public int CompareTo(EgeDeniziBalik? other)
    {
        if (other is null) return 1;
        return string.Compare(BalikAdi, other.BalikAdi, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString() => BalikAdi;

    public override bool Equals(object? obj)
        => obj is EgeDeniziBalik other &&
           string.Equals(BalikAdi, other.BalikAdi, StringComparison.OrdinalIgnoreCase);

    public override int GetHashCode()
        => StringComparer.OrdinalIgnoreCase.GetHashCode(BalikAdi);
}
