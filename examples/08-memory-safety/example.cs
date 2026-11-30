#!/usr/bin/env -S dotnet --
#:property LangVersion=preview
#:property AllowUnsafeBlocks=true

// =============================================================================
// C# PREVIEW | UPDATED MEMORY SAFETY
// This is optional preview content, not part of the stable C# 15 feature set.
//
// - A pointer's existence isn't the risk; accessing memory through it is.
// - unsafe(expression) marks only the dereference, shrinking the audit area.
// - LangVersion=preview and AllowUnsafeBlocks enable this example.
// - Caller-obligation rules need another feature flag and aren't shown here.
// =============================================================================

int value = 45;
int* pointer = &value; // Creating the pointer is allowed.

Console.WriteLine(unsafe (*pointer)); // Reading through it is unsafe.

// Output: 45
