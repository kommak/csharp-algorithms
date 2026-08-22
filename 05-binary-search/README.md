# Binary search

**Topic:** Divide and conquer

## Problem

Read a sorted array of `n` integers, then `q` queries. For each query print the index of that value in the array, or `-1` if it is absent.

**Input**

```
8
1 3 5 7 9 11 13 15
4
7 1 15 8
```

**Expected output**

```
3
0
7
-1
```

## What it tests

Two details matter: the loop condition is `lo <= hi`, not `<`, and the midpoint should be `lo + (hi - lo) / 2` rather than `(lo + hi) / 2`, which can overflow. Mentioning that overflow detail in the interview is a real credibility signal.

## Edge-case inputs

Queries below and above the whole range.

- `input-notfound.txt`

```bash
dotnet run < input-notfound.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Write `BinarySearch(int[] a, int target)` as its own method returning the index or -1.
2. Numbers here span several lines — use the `ReadAllInts()` helper.
3. Trace it by hand on a 3-element array before running it.

</details>

## Run

```bash
dotnet run < input.txt
```
