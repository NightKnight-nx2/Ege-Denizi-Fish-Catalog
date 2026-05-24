using Project3.DataStructures;
using Xunit;

namespace Project3.Tests.DataStructures;

public class BinarySearchTreeTests
{
    // ────────────────────────────────────────
    //  INSERT testleri
    // ────────────────────────────────────────

    [Fact]
    public void Insert_SingleElement_TreeNotEmpty()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(10);
        Assert.False(bst.IsEmpty);
        Assert.Equal(1, bst.GetNodeCount());
    }

    [Fact]
    public void Insert_MultipleElements_CorrectCount()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = [5, 3, 7, 1, 4, 6, 8];
        foreach (var v in values) bst.Insert(v);
        Assert.Equal(7, bst.GetNodeCount());
    }

    [Fact]
    public void Insert_DuplicateValue_NotInserted()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5);
        bst.Insert(5);
        bst.Insert(5);
        Assert.Equal(1, bst.GetNodeCount());
    }

    // ────────────────────────────────────────
    //  IN-ORDER traversal testleri
    // ────────────────────────────────────────

    [Fact]
    public void InOrder_ProducesSortedSequence()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = [5, 3, 7, 1, 4, 6, 8];
        foreach (var v in values) bst.Insert(v);

        var result = new List<int>();
        bst.InOrderTraversal(result.Add);

        Assert.Equal(new[] { 1, 3, 4, 5, 6, 7, 8 }, result);
    }

    [Fact]
    public void IEnumerable_ProducesSortedSequence()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = [5, 3, 7, 1, 4, 6, 8];
        foreach (var v in values) bst.Insert(v);

        var result = bst.ToList(); // LINQ
        Assert.Equal(new[] { 1, 3, 4, 5, 6, 7, 8 }, result);
    }

    // ────────────────────────────────────────
    //  SEARCH testleri
    // ────────────────────────────────────────

    [Fact]
    public void Search_ExistingElement_ReturnsTrue()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(10); bst.Insert(5); bst.Insert(15);
        Assert.True(bst.Search(5));
    }

    [Fact]
    public void Search_NonExistingElement_ReturnsFalse()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(10); bst.Insert(5);
        Assert.False(bst.Search(99));
    }

    // ────────────────────────────────────────
    //  DELETE testleri
    // ────────────────────────────────────────

    [Fact]
    public void Delete_LeafNode_RemovedSuccessfully()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5); bst.Insert(3); bst.Insert(7);
        bst.Delete(3);
        Assert.False(bst.Search(3));
        Assert.Equal(2, bst.GetNodeCount());
    }

    [Fact]
    public void Delete_NodeWithOneChild_RemovedSuccessfully()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5); bst.Insert(3); bst.Insert(2);
        bst.Delete(3); // 3'ün sol çocuğu 2
        Assert.False(bst.Search(3));
        Assert.True(bst.Search(2));
    }

    [Fact]
    public void Delete_NodeWithTwoChildren_InOrderSuccessorReplaces()
    {
        var bst = new BinarySearchTree<int>();
        int[] values = [5, 3, 7, 1, 4, 6, 8];
        foreach (var v in values) bst.Insert(v);
        bst.Delete(3); // in-order successor = 4
        Assert.False(bst.Search(3));
        Assert.True(bst.Search(4));
        Assert.Equal(6, bst.GetNodeCount());
        // In-order sırası korunmalı
        Assert.Equal(new[] { 1, 4, 5, 6, 7, 8 }, bst.ToList());
    }

    [Fact]
    public void Delete_RootNode_TreeStillValid()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5); bst.Insert(3); bst.Insert(7);
        bst.Delete(5);
        Assert.False(bst.Search(5));
        Assert.Equal(2, bst.GetNodeCount());
        Assert.Equal(new[] { 3, 7 }, bst.ToList());
    }

    [Fact]
    public void Delete_NonExistingElement_NoEffect()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(5); bst.Insert(3);
        bst.Delete(99);
        Assert.Equal(2, bst.GetNodeCount());
    }

    // ────────────────────────────────────────
    //  HEIGHT testleri
    // ────────────────────────────────────────

    [Fact]
    public void GetHeight_EmptyTree_ReturnsZero()
    {
        var bst = new BinarySearchTree<int>();
        Assert.Equal(0, bst.GetHeight());
    }

    [Fact]
    public void GetHeight_SingleNode_ReturnsOne()
    {
        var bst = new BinarySearchTree<int>();
        bst.Insert(1);
        Assert.Equal(1, bst.GetHeight());
    }

    [Fact]
    public void GetHeight_WorstCase_LinearChain()
    {
        var bst = new BinarySearchTree<int>();
        // Sıralı ekleme → sağa eğik ağaç (worst case)
        for (int i = 1; i <= 5; i++) bst.Insert(i);
        Assert.Equal(5, bst.GetHeight());
    }

    // ────────────────────────────────────────
    //  BUILD BALANCED testleri
    // ────────────────────────────────────────

    [Fact]
    public void BuildBalanced_SortedList_TreeIsBalanced()
    {
        var sortedList = Enumerable.Range(1, 7).ToList();
        var balanced = BinarySearchTree<int>.BuildBalanced(sortedList);
        Assert.True(balanced.IsBalanced());
        Assert.Equal(3, balanced.GetHeight()); // ⌈log₂(8)⌉ = 3
    }

    [Fact]
    public void BuildBalanced_SortedList_PreservesAllElements()
    {
        var sortedList = Enumerable.Range(1, 15).ToList();
        var balanced = BinarySearchTree<int>.BuildBalanced(sortedList);
        Assert.Equal(15, balanced.GetNodeCount());
        Assert.Equal(sortedList, balanced.ToList());
    }

    [Fact]
    public void BuildBalanced_EmptyList_EmptyTree()
    {
        var balanced = BinarySearchTree<int>.BuildBalanced(new List<int>());
        Assert.True(balanced.IsEmpty);
    }

    // ────────────────────────────────────────
    //  LIST BETWEEN testleri
    // ────────────────────────────────────────

    [Fact]
    public void ListBetween_ValidRange_ReturnsCorrectElements()
    {
        var bst = new BinarySearchTree<int>();
        foreach (var v in new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }) bst.Insert(v);

        var result = new List<int>();
        bst.ListBetween(3, 7, result.Add);
        Assert.Equal(new[] { 3, 4, 5, 6, 7 }, result);
    }

    [Fact]
    public void ListBetween_ExactMatch_ReturnsSingleElement()
    {
        var bst = new BinarySearchTree<int>();
        foreach (var v in new[] { 1, 3, 5, 7 }) bst.Insert(v);
        var result = new List<int>();
        bst.ListBetween(3, 3, result.Add);
        Assert.Equal(new[] { 3 }, result);
    }

    // ────────────────────────────────────────
    //  TO SORTED LIST testleri
    // ────────────────────────────────────────

    [Fact]
    public void ToSortedList_ReturnsAllInAscendingOrder()
    {
        var bst = new BinarySearchTree<string>();
        foreach (var s in new[] { "kefal", "levrek", "barbun", "uskumru" }) bst.Insert(s);
        var result = bst.ToSortedList();
        Assert.Equal(new[] { "barbun", "kefal", "levrek", "uskumru" }, result);
    }
}
