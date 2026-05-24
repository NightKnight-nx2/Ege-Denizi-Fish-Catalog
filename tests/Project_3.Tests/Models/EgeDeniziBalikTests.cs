using Project3.Models;
using Xunit;

namespace Project3.Tests.Models;

public class EgeDeniziBalikTests
{
    // ────────────────────────────────────────
    //  CONSTRUCTOR testleri
    // ────────────────────────────────────────

    [Fact]
    public void Constructor_ValidInput_SetsName()
    {
        var balik = new EgeDeniziBalik("Levrek", "Ege Denizi balığı");
        Assert.Equal("Levrek", balik.BalikAdi);
    }

    [Fact]
    public void Constructor_TrimsWhitespace()
    {
        var balik = new EgeDeniziBalik("  Levrek  ", "açıklama");
        Assert.Equal("Levrek", balik.BalikAdi);
    }

    [Fact]
    public void Constructor_SetsOriginalAciklama()
    {
        var balik = new EgeDeniziBalik("Levrek", "Ege Denizi lezzetli balığı");
        Assert.Equal("Ege Denizi lezzetli balığı", balik.OriginalAciklama);
    }

    // ────────────────────────────────────────
    //  KELIME AĞACI testleri
    // ────────────────────────────────────────

    [Fact]
    public void Constructor_ParsesWordsIntoAvlTree()
    {
        var balik = new EgeDeniziBalik("Test", "alfa beta gama delta");
        Assert.Equal(4, balik.GetKelimeAgaciDugumSayisi());
    }

    [Fact]
    public void Constructor_NormalizesWordsToLowercase()
    {
        var balik = new EgeDeniziBalik("Test", "Alfa BETA Gama");
        var kelimeler = balik.Kelimeler.ToList();
        Assert.All(kelimeler, k => Assert.Equal(k, k.ToLowerInvariant()));
    }

    [Fact]
    public void Constructor_RemovesDuplicateWords()
    {
        var balik = new EgeDeniziBalik("Test", "deniz deniz balık balık su");
        Assert.Equal(3, balik.GetKelimeAgaciDugumSayisi()); // deniz, balık, su
    }

    [Fact]
    public void Constructor_RemovesPunctuation()
    {
        var balik = new EgeDeniziBalik("Test", "lezzetli, taze. güzel!");
        var kelimeler = balik.Kelimeler.ToList();
        Assert.DoesNotContain("lezzetli,", kelimeler);
        Assert.Contains("lezzetli", kelimeler);
    }

    [Fact]
    public void KelimeAgaci_IsBalanced_AfterConstruction()
    {
        var balik = new EgeDeniziBalik("Test",
            "ege deniz balik lezzetli taze mavi kıyı göç avlanan bulunur sular mevsim");
        Assert.True(balik.Kelimeler.IsBalanced());
    }

    // ────────────────────────────────────────
    //  GÜNCELLEME testleri
    // ────────────────────────────────────────

    [Fact]
    public void AciklamaGuncelle_ReplacesWords()
    {
        var balik = new EgeDeniziBalik("Test", "eski açıklama metni");
        balik.AciklamaGuncelle("yeni kelimeler burada");
        Assert.Equal("yeni kelimeler burada", balik.OriginalAciklama);
        Assert.Equal(3, balik.GetKelimeAgaciDugumSayisi());
    }

    [Fact]
    public void AciklamaGuncelle_OldWordsGone()
    {
        var balik = new EgeDeniziBalik("Test", "eski kelime");
        balik.AciklamaGuncelle("tamamen farklı metin var");
        Assert.False(balik.Kelimeler.Search("eski"));
        Assert.True(balik.Kelimeler.Search("tamamen"));
    }

    // ────────────────────────────────────────
    //  COMPARABLE testleri
    // ────────────────────────────────────────

    [Fact]
    public void CompareTo_Alphabetical_CorrectOrder()
    {
        var a = new EgeDeniziBalik("Barbun", "açıklama");
        var b = new EgeDeniziBalik("Levrek", "açıklama");
        Assert.True(a.CompareTo(b) < 0);
        Assert.True(b.CompareTo(a) > 0);
    }

    [Fact]
    public void CompareTo_SameName_ReturnsZero()
    {
        var a = new EgeDeniziBalik("Levrek", "açıklama1");
        var b = new EgeDeniziBalik("levrek", "açıklama2"); // farklı case
        Assert.Equal(0, a.CompareTo(b)); // OrdinalIgnoreCase
    }

    [Fact]
    public void CompareTo_Null_ReturnsPositive()
    {
        var balik = new EgeDeniziBalik("Levrek", "açıklama");
        Assert.True(balik.CompareTo(null) > 0);
    }

    // ────────────────────────────────────────
    //  METRİK testleri
    // ────────────────────────────────────────

    [Fact]
    public void GetKelimeAgaciDerinligi_AVLGuaranteed()
    {
        var balik = new EgeDeniziBalik("Test",
            "a b c d e f g h i j k l m n o p q r s t");
        int n = balik.GetKelimeAgaciDugumSayisi();
        double maxHeight = 1.44 * Math.Log2(n + 2) + 2;
        Assert.True(balik.GetKelimeAgaciDerinligi() <= (int)Math.Ceiling(maxHeight));
    }

    [Fact]
    public void EmptyDescription_ZeroWords()
    {
        var balik = new EgeDeniziBalik("Test", "");
        Assert.Equal(0, balik.GetKelimeAgaciDugumSayisi());
        Assert.Equal(0, balik.GetKelimeAgaciDerinligi());
    }

    // ────────────────────────────────────────
    //  EQUALS ve HASHCODE testleri
    // ────────────────────────────────────────

    [Fact]
    public void Equals_SameName_CaseInsensitive()
    {
        var a = new EgeDeniziBalik("Levrek", "açıklama1");
        var b = new EgeDeniziBalik("LEVREK", "açıklama2");
        Assert.Equal(a, b);
    }

    [Fact]
    public void GetHashCode_SameName_SameHash()
    {
        var a = new EgeDeniziBalik("Levrek", "açıklama1");
        var b = new EgeDeniziBalik("levrek", "açıklama2");
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }
}
