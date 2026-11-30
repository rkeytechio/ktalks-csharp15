# C# 15 in 15

Small, runnable examples for a fast, code-first tour of C# 15 and .NET 11,
prepared for Melbourne's local .NET community and the
[Melb.NET User Group](https://www.meetup.com/melb-net-meetup/).

The talk builds on features from previous releases and focuses on the
enhancements and new capabilities available with C# 15 and .NET 11.

> Talk by Randi Ratnayake

## Play along

You need:

- The [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- Your preferred C# editor
- An internet connection for examples that restore NuGet packages

Check your installed SDK:

```powershell
dotnet --version
```

The version should start with `11.`. The .NET 11 SDK uses C# 15 by default when
targeting `net11.0`.

Each example is intentionally small and lives in its own folder. Open
`example.cs`, read the presenter comments, run it, and change the code while we
talk through the feature:

```powershell
dotnet run --file examples/01-file-based-apps/example.cs
```

No solution or project setup is required. Feel free to change values, add cases,
break the code, and adapt each feature to something from your own projects.

## Examples

1. [Improved file-based apps](examples/01-file-based-apps/)
2. [Collection expression arguments](examples/02-collections/)
3. [Extension indexers](examples/03-extension-indexers/)
4. [Labeled `break` and `continue`](examples/04-labeled-break-continue/)
5. [Closed hierarchies](examples/05-closed-hierarchies/)
6. [Non-virtual static interface members](examples/06-non-virtual-static-interface-members/)
7. [Union types](examples/07-union-types/)
8. [Memory safety *(optional preview)*](examples/08-memory-safety/)

Example 08 is intentionally marked as preview. Its `#:` directives enable the
preview syntax used in that file only; it doesn't opt in to the separate updated
caller-obligation rules. The other examples use the default C# 15 language
version.

You can run any example from its folder with the same command:

```powershell
dotnet run --file example.cs
```

## Official documentation

Start with the release overviews:

- [What's new in C# 15 — Microsoft Learn](https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-15)
- [What's new in .NET 11 — Microsoft Learn](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-11/overview)
- [C# language versioning — Microsoft Learn](https://learn.microsoft.com/dotnet/csharp/language-reference/language-versioning)

Read more about each example:

1. [File-based apps](https://learn.microsoft.com/dotnet/core/sdk/file-based-apps)
2. [Collection expressions and `with(...)` arguments](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions#collection-expression-arguments)
3. [Extension members and extension indexers](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/extension#extension-indexers)
4. [Jump statements: `break` and `continue`](https://learn.microsoft.com/dotnet/csharp/language-reference/statements/jump-statements)
5. [The `closed` modifier](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/closed)
6. [Static interface members and runtime support](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/interface#static-interface-members-and-runtime-support)
7. [Union types](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/union)
8. [Updated memory-safety model *(preview)*](https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code#the-updated-memory-safety-model-preview)

## License

MIT
