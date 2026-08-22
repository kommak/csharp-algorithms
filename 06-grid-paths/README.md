# Grid paths

**Topic:** Recursion, memoisation

## Problem

Given a grid of `R` rows and `C` columns, count the distinct paths from the top-left corner to the bottom-right corner, moving only right or down.

**Input**

```
16 16
```

**Expected output**

```
601080390
```

## What it tests

Tests whether you understand recursion *and* why naive recursion is too slow. Without the memo table this is exponential; with it, O(R·C). Note the return type is `long` — a 16×16 grid already gives 601,080,390.

## Edge-case inputs

Expect `6` and `120`.

- `input-small.txt`
- `input-rect.txt`

```bash
dotnet run < input-small.txt
dotnet run < input-rect.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Base case: on the top row or leftmost column there is exactly one path.
2. Cache results in a `long[,]` initialised to -1, and check the cache before recursing.
3. Run the small input first, then the 16×16 — the difference in speed without memoisation is the lesson.

</details>

## Run

```bash
dotnet run < input.txt
```
