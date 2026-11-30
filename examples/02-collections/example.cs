// =============================================================================
// C# 15 | COLLECTION EXPRESSION ARGUMENTS
// Collection expressions arrived in C# 12; C# 15 adds with(...) arguments.
//
// - with(...) passes constructor or builder arguments before the items.
// - Useful for capacity, equality comparers, and ordering comparers.
// - Here it reverses a SortedSet; the set also removes the duplicate 1.
// =============================================================================

SortedSet<int> sorted =
[
    with(Comparer<int>.Create((a, b) => b.CompareTo(a))),
    3, 1, 4, 1, 5,
];

Console.WriteLine($"Reverse sorted: {string.Join(", ", sorted)}");

// Output: Reverse sorted: 5, 4, 3, 1
