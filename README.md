# csharp-algorithms

Algorithm practice in C#, written while preparing for the entrance examination of the
**Computer Science MSc** at the Faculty of Informatics, Eötvös Loránd University.

I have twelve years of professional experience building mobile and web systems in Dart
(Flutter) and PHP (Laravel). C# is new to me, so this repository is where I work through
classic algorithm and data-structure problems in it — one small console project per problem,
each reading from standard input and writing to standard output.

## Structure

Each folder is a self-contained `dotnet` console project:

```
NN-problem-name/
├── Program.cs          the solution
├── README.md           problem statement, approach, complexity
├── input.txt           sample input
└── input-*.txt         edge-case inputs
```

## Running a problem

```bash
cd 01-array-statistics
dotnet run < input.txt
```

Feeding input from a file rather than typing it makes testing edge cases quick:

```bash
dotnet run < input-single.txt
dotnet run < input-negative.txt
```

## Progress

| # | Problem | Topic | Status |
|---|---------|-------|--------|
| 01 | Array statistics | I/O, arrays | ✅ |
| 02 | Palindrome check | Strings, two pointers | ⬜ |
| 03 | Word frequency | Dictionary, custom sort | ⬜ |
| 04 | Second largest | Edge cases | ⬜ |
| 05 | Binary search | Divide and conquer | ⬜ |
| 06 | Grid paths | Recursion, memoisation | ⬜ |
| 07 | Spiral matrix | 2D arrays | ⬜ |
| 08 | Sort objects | OOP, IComparable | ⬜ |
| 09 | Account hierarchy | Inheritance, polymorphism | ⬜ |
| 10 | Sieve of Eratosthenes | Number theory | ⬜ |
| 11 | Coin change | Dynamic programming | ⬜ |

## Notes on C# coming from Dart and PHP

Things that caught me out, kept here as a reference:

- **No `Scanner`.** Input is read line by line with `Console.ReadLine()` and split manually.
  Where numbers are spread unpredictably across lines, I read everything into a `Queue<int>` first.
- **Integer division.** `5 / 2` is `2`. Cast before dividing: `(double)sum / n`.
- **Overflow.** `int` stops near 2.1 billion; `i * i` passes it easily. Cast to `long` *before*
  multiplying, not after.
- **Culture.** `ToString("F2")` prints `3,14` under some locales and fails automated graders.
  Pass `CultureInfo.InvariantCulture`.
- **String comparison.** Unlike Java, `==` compares string *content* in C#, so it behaves as
  a Dart or PHP developer expects.

## Requirements

.NET SDK 8.0 or later. If your SDK differs, change `<TargetFramework>` in each `.csproj`.
Check with `dotnet --version`.
