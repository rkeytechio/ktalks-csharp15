#!/usr/bin/env -S dotnet --

// =============================================================================
// C# 15 | CLOSED HIERARCHIES
// Tell the compiler that a base type has a complete set of direct descendants.
//
// - Direct descendants must be declared in the same assembly.
// - The switch is exhaustive, so it needs no _ catch-all/default arm.
// - Add a direct descendant and the compiler flags affected switches.
// - Closing a public hierarchy is a versioning promise; use it deliberately.
// =============================================================================

PaymentResult result = new Approved("MELB-15");

string message = result switch
{
    Approved(var reference) => $"Approved: {reference}",
    Declined(var reason) => $"Declined: {reason}",
    // No default arm: the closed hierarchy makes this switch exhaustive.
};

Console.WriteLine(message);

public closed record class PaymentResult;
public record class Approved(string Reference) : PaymentResult;
public record class Declined(string Reason) : PaymentResult;

// Output: Approved: MELB-15
