#!/usr/bin/env -S dotnet --
#:sdk Microsoft.NET.Sdk
#:property TargetFramework=net11.0
#:package Humanizer.Core@3.0.10
#:include TalkInfo.cs

// =============================================================================
// .NET 11 SDK | IMPROVED FILE-BASED APPS
// Started in C# 14/.NET 10; .NET 11 helps small apps grow without a .csproj.
//
// - #: directives keep build settings and NuGet dependencies with the code.
// - #:include, #:ref, and #:project let the app reuse more code.
// - .NET 11 adds reference management, formatting, and AOT output reuse.
// - No solution, project file, or explicit entry point.
//
// SDK/tooling improvement—not a new C# 15 language construct.
// Run it with: dotnet run --file example.cs
// =============================================================================

using Humanizer;

var talk = new TalkInfo("C# 15", TimeSpan.FromMinutes(15));

Console.WriteLine($"{talk.Title} in {talk.Duration.Humanize()}");

// Output: C# 15 in 15 minutes
