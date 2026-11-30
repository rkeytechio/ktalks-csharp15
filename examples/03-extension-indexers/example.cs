#!/usr/bin/env -S dotnet --

// =============================================================================
// EXTENDING THE WAY, WE EXTEND
// C# 15 | EXTENSION INDEXERS
// Extension methods are long-established; blocks came in C# 14; indexers are new.
//
// - Add natural [] access to a type you don't own.
// - A real instance indexer wins; the extension is the fallback.
// - numbers[2] uses ElementAt(2), then * 100 makes our code obvious.
// - Caveat: [] can hide the cost of enumerating an IEnumerable<T>.
// =============================================================================

IEnumerable<int> numbers = Enumerable.Range(1, 10);
int third = numbers[2];

Console.WriteLine($"Third number via extension indexer: {third}");

public static class EnumerableIndexers
{
    extension(IEnumerable<int> sequence)
    {
        public int this[int index] => sequence.ElementAt(index) * 100;
    }
}

// Output: Third number via extension indexer: 300
