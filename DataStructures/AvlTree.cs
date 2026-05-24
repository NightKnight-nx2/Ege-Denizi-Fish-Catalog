namespace Project3.DataStructures;

/// <summary>
/// Self-balancing AVL Tree — BinarySearchTree'yi genişletir.
/// Her Insert / Delete sonrası rotasyonlarla |height(left) - height(right)| ≤ 1 garantisi.
/// </summary>
public class AvlTree<T> : BinarySearchTree<T> where T : IComparable<T>
{
    // ────────────────────────────────────────
    //  INSERT
    // ────────────────────────────────────────

    public override void Insert(T data)
    {
        Root = InsertAvl(Root, data);
    }

    private Node<T> InsertAvl(Node<T>? node, T data)
    {
        if (node is null) return new Node<T>(data);

        int cmp = data.CompareTo(node.Data);
        if (cmp < 0)
            node.Left = InsertAvl(node.Left, data);
        else if (cmp > 0)
            node.Right = InsertAvl(node.Right, data);
        else
            return node; // Duplicate — yoksay

        UpdateHeight(node);
        return Balance(node);
    }

    // ────────────────────────────────────────
    //  DELETE
    // ────────────────────────────────────────

    public override void Delete(T data)
    {
        Root = DeleteAvl(Root, data);
    }

    private Node<T>? DeleteAvl(Node<T>? node, T data)
    {
        if (node is null) return null;

        int cmp = data.CompareTo(node.Data);
        if (cmp < 0)
            node.Left = DeleteAvl(node.Left, data);
        else if (cmp > 0)
            node.Right = DeleteAvl(node.Right, data);
        else
        {
            if (node.Left is null) return node.Right;
            if (node.Right is null) return node.Left;

            Node<T> halef = FindMin(node.Right);
            node.Data = halef.Data;
            node.Right = DeleteAvl(node.Right, halef.Data);
        }

        UpdateHeight(node);
        return Balance(node);
    }

    // ────────────────────────────────────────
    //  AVL YARDIMCI METODLAR
    // ────────────────────────────────────────

    private static int NodeHeight(Node<T>? node) => node?.Height ?? 0;

    private static void UpdateHeight(Node<T> node)
    {
        node.Height = 1 + Math.Max(NodeHeight(node.Left), NodeHeight(node.Right));
    }

    private static int BalanceFactor(Node<T> node)
        => NodeHeight(node.Left) - NodeHeight(node.Right);

    /// <summary>
    /// Denge faktörüne göre gerekli rotasyonu uygular.
    /// </summary>
    private static Node<T> Balance(Node<T> node)
    {
        int bf = BalanceFactor(node);

        // Sol ağır
        if (bf > 1)
        {
            // Sol-Sağ durumu: önce sol çocuğu sola döndür
            if (BalanceFactor(node.Left!) < 0)
                node.Left = RotateLeft(node.Left!);
            return RotateRight(node);
        }

        // Sağ ağır
        if (bf < -1)
        {
            // Sağ-Sol durumu: önce sağ çocuğu sağa döndür
            if (BalanceFactor(node.Right!) > 0)
                node.Right = RotateRight(node.Right!);
            return RotateLeft(node);
        }

        return node; // Dengeli
    }

    //      y                 x
    //     / \               / \
    //    x   T3    →      T1   y
    //   / \                   / \
    //  T1  T2               T2  T3
    private static Node<T> RotateRight(Node<T> y)
    {
        Node<T> x = y.Left!;
        Node<T>? t2 = x.Right;

        x.Right = y;
        y.Left = t2;

        UpdateHeight(y);
        UpdateHeight(x);
        return x;
    }

    //      x                   y
    //     / \                 / \
    //    T1   y     →        x   T3
    //        / \            / \
    //       T2  T3         T1  T2
    private static Node<T> RotateLeft(Node<T> x)
    {
        Node<T> y = x.Right!;
        Node<T>? t2 = y.Left;

        y.Left = x;
        x.Right = t2;

        UpdateHeight(x);
        UpdateHeight(y);
        return y;
    }
}
