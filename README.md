<div align="center">

# 🐟 Ege Denizi Fish Catalog

### A hands-on exploration of **Binary Search Trees**, **AVL Trees**, and **Trie** data structures in C#

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?style=flat-square&logo=csharp)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![xUnit](https://img.shields.io/badge/Tests-78%20passing-brightgreen?style=flat-square&logo=xunit)](https://xunit.net/)
[![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)](LICENSE)

</div>

---

## 📖 What is This Project?

This is a **C# console application** that manages a catalog of Aegean Sea fish species using three complementary tree data structures built entirely from scratch — no external libraries.

The domain (fish catalog) is intentionally simple. The real subject under study is:

> **How do Binary Search Trees, self-balancing AVL Trees, and Trie prefix trees work — and when should you use each one?**

Each fish record has:
- A **name** → stored in a `Dictionary<string, Fish>` (O(1) lookup) and an `AvlTree<Fish>` (sorted traversal)
- A **description** → each word in the description is indexed into a per-fish `AvlTree<string>` *and* a global `Trie` (prefix search)

---

## 🧠 Technology Under Study

### 1. Binary Search Tree (BST)

The foundational data structure. A BST maintains the **BST property**: for any node, all keys in its left subtree are smaller, and all keys in its right subtree are larger.

```
Insert order: Levrek, Barbun, Uskumru, Kefal, Hamsi

        Levrek
       /      \
    Barbun   Uskumru
      \       /
     Hamsi  Kefal
```

**Key operations:** Insert O(h) · Search O(h) · Delete O(h) · In-order traversal O(n)

**Critical flaw:** When elements are inserted in sorted order, the tree degenerates into a linked list (height = n), making all operations O(n).

### 2. AVL Tree (Self-Balancing BST)

An AVL tree extends the BST by enforcing the **balance invariant**: the height difference between left and right subtrees of any node is at most 1. This is restored after every Insert and Delete via **rotations**.

```
Four rotation cases:
                    
  LL (Right rotate)    LR (Left-Right)    RR (Left rotate)    RL (Right-Left)
      z                    z                   z                    z
     /                    /                     \                    \
    y          →         y         →            y          →         y
   /                      \                      \                  /
  x                         x                     x                x
```

**Guarantee:** Height is always ≤ 1.44 · log₂(n) → all operations are **O(log n)**.

This project uses the AVL tree as the primary sorted container for both the fish catalog and per-fish keyword indexing.

### 3. Trie (Prefix Tree)

A Trie stores strings character-by-character in a tree. Each path from root to a marked node represents a complete word.

```
Words: "levrek", "lezzetli", "lüfer", "balık"

root
├── 'b' → 'a' → 'l' → 'ı' → 'k' ✓  [Levrek, Kefal]
├── 'l' ─┬─ 'e' ─┬─ 'v' → 'r' → 'e' → 'k' ✓  [Levrek]
         │        └─ 'z' → 'z' → 'e' → 't' → 'l' → 'i' ✓
         └─ 'ü' → 'f' → 'e' → 'r' ✓
```

**Key operation:** Prefix search in O(p + k) where p = prefix length, k = number of results.

This enables features like: *"Which fish descriptions contain words starting with 'de'?"*

---

## 🏗️ Architecture

```
Project_3/
├── DataStructures/
│   ├── Node.cs                # Generic tree node with Height (for AVL)
│   ├── BinarySearchTree.cs    # Generic BST: IEnumerable<T>, virtual Insert/Delete
│   ├── AvlTree.cs             # Self-balancing AVL with all 4 rotation cases
│   └── Trie.cs                # Prefix tree for keyword search
├── Models/
│   └── EgeDeniziBalik.cs      # Fish entity: AvlTree<string> for keywords
├── Services/
│   ├── BalikYonetici.cs       # CRUD + search + JSON/CSV export + statistics
│   └── BaliklarIstatistik.cs  # Immutable statistics model
├── UI/
│   └── ConsoleUI.cs           # Colorful 12-option console menu
├── Program.cs                 # Entry point with error handling
├── baliklar.txt               # Sample data (15 Aegean fish)
└── tests/
    └── Project_3.Tests/
        ├── DataStructures/    # BST (25 tests) + AVL (13 tests)
        ├── Models/            # EgeDeniziBalik (17 tests)
        └── Services/          # BalikYonetici (23 tests)
```

---

## 🔬 Data Structure Comparison

| Property | BST (worst case) | BST (average) | AVL Tree | Trie |
|---|---|---|---|---|
| Insert | O(n) | O(log n) | **O(log n)** | O(k) |
| Search | O(n) | O(log n) | **O(log n)** | O(k) |
| Delete | O(n) | O(log n) | **O(log n)** | O(k) |
| Prefix search | ✗ | ✗ | ✗ | **O(p + results)** |
| Sorted traversal | ✓ | ✓ | ✓ | ✓ |
| Space | O(n) | O(n) | O(n) | **O(n · k)** |

*k = key length, p = prefix length*

---

## 🔄 Possible Variations & Applications

The same data structure patterns implemented here can be applied to many real-world domains:

### Drop-in Domain Replacements (same code, different data)
| Domain | BST key | AVL use | Trie use |
|---|---|---|---|
| 📚 Library catalog | Book title / ISBN | Sorted title browsing | Author autocomplete |
| 🏥 Patient records | Patient ID / surname | Age-range queries | Symptom prefix search |
| 🛒 E-commerce | Product name / SKU | Price-range queries | Search bar autocomplete |
| 🗂️ File system | File path | Directory listing | Path completion (`tab`) |
| 📊 Stock market | Ticker symbol | Sorted instrument list | Symbol autocomplete |
| 🌍 GeoNames | City name | Alphabetic browsing | City prefix search |

### Advanced Extensions
- **Red-Black Tree** — Alternative self-balancing BST used in C++ `std::map` and Java `TreeMap`. Fewer rotations than AVL but slightly less strict balance.
- **B-Tree / B+ Tree** — Generalized BST for disk-based storage. Used in databases (PostgreSQL, MySQL indexes) and file systems (NTFS, HFS+).
- **Suffix Tree / Suffix Array** — Extension of Trie for substring search (not just prefix). Used in bioinformatics (DNA sequence search) and text editors.
- **Ternary Search Tree** — Space-efficient Trie for dictionary implementations.
- **Segment Tree / Fenwick Tree** — BST-inspired range query structures used in competitive programming.

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the Application

```bash
git clone https://github.com/YOUR_USERNAME/Project_3.git
cd Project_3
dotnet run --project Project_3.csproj
```

### Run Tests

```bash
dotnet test tests/Project_3.Tests/Project_3.Tests.csproj
```

Expected output:
```
Başarılı! - Başarısız: 0, Başarılı: 78, Atlanan: 0, Toplam: 78
```

---

## 📋 Features

| # | Feature | Description |
|---|---|---|
| 1 | List all fish | In-order AVL traversal → alphabetically sorted |
| 2 | Search by name | O(1) hash table lookup |
| 3 | Add fish | AVL auto-rebalances, Trie updated |
| 4 | Delete fish | AVL delete with rotations |
| 5 | Update description | Keyword tree rebuilt |
| 6 | Letter range filter | `A–M` → first-letter LINQ filter (bug-fixed) |
| 7 | Trie prefix search | `"de"` → `deniz`, `derin`, `değerli` + which fish |
| 8 | Keyword search | Which fish descriptions contain `"lezzetli"`? |
| 9 | Statistics | Depth, balance, avg keywords, min/max |
| 10 | Balanced tree demo | `BuildBalanced` O(n) from sorted list |
| 11 | JSON / CSV export | `System.Text.Json`, UTF-8 encoded |
| 12 | Save to file | Writes back to `baliklar.txt` |

---

## 🧪 Test Coverage

```
Project3.Tests.DataStructures.BinarySearchTreeTests   ████████████ 25 tests
Project3.Tests.DataStructures.AvlTreeTests            ██████       13 tests
Project3.Tests.Models.EgeDeniziBalikTests             ████████     17 tests
Project3.Tests.Services.BalikYoneticiTests            ███████████  23 tests
────────────────────────────────────────────────────────────────────────────
Total                                                              78 tests ✓
```

Notable test cases:
- AVL height bounded by `1.44 · log₂(n)` after 100 random insertions
- All 4 rotation cases (LL, LR, RR, RL) verified individually
- `BuildBalanced` produces a balanced tree in O(n) (vs. old O(n²) bug)
- `ListBetween('B','B')` correctly includes `"Barbun"` (bug regression test)
- Round-trip: save → reload → same data

---

## 🐛 Bugs Fixed (from original code)

| Bug | Severity | Fix |
|---|---|---|
| `BuildBalancedTree` used `InOrderTraversal` to re-insert → O(n²), not balanced | 🔴 Critical | Direct node pointer linking, O(n) |
| `File.ReadAllLines` crash on missing file | 🔴 Critical | `try-catch` + `File.Exists` |
| `Console.ReadLine()?.Trim()` NullRef | 🔴 Critical | Null-safe `?.Trim() ?? ""` |
| `ListBetween('B','B')` excluded `"Barbun"` | 🟡 Medium | First-char LINQ comparison |
| `public` fields on `Node<T>` | 🟡 Medium | Converted to properties |
| No `Search()` or `Delete()` on BST | 🟢 Minor | Added with full AVL override |

---

<br>

---

---

<br>

<div align="center">

# 🐟 Ege Denizi Balık Kataloğu

### C# ile **Binary Search Tree**, **AVL Tree** ve **Trie** veri yapılarının uygulamalı incelemesi

</div>

---

## 📖 Bu Proje Nedir?

Bu proje, Ege Denizi balık türlerini yönetmek için üç tamamlayıcı ağaç veri yapısı kullanan bir **C# konsol uygulamasıdır**. Tüm veri yapıları sıfırdan yazılmıştır — harici kütüphane kullanılmamıştır.

Konu alanı (balık kataloğu) bilinçli olarak basit tutulmuştur. Asıl incelenen şey:

> **Binary Search Tree, self-balancing AVL Tree ve Trie prefix ağaçları nasıl çalışır — ve her biri ne zaman tercih edilmelidir?**

Her balık kaydı şu verileri içerir:
- **Ad** → `Dictionary<string, Balık>` (O(1) erişim) ve `AvlTree<Balık>` (sıralı dolaşım)
- **Açıklama** → Her kelime, balığa ait `AvlTree<string>` ve global `Trie` ile indekslenir

---

## 🧠 İncelenen Teknoloji

### 1. Binary Search Tree (BST)

Temel veri yapısı. BST özelliği: herhangi bir düğüm için sol alt ağaçtaki tüm anahtarlar daha küçük, sağ alt ağaçtakiler daha büyüktür.

**Kritik zayıflık:** Elemanlar sıralı eklendiğinde ağaç bağlı listeye dönüşür (yükseklik = n), tüm işlemler O(n) olur.

### 2. AVL Ağacı (Kendini Dengeleyen BST)

AVL ağacı, herhangi bir düğümün sol ve sağ alt ağaçlarının yükseklik farkının en fazla 1 olması **denge garantisi** ile BST'yi genişletir. Bu garanti, her Insert ve Delete sonrasında **rotasyonlar** aracılığıyla korunur.

**Dört rotasyon durumu:** Sol-Sol (LL), Sol-Sağ (LR), Sağ-Sağ (RR), Sağ-Sol (RL)

**Garanti:** Yükseklik her zaman ≤ 1.44 · log₂(n) → tüm işlemler **O(log n)**.

### 3. Trie (Prefix Ağacı)

Trie, stringleri karakter karakter bir ağaçta saklar. Kök düğümden işaretlenmiş bir düğüme giden her yol, tam bir kelimeyi temsil eder.

**Temel işlem:** `"de"` prefix araması → `deniz`, `derin`, `değerli` + hangi balıkların açıklamasında geçtiği.

Prefix araması O(p + k) — p = prefix uzunluğu, k = sonuç sayısı.

---

## 🏗️ Proje Yapısı

```
Project_3/
├── DataStructures/
│   ├── Node.cs                # Generic ağaç düğümü (Height dahil)
│   ├── BinarySearchTree.cs    # Generic BST: IEnumerable<T>, virtual metodlar
│   ├── AvlTree.cs             # Self-balancing AVL, 4 rotasyon durumu
│   └── Trie.cs                # Prefix araması için kelime ağacı
├── Models/
│   └── EgeDeniziBalik.cs      # Balık modeli: AvlTree<string> ile kelimeler
├── Services/
│   ├── BalikYonetici.cs       # CRUD + arama + JSON/CSV export + istatistik
│   └── BaliklarIstatistik.cs  # Değişmez istatistik modeli
├── UI/
│   └── ConsoleUI.cs           # Renkli 12 menü seçeneği
├── Program.cs                 # Hata yönetimli giriş noktası
├── baliklar.txt               # 15 Ege balığı örnek veri
└── tests/
    └── Project_3.Tests/       # 78 xUnit testi
```

---

## 🔄 Kullanım Alanları ve Varyasyonlar

Bu projede uygulanan veri yapısı kalıpları birçok gerçek dünya senaryosuna uygulanabilir:

### Aynı Kod, Farklı Veri (Drop-in Replacement)

| Alan | BST Anahtarı | AVL Kullanımı | Trie Kullanımı |
|---|---|---|---|
| 📚 Kütüphane kataloğu | Kitap adı / ISBN | Alfabetik listeleme | Yazar autocomplete |
| 🏥 Hasta kayıtları | Hasta kimliği / soyadı | Yaş aralığı sorguları | Semptom prefix araması |
| 🛒 E-ticaret | Ürün adı / SKU | Fiyat aralığı sorguları | Arama çubuğu autocomplete |
| 🗂️ Dosya sistemi | Dosya yolu | Dizin listeleme | Yol tamamlama (Tab tuşu) |
| 📊 Borsa | Hisse kodu | Alfabetik araç listesi | Sembol autocomplete |
| 🌍 Şehir rehberi | Şehir adı | Alfabetik tarama | Şehir prefix araması |

### İleri Düzey Uzantılar

- **Red-Black Tree** — AVL'e alternatif, daha az rotasyon. C++ `std::map` ve Java `TreeMap`'de kullanılır.
- **B-Tree / B+ Tree** — Disk tabanlı depolama için genelleştirilmiş BST. PostgreSQL, MySQL, NTFS'de kullanılır.
- **Suffix Tree / Suffix Array** — Trie'nin uzantısı, prefix değil substring araması. DNA dizi analizinde kullanılır.
- **Segment Tree / Fenwick Tree** — Aralık sorguları için BST'den ilham alan yapılar.
- **Ternary Search Tree** — Sözlük implementasyonları için bellek-verimli Trie.

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Uygulamayı Çalıştır

```bash
git clone https://github.com/YOUR_USERNAME/Project_3.git
cd Project_3
dotnet run --project Project_3.csproj
```

### Testleri Çalıştır

```bash
dotnet test tests/Project_3.Tests/Project_3.Tests.csproj
```

Beklenen çıktı:
```
Başarılı! - Başarısız: 0, Başarılı: 78, Atlanan: 0, Toplam: 78
```

---

## 📋 Özellikler

| # | Özellik | Açıklama |
|---|---|---|
| 1 | Tüm balıkları listele | AVL in-order geçişi → alfabetik sıralı |
| 2 | Ada göre ara | O(1) hash table erişimi |
| 3 | Balık ekle | AVL otomatik yeniden dengeler, Trie güncellenir |
| 4 | Balık sil | AVL silme + rotasyonlar |
| 5 | Açıklama güncelle | Kelime ağacı yeniden inşa edilir |
| 6 | Harf aralığı filtresi | `A–M` → ilk harf LINQ filtresi (bug düzeltildi) |
| 7 | Trie prefix araması | `"de"` → `deniz`, `derin` + hangi balıklarda |
| 8 | Kelimeye göre arama | `"lezzetli"` kelimesini içeren balıklar |
| 9 | İstatistikler | Derinlik, denge, ort. kelime sayısı |
| 10 | Dengeli ağaç demo | `BuildBalanced` O(n) ile sıralı listeden |
| 11 | JSON / CSV export | UTF-8 kodlamalı dışa aktarım |
| 12 | Dosyaya kaydet | `baliklar.txt` dosyasına yazar |

---

## 🧪 Test Kapsamı

```
DataStructures.BinarySearchTreeTests   ████████████  25 test
DataStructures.AvlTreeTests            ██████        13 test
Models.EgeDeniziBalikTests             ████████      17 test
Services.BalikYoneticiTests            ███████████   23 test
──────────────────────────────────────────────────────────
Toplam                                               78 test ✓
```

---

## 🐛 Düzeltilen Hatalar

| Hata | Önem | Düzeltme |
|---|---|---|
| `BuildBalancedTree` O(n²) ve dengesiz ağaç | 🔴 Kritik | Doğrudan düğüm bağlantısı, O(n) |
| Eksik dosyada uygulama çökmesi | 🔴 Kritik | `try-catch` + `File.Exists` |
| `Console.ReadLine()` null referans | 🔴 Kritik | Null-safe `?.Trim() ?? ""` |
| `ListBetween('B','B')` "Barbun"'u dışarıda bırakıyordu | 🟡 Orta | İlk harf LINQ karşılaştırması |
| `Node<T>` public field'lar | 🟡 Orta | Property'e dönüştürüldü |

---

<div align="center">

Made with ❤️ for learning data structures · C# · .NET 8

</div>
