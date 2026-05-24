namespace Project3.DataStructures;

/// <summary>
/// Generic BST / AVL ağaç düğümü.
/// </summary>
public class Node<T> where T : IComparable<T>
{
    public T Data { get; set; }
    public Node<T>? Left { get; set; }
    public Node<T>? Right { get; set; }

    /// <summary>
    /// AVL dengesi için düğüm yüksekliği (yaprak = 1).
    /// </summary>
    public int Height { get; set; }

    public Node(T data)
    {
        Data = data;
        Height = 1;
    }

    public override string ToString() => Data?.ToString() ?? "null";
}
