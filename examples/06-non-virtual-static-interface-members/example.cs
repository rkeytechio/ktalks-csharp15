#!/usr/bin/env -S dotnet --

// =============================================================================
// C# 15 | NON-VIRTUAL STATIC INTERFACE MEMBERS
// This is a compiler/runtime compatibility improvement, not new surface syntax.
//
// - Interface implementations date to C# 8; C# 15 improves older targets.
// - Call the helper on the interface type: IMeasurement.ToMeters(...).
// - No instance dispatch; implementers don't implement or override the helper.
// - Instance defaults and static abstract/virtual members still need support.
// - Most useful when a library targets both modern and older runtimes.
// =============================================================================

double meters = IMeasurement.ToMeters(250);

Console.WriteLine($"250 cm = {meters} m");

public interface IMeasurement
{
    public static double ToMeters(double centimeters) => centimeters / 100;
}

// Output: 250 cm = 2.5 m
