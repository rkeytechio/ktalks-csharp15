#!/usr/bin/env -S dotnet --

// =============================================================================
// ONE VALUE, A FIXED SET OF POSSIBILITIES
// C# 15 | UNION TYPES
// Represent a value that can be exactly one of several listed types.
//
// - Model result-or-error without a base class or hand-written wrapper/tag.
// - Unrelated case types convert implicitly into the union.
// - Switches unwrap the value and must cover every case—no default needed.
// - Closed hierarchies control inheritance; unions compose existing types.
// =============================================================================

BookingResult result = new Ticket("MELB-15");

string message = result switch
{
    Ticket(var code) => $"Booked: {code}",
    BookingError(var reason) => $"Could not book: {reason}",
    // No default arm: both union cases are handled.
};

Console.WriteLine(message);

public union BookingResult(Ticket, BookingError);

public sealed record Ticket(string Code);
public sealed record BookingError(string Reason);

// Output: Booked: MELB-15
