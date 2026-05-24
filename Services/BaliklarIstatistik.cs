namespace Project3.Services;

/// <summary>
/// Tüm balık istatistiklerini taşıyan model.
/// </summary>
public class BaliklarIstatistik
{
    public int ToplamBalikSayisi { get; init; }

    // Ana BST (AvlTree) metrikleri
    public int AnaBSTDerinligi { get; init; }
    public bool AnaBSTDengeli { get; init; }
    public int AnaBSTDugumSayisi { get; init; }
    public double IdealDengeTahminiDerinligi { get; init; }

    // Kelime ağacı metrikleri
    public double OrtalamaKelimeSayisi { get; init; }
    public int MaxKelimeSayisi { get; init; }
    public int MinKelimeSayisi { get; init; }
    public string EnCokKelimeli { get; init; } = "-";
    public string EnAzKelimeli { get; init; } = "-";
    public double OrtalamaKelimeAgaciDerinligi { get; init; }
    public int MaxKelimeAgaciDerinligi { get; init; }

    public static BaliklarIstatistik Bos => new();
}
