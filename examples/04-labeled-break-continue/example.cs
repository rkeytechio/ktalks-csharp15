#!/usr/bin/env -S dotnet --

// =============================================================================
// C# 15 | LABELED BREAK AND CONTINUE
// Target an enclosing loop directly from inside a nested loop.
//
// - Replaces flag variables and goto when steering nested loops.
// - continue rows skips to the next outer row.
// - break rows exits both loops; unlabeled jumps still target the inner loop.
// - Use sparingly—deep nesting can still be a sign to refactor.
// =============================================================================

int[,] grid =
{
    { 1, -1, 3 },
    { 4, 5, 99 },
    { 7, 8, 9 },
};

rows:

for (int row = 0; row < grid.GetLength(0); row++)
{
    for (int column = 0; column < grid.GetLength(1); column++)
    {
        int value = grid[row, column];

        if (value == -1)
        {
            Console.WriteLine($"Skipping the rest of row {row + 1}");
            continue rows;
        }

        if (value == 99)
        {
            Console.WriteLine($"Found 99 at row {row + 1}, column {column + 1}");
            break rows;
        }
    }
}

// Output:
// Skipping the rest of row 1
// Found 99 at row 2, column 3
