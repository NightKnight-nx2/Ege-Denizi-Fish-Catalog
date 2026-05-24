using Project3.DataStructures;
using Xunit;

namespace Project3.Tests.DataStructures;

public class AvlTreeTests
{
    // ────────────────────────────────────────
    //  DENGE KORUNUMU testleri
    // ────────────────────────────────────────

    [Fact]
    public void Insert_LinearAscending_StaysBalanced()
    {
        // Sıralı ekleme normal BST'yi sağa-eğik yapar.
        // AVL tree her adımda dengelenmelidir.
        var avl = new AvlTree<int>();
        for (int i = 1; i <= 10; i++)
        {
            avl.Insert(i);
            Assert.True(avl.IsBalanced(), $"Ağaç {i} eklendikten sonra dengeli değil!");
        }
    }

    [Fact]
    public void Insert_LinearDescending_StaysBalanced()
    {
        var avl = new AvlTree<int>();
        for (int i = 10; i >= 1; i--)
        {
            avl.Insert(i);
            Assert.True(avl.IsBalanced(), $"Ağaç {i} eklendikten sonra dengeli değil!");
        }
    }

    [Fact]
    public void Insert_Random_StaysBalanced()
    {
        var avl = new AvlTree<int>();
        int[] values = [5, 2, 8, 1, 4, 7, 10, 3, 6, 9];
        foreach (var v in values)
        {
            avl.Insert(v);
            Assert.True(avl.IsBalanced());
        }
    }

    [Fact]
    public void Insert_LeftLeftCase_RotatesRight()
    {
        // Sol-Sol durumu: 3, 2, 1 eklenirse sağa rotasyon gerekir
        var avl = new AvlTree<int>();
        avl.Insert(3); avl.Insert(2); avl.Insert(1);
        Assert.True(avl.IsBalanced());
        Assert.Equal(2, avl.GetHeight()); // [2, [1, 3]] → derinlik 2
    }

    [Fact]
    public void Insert_RightRightCase_RotatesLeft()
    {
        var avl = new AvlTree<int>();
        avl.Insert(1); avl.Insert(2); avl.Insert(3);
        Assert.True(avl.IsBalanced());
        Assert.Equal(2, avl.GetHeight());
    }

    [Fact]
    public void Insert_LeftRightCase_DoubleRotation()
    {
        // Sol-Sağ: 3, 1, 2 → önce sol çocuğu sola döndür, sonra sağa döndür
        var avl = new AvlTree<int>();
        avl.Insert(3); avl.Insert(1); avl.Insert(2);
        Assert.True(avl.IsBalanced());
        Assert.Equal(2, avl.GetHeight());
    }

    [Fact]
    public void Insert_RightLeftCase_DoubleRotation()
    {
        // Sağ-Sol: 1, 3, 2 → önce sağ çocuğu sağa döndür, sonra sola döndür
        var avl = new AvlTree<int>();
        avl.Insert(1); avl.Insert(3); avl.Insert(2);
        Assert.True(avl.IsBalanced());
        Assert.Equal(2, avl.GetHeight());
    }

    // ────────────────────────────────────────
    //  DELETE sonrası DENGE testleri
    // ────────────────────────────────────────

    [Fact]
    public void Delete_MaintainsBalance()
    {
        var avl = new AvlTree<int>();
        int[] values = [5, 3, 8, 2, 4, 7, 9, 1, 6, 10];
        foreach (var v in values) avl.Insert(v);

        foreach (var v in new[] { 1, 4, 8 })
        {
            avl.Delete(v);
            Assert.True(avl.IsBalanced(), $"{v} silindikten sonra ağaç dengeli değil!");
        }
    }

    [Fact]
    public void Delete_AllElements_EmptyTree()
    {
        var avl = new AvlTree<int>();
        int[] values = [1, 2, 3, 4, 5];
        foreach (var v in values) avl.Insert(v);
        foreach (var v in values) avl.Delete(v);
        Assert.True(avl.IsEmpty);
    }

    // ────────────────────────────────────────
    //  AVL HEIGHT SINIRI testleri
    // ────────────────────────────────────────

    [Fact]
    public void Height_BoundedByLog2n()
    {
        // AVL tree'nin yüksekliği 1.44 * log₂(n+2) ile sınırlıdır
        var avl = new AvlTree<int>();
        var rand = new Random(42);
        for (int i = 0; i < 100; i++)
            avl.Insert(rand.Next(1000));

        int n = avl.GetNodeCount();
        double maxAllowedHeight = 1.44 * Math.Log2(n + 2) + 1;
        Assert.True(avl.GetHeight() <= (int)Math.Ceiling(maxAllowedHeight),
            $"AVL yüksekliği {avl.GetHeight()} üst sınır {maxAllowedHeight:F1} değerini aştı!");
    }

    // ────────────────────────────────────────
    //  IN-ORDER korunumu testleri
    // ────────────────────────────────────────

    [Fact]
    public void Insert_InOrder_AlwaysSorted()
    {
        var avl = new AvlTree<int>();
        int[] values = [7, 2, 9, 1, 5, 8, 10, 3, 6];
        foreach (var v in values) avl.Insert(v);

        var result = avl.ToList();
        for (int i = 1; i < result.Count; i++)
            Assert.True(result[i] > result[i - 1], "In-order traversal sıralı değil!");
    }

    // ────────────────────────────────────────
    //  STRING AVL testleri
    // ────────────────────────────────────────

    [Fact]
    public void Insert_Strings_BalancedAndSorted()
    {
        var avl = new AvlTree<string>();
        // Türkçe özel karakterlerden kaçınılıyor — Ordinal sıralama kültüre göre değişir
        string[] words = ["levrek", "barbun", "uskumru", "kefal", "hamsi", "mercan", "lüfer"];
        foreach (var w in words) avl.Insert(w);

        Assert.True(avl.IsBalanced());
        Assert.Equal(7, avl.GetNodeCount());
        // Sıralı olup olmadığını Ordinal ile doğrula
        var result = avl.ToList();
        for (int i = 1; i < result.Count; i++)
            Assert.True(string.Compare(result[i], result[i - 1], StringComparison.Ordinal) > 0,
                $"Sıralama hatası: '{result[i - 1]}' → '{result[i]}'");
    }

    // ────────────────────────────────────────
    //  BÜYÜK VERİ seti testleri
    // ────────────────────────────────────────

    [Fact]
    public void LargeDataset_InsertAndDelete_RemainsBalanced()
    {
        var avl = new AvlTree<int>();
        var values = Enumerable.Range(1, 200).OrderBy(_ => Guid.NewGuid()).ToList();

        foreach (var v in values) avl.Insert(v);
        Assert.True(avl.IsBalanced());
        Assert.Equal(200, avl.GetNodeCount());

        // İlk 100'ünü sil
        foreach (var v in values.Take(100)) avl.Delete(v);
        Assert.True(avl.IsBalanced());
        Assert.Equal(100, avl.GetNodeCount());
    }
}
