using System.Collections;

namespace Project3.DataStructures;

/// <summary>
/// Generic Binary Search Tree.
/// - Virtual Insert / Delete → AvlTree override edebilir.
/// - IEnumerable&lt;T&gt; (in-order) → LINQ desteği.
/// - BuildBalanced: sıralı listeden O(n) dengeli ağaç.
/// </summary>
public class BinarySearchTree<T> : IEnumerable<T> where T : IComparable<T>
{
    protected Node<T>? Root { get; set; }

    // ────────────────────────────────────────
    //  INSERT
    // ────────────────────────────────────────

    public virtual void Insert(T data)
    {
        Root = InsertRec(Root, data);
    }

    protected virtual Node<T> InsertRec(Node<T>? node, T data)
    {
        if (node is null) return new Node<T>(data);

        int cmp = data.CompareTo(node.Data);
        if (cmp < 0)
            node.Left = InsertRec(node.Left, data);
        else if (cmp > 0)
            node.Right = InsertRec(node.Right, data);
        // Eşit: duplicate — sessizce yoksay

        return node;
    }

    // ────────────────────────────────────────
    //  DELETE
    // ────────────────────────────────────────

    public virtual void Delete(T data)
    {
        Root = DeleteRec(Root, data);
    }

    protected virtual Node<T>? DeleteRec(Node<T>? node, T data)
    {
        if (node is null) return null;

        int cmp = data.CompareTo(node.Data);
        if (cmp < 0)
            node.Left = DeleteRec(node.Left, data);
        else if (cmp > 0)
            node.Right = DeleteRec(node.Right, data);
        else
        {
            // Silinecek düğüm bulundu
            if (node.Left is null) return node.Right;
            if (node.Right is null) return node.Left;

            // İki çocuklu: in-order halef (sağ alt-ağacın en küçüğü)
            Node<T> halef = FindMin(node.Right);
            node.Data = halef.Data;
            node.Right = DeleteRec(node.Right, halef.Data);
        }

        return node;
    }

    protected static Node<T> FindMin(Node<T> node)
    {
        while (node.Left is not null)
            node = node.Left;
        return node;
    }

    // ────────────────────────────────────────
    //  SEARCH / FIND
    // ────────────────────────────────────────

    public bool Search(T data) => SearchRec(Root, data);

    private bool SearchRec(Node<T>? node, T data)
    {
        if (node is null) return false;
        int cmp = data.CompareTo(node.Data);
        return cmp == 0 || (cmp < 0 ? SearchRec(node.Left, data) : SearchRec(node.Right, data));
    }

    /// <summary>
    /// Veriyi arar ve bulduğu node içindeki referansı döndürür (referans tipler için).
    /// </summary>
    public T? Find(T data) => FindRec(Root, data);

    private T? FindRec(Node<T>? node, T data)
    {
        if (node is null) return default;
        int cmp = data.CompareTo(node.Data);
        if (cmp == 0) return node.Data;
        return cmp < 0 ? FindRec(node.Left, data) : FindRec(node.Right, data);
    }

    // ────────────────────────────────────────
    //  TRAVERSAL
    // ────────────────────────────────────────

    public void InOrderTraversal(Action<T> action) => InOrderRec(Root, action);
    private void InOrderRec(Node<T>? node, Action<T> action)
    {
        if (node is null) return;
        InOrderRec(node.Left, action);
        action(node.Data);
        InOrderRec(node.Right, action);
    }

    public void PreOrderTraversal(Action<T> action) => PreOrderRec(Root, action);
    private void PreOrderRec(Node<T>? node, Action<T> action)
    {
        if (node is null) return;
        action(node.Data);
        PreOrderRec(node.Left, action);
        PreOrderRec(node.Right, action);
    }

    public void PostOrderTraversal(Action<T> action) => PostOrderRec(Root, action);
    private void PostOrderRec(Node<T>? node, Action<T> action)
    {
        if (node is null) return;
        PostOrderRec(node.Left, action);
        PostOrderRec(node.Right, action);
        action(node.Data);
    }

    // ────────────────────────────────────────
    //  METRICS
    // ────────────────────────────────────────

    public int GetHeight() => GetHeightRec(Root);
    private int GetHeightRec(Node<T>? node)
    {
        if (node is null) return 0;
        return 1 + Math.Max(GetHeightRec(node.Left), GetHeightRec(node.Right));
    }

    public int GetNodeCount() => GetNodeCountRec(Root);
    private int GetNodeCountRec(Node<T>? node)
    {
        if (node is null) return 0;
        return 1 + GetNodeCountRec(node.Left) + GetNodeCountRec(node.Right);
    }

    public bool IsEmpty => Root is null;

    /// <summary>
    /// Tüm alt-ağaçların yükseklik farkının ≤1 olup olmadığını kontrol eder.
    /// </summary>
    public bool IsBalanced() => CheckBalancedRec(Root) != -1;
    private int CheckBalancedRec(Node<T>? node)
    {
        if (node is null) return 0;
        int leftH = CheckBalancedRec(node.Left);
        if (leftH == -1) return -1;
        int rightH = CheckBalancedRec(node.Right);
        if (rightH == -1) return -1;
        if (Math.Abs(leftH - rightH) > 1) return -1;
        return 1 + Math.Max(leftH, rightH);
    }

    // ────────────────────────────────────────
    //  RANGE QUERY
    // ────────────────────────────────────────

    public void ListBetween(T start, T end, Action<T> action)
        => ListBetweenRec(Root, start, end, action);

    private void ListBetweenRec(Node<T>? node, T start, T end, Action<T> action)
    {
        if (node is null) return;
        if (start.CompareTo(node.Data) < 0)
            ListBetweenRec(node.Left, start, end, action);
        if (start.CompareTo(node.Data) <= 0 && end.CompareTo(node.Data) >= 0)
            action(node.Data);
        if (end.CompareTo(node.Data) > 0)
            ListBetweenRec(node.Right, start, end, action);
    }

    // ────────────────────────────────────────
    //  UTILITIES
    // ────────────────────────────────────────

    public List<T> ToSortedList()
    {
        var list = new List<T>(GetNodeCount());
        InOrderTraversal(list.Add);
        return list;
    }

    /// <summary>
    /// Sıralı listeden O(n) dengeli BST oluşturur.
    /// Düğümleri doğrudan bağlar — yeniden INSERT çağırmaz.
    /// FIX: Eski BuildBalancedTree'deki O(n²) ve dengesizlik hatası burada giderildi.
    /// </summary>
    public static BinarySearchTree<T> BuildBalanced(List<T> sortedList)
    {
        var tree = new BinarySearchTree<T>();
        tree.Root = BuildBalancedNode(sortedList, 0, sortedList.Count - 1);
        return tree;
    }

    private static Node<T>? BuildBalancedNode(List<T> list, int start, int end)
    {
        if (start > end) return null;
        int mid = (start + end) / 2;
        return new Node<T>(list[mid])
        {
            Left = BuildBalancedNode(list, start, mid - 1),
            Right = BuildBalancedNode(list, mid + 1, end)
        };
    }

    // ────────────────────────────────────────
    //  IEnumerable<T> — LINQ desteği (in-order)
    // ────────────────────────────────────────

    public IEnumerator<T> GetEnumerator() => InOrderIterator(Root).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<T> InOrderIterator(Node<T>? node)
    {
        if (node is null) yield break;
        foreach (var item in InOrderIterator(node.Left)) yield return item;
        yield return node.Data;
        foreach (var item in InOrderIterator(node.Right)) yield return item;
    }
}
