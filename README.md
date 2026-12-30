# Number Guesser

[![Tests](https://github.com/CTTDuy/NumberGuesser/actions/workflows/tests.yml/badge.svg?branch=master)](https://github.com/CTTDuy/NumberGuesser/actions/workflows/tests.yml?query=branch%3Amaster)

A console game in C#: guess a number from 1 to 10, with a hint after each wrong guess.

```bash
dotnet run --project NumberGuesser
dotnet test
```

Needs the .NET 10 SDK.

## History

I wrote the first version in June 2020, following Brad Traversy's "Build a C# .NET Application in 60 Minutes" on YouTube. In December 2026 I went back and:

- fixed a bug: the game said "between 1 and 10" but could never pick 10
- added higher and lower hints and a count of tries
- made it ask again after an answer other than Y or N, instead of quitting
- moved it from .NET Framework, which only runs on Windows, to .NET 10
- added tests
