namespace Project3.DataStructures;

/// <summary>
/// Prefix Ağacı (Trie) — balık açıklamalarındaki kelimeleri prefix'e göre arar.
/// Örnek: "de" prefix'i → ["deniz", "derin", "değerli"] ve hangi balıklarda geçtiği.
/// </summary>
public class Trie
{
    private sealed class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; } = new();
        public bool IsEndOfWord { get; set; }
        public List<string> BalikAdlari { get; } = new(); // Bu kelimeyi içeren balıklar
    }

    private readonly TrieNode _root = new();

    /// <summary>
    /// Kelimeyi Trie'ye ekler ve hangi balıkla ilişkili olduğunu kaydeder.
    /// </summary>
    public void Insert(string kelime, string balikAdi)
    {
        var current = _root;
        foreach (char c in kelime.ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(c, out var child))
            {
                child = new TrieNode();
                current.Children[c] = child;
            }
            current = child;
        }

        current.IsEndOfWord = true;
        if (!current.BalikAdlari.Contains(balikAdi, StringComparer.OrdinalIgnoreCase))
            current.BalikAdlari.Add(balikAdi);
    }

    /// <summary>
    /// Verilen prefix ile başlayan tüm kelime+balık çiftlerini döndürür.
    /// </summary>
    public List<(string Kelime, List<string> BalikAdlari)> PrefixAra(string prefix)
    {
        var results = new List<(string, List<string>)>();
        var current = _root;

        foreach (char c in prefix.ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(c, out var child))
                return results; // Prefix bulunamadı
            current = child;
        }

        KelimelerTopla(current, prefix.ToLowerInvariant(), results);
        return results;
    }

    private static void KelimelerTopla(
        TrieNode node, string mevcutKelime,
        List<(string, List<string>)> results)
    {
        if (node.IsEndOfWord)
            results.Add((mevcutKelime, new List<string>(node.BalikAdlari)));

        foreach (var (c, child) in node.Children)
            KelimelerTopla(child, mevcutKelime + c, results);
    }

    /// <summary>
    /// Tam kelime araması.
    /// </summary>
    public bool Contains(string kelime)
    {
        var current = _root;
        foreach (char c in kelime.ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(c, out var child))
                return false;
            current = child;
        }
        return current.IsEndOfWord;
    }

    /// <summary>
    /// Belirli bir kelimeyi içeren tüm balık adlarını döndürür.
    /// </summary>
    public List<string> KelimeyeGoreBaliklar(string kelime)
    {
        var current = _root;
        foreach (char c in kelime.ToLowerInvariant())
        {
            if (!current.Children.TryGetValue(c, out var child))
                return new List<string>();
            current = child;
        }
        return current.IsEndOfWord ? new List<string>(current.BalikAdlari) : new List<string>();
    }

    /// <summary>
    /// Trie'yi sıfırlar (yeniden inşa için).
    /// </summary>
    public void Temizle()
    {
        _root.Children.Clear();
        _root.IsEndOfWord = false;
        _root.BalikAdlari.Clear();
    }
}
