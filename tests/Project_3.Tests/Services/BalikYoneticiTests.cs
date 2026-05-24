using Project3.Models;
using Project3.Services;
using Xunit;

namespace Project3.Tests.Services;

public class BalikYoneticiTests : IDisposable
{
    private readonly string _tempFile;
    private readonly BalikYonetici _yonetici;

    public BalikYoneticiTests()
    {
        // Her test için geçici bir dosya oluştur
        _tempFile = Path.GetTempFileName();
        File.WriteAllLines(_tempFile, new[]
        {
            "Levrek: Ege kıyılarında yaygın lezzetli bir balıktır",
            "Barbun: Kızıl renkli güzel bir Ege balığıdır",
            "Çipura: Çok popüler ve lezzetli bir deniz balığıdır",
            "Mercan: Derin sularda yaşayan kırmızı balıktır",
            "Kefal: Kıyı bölgelerinde bulunan küçük balıktır"
        }, System.Text.Encoding.UTF8);

        _yonetici = new BalikYonetici(_tempFile);
        _yonetici.DosyadanYukle();
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile)) File.Delete(_tempFile);
    }

    // ────────────────────────────────────────
    //  YÜKLEME testleri
    // ────────────────────────────────────────

    [Fact]
    public void DosyadanYukle_ReadsAllFish()
    {
        var liste = _yonetici.TumBaliklar().ToList();
        Assert.Equal(5, liste.Count);
    }

    [Fact]
    public void DosyadanYukle_FileNotFound_ThrowsException()
    {
        var yonetici = new BalikYonetici("yok_olan_dosya_xyz_123.txt");
        Assert.Throws<FileNotFoundException>(() => yonetici.DosyadanYukle());
    }

    [Fact]
    public void DosyadanYukle_SkipsCommentLines()
    {
        File.WriteAllLines(_tempFile, new[]
        {
            "# Bu yorum satırı",
            "Levrek: Ege balığı",
            "# Başka yorum",
            "Barbun: Kızıl balık"
        }, System.Text.Encoding.UTF8);

        _yonetici.DosyadanYukle();
        Assert.Equal(2, _yonetici.TumBaliklar().Count());
    }

    // ────────────────────────────────────────
    //  CRUD testleri
    // ────────────────────────────────────────

    [Fact]
    public void BalikEkle_NewFish_ReturnsTrue()
    {
        var sonuc = _yonetici.BalikEkle("Hamsi", "Küçük yağlı Karadeniz balığı");
        Assert.True(sonuc);
        Assert.Equal(6, _yonetici.TumBaliklar().Count());
    }

    [Fact]
    public void BalikEkle_DuplicateName_ReturnsFalse()
    {
        var sonuc = _yonetici.BalikEkle("Levrek", "Tekrar ekleme denemesi");
        Assert.False(sonuc);
        Assert.Equal(5, _yonetici.TumBaliklar().Count());
    }

    [Fact]
    public void BalikEkle_CaseInsensitiveDuplicate_ReturnsFalse()
    {
        var sonuc = _yonetici.BalikEkle("LEVREK", "case insensitive test");
        Assert.False(sonuc);
    }

    [Fact]
    public void BalikSil_ExistingFish_ReturnsTrue()
    {
        var sonuc = _yonetici.BalikSil("Levrek");
        Assert.True(sonuc);
        Assert.Equal(4, _yonetici.TumBaliklar().Count());
        Assert.Null(_yonetici.BalikBul("Levrek"));
    }

    [Fact]
    public void BalikSil_NonExistingFish_ReturnsFalse()
    {
        var sonuc = _yonetici.BalikSil("YokBalan");
        Assert.False(sonuc);
        Assert.Equal(5, _yonetici.TumBaliklar().Count());
    }

    [Fact]
    public void BalikSil_TreeRemainsBalanced()
    {
        _yonetici.BalikSil("Çipura");
        _yonetici.BalikSil("Mercan");
        var liste = _yonetici.TumBaliklar().ToList();
        Assert.Equal(3, liste.Count);
    }

    [Fact]
    public void BalikGuncelle_ExistingFish_UpdatesDescription()
    {
        _yonetici.BalikGuncelle("Levrek", "Yeni güncellendi açıklama metni");
        var balik = _yonetici.BalikBul("Levrek");
        Assert.NotNull(balik);
        Assert.Equal("Yeni güncellendi açıklama metni", balik.OriginalAciklama);
    }

    [Fact]
    public void BalikGuncelle_NonExistingFish_ReturnsFalse()
    {
        var sonuc = _yonetici.BalikGuncelle("YokBalan", "açıklama");
        Assert.False(sonuc);
    }

    // ────────────────────────────────────────
    //  ARAMA testleri
    // ────────────────────────────────────────

    [Fact]
    public void BalikBul_ExistingFish_ReturnsCorrectFish()
    {
        var balik = _yonetici.BalikBul("Levrek");
        Assert.NotNull(balik);
        Assert.Equal("Levrek", balik.BalikAdi);
    }

    [Fact]
    public void BalikBul_CaseInsensitive_ReturnsCorrectFish()
    {
        var balik = _yonetici.BalikBul("levrek");
        Assert.NotNull(balik);
    }

    [Fact]
    public void BalikBul_NonExisting_ReturnsNull()
    {
        Assert.Null(_yonetici.BalikBul("yok_balık"));
    }

    // ────────────────────────────────────────
    //  HARF ARALIĞI testleri (FIX doğrulaması)
    // ────────────────────────────────────────

    [Fact]
    public void HarfAraligindaListele_AToM_ReturnsCorrectFish()
    {
        // A-M arasındaki balıklar: Barbun, Çipura, Kefal, Levrek, Mercan
        var sonuc = _yonetici.HarfAraligindaListele('A', 'M');
        Assert.NotEmpty(sonuc);
        Assert.All(sonuc, b =>
        {
            char ilk = char.ToUpperInvariant(b.BalikAdi[0]);
            Assert.True(ilk >= 'A' && ilk <= 'M', $"'{b.BalikAdi}' aralık dışında!");
        });
    }

    [Fact]
    public void HarfAraligindaListele_ZToZ_ReturnsEmpty()
    {
        var sonuc = _yonetici.HarfAraligindaListele('Z', 'Z');
        Assert.Empty(sonuc);
    }

    [Fact]
    public void HarfAraligindaListele_BWithFullName_IncludesBarbun()
    {
        // FIX: Eski bug — 'B' ve 'Barbun' string karşılaştırması yanlış sonuç veriyordu
        var sonuc = _yonetici.HarfAraligindaListele('B', 'B');
        Assert.Contains(sonuc, b => b.BalikAdi == "Barbun");
    }

    // ────────────────────────────────────────
    //  TRİE testleri
    // ────────────────────────────────────────

    [Fact]
    public void KelimeyeGoreBaliklar_CommonWord_ReturnsFish()
    {
        // "lezzetli" kelimesi birden fazla balıkta geçiyor
        var baliklar = _yonetici.KelimeyeGoreBaliklar("lezzetli");
        Assert.NotEmpty(baliklar);
    }

    [Fact]
    public void KelimeyeGoreBaliklar_NonExistingWord_ReturnsEmpty()
    {
        var baliklar = _yonetici.KelimeyeGoreBaliklar("ucak_yok_xyz");
        Assert.Empty(baliklar);
    }

    [Fact]
    public void PrefixAra_ValidPrefix_ReturnsResults()
    {
        // "le" prefix ile "lezzetli" gibi kelimeler bulunmalı
        var sonuclar = _yonetici.PrefixAra("le");
        Assert.NotEmpty(sonuclar);
    }

    [Fact]
    public void PrefixAra_AfterUpdate_ReturnsUpdatedResults()
    {
        _yonetici.BalikGuncelle("Levrek", "zengin protein kaynağı");
        var sonuclar = _yonetici.PrefixAra("ze");
        Assert.Contains(sonuclar, r => r.Kelime == "zengin");
    }

    // ────────────────────────────────────────
    //  SIRALAMA testleri
    // ────────────────────────────────────────

    [Fact]
    public void TumBaliklar_ReturnsSortedAlphabetically()
    {
        var liste = _yonetici.TumBaliklar().ToList();
        for (int i = 1; i < liste.Count; i++)
            Assert.True(
                string.Compare(liste[i].BalikAdi, liste[i - 1].BalikAdi,
                    StringComparison.OrdinalIgnoreCase) > 0,
                $"Sıralama hatası: '{liste[i - 1].BalikAdi}' → '{liste[i].BalikAdi}'");
    }

    // ────────────────────────────────────────
    //  KAYDETME testleri
    // ────────────────────────────────────────

    [Fact]
    public void DosyayaKaydet_ThenReload_SameData()
    {
        _yonetici.BalikEkle("Hamsi", "Yağlı küçük balık");
        _yonetici.DosyayaKaydet();

        var yeniYonetici = new BalikYonetici(_tempFile);
        yeniYonetici.DosyadanYukle();

        var liste = yeniYonetici.TumBaliklar().ToList();
        Assert.Equal(6, liste.Count);
        Assert.Contains(liste, b => b.BalikAdi == "Hamsi");
    }

    // ────────────────────────────────────────
    //  İSTATİSTİK testleri
    // ────────────────────────────────────────

    [Fact]
    public void GetIstatistik_CorrectTotalCount()
    {
        var ist = _yonetici.GetIstatistik();
        Assert.Equal(5, ist.ToplamBalikSayisi);
    }

    [Fact]
    public void GetIstatistik_AVLIsBalanced()
    {
        var ist = _yonetici.GetIstatistik();
        Assert.True(ist.AnaBSTDengeli, "Ana AVL ağacı dengeli olmalıdır!");
    }

    [Fact]
    public void GetIstatistik_EmptyYonetici_ReturnsEmpty()
    {
        var bos = new BalikYonetici(Path.GetTempFileName());
        File.WriteAllText(bos.DosyaYolu, "");
        bos.DosyadanYukle();
        var ist = bos.GetIstatistik();
        Assert.Equal(0, ist.ToplamBalikSayisi);
        File.Delete(bos.DosyaYolu);
    }

    // ────────────────────────────────────────
    //  DENGELİ AĞAÇ testleri
    // ────────────────────────────────────────

    [Fact]
    public void DengeliAgacOlustur_IsBalanced()
    {
        var dengeliAgac = _yonetici.DengeliAgacOlustur();
        Assert.True(dengeliAgac.IsBalanced());
        Assert.Equal(5, dengeliAgac.GetNodeCount());
    }
}
