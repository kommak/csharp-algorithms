# Spiral matrix

**Topic:** 2D arrays

## Problem

Read an `R × C` matrix and print its elements in clockwise spiral order, space-separated on one line.

**Input**

```
3 4
1 2 3 4
5 6 7 8
9 10 11 12
```

**Expected output**

```
1 2 3 4 8 12 11 10 9 5 6 7
```

## What it tests

Pure 2D-array index discipline: four boundaries shrinking inwards. Guards are needed before the two reverse passes, or a single-row or single-column matrix prints elements twice.

## Edge-case inputs

A single row and a single column — these break naive implementations.

- `input-row.txt`
- `input-col.txt`

```bash
dotnet run < input-row.txt
dotnet run < input-col.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Track `top`, `bottom`, `left`, `right` and loop while `top <= bottom && left <= right`.
2. After the leftward and upward passes, check the boundaries are still valid before running them.
3. Test the 1×5 and 4×1 inputs — if either duplicates a value, the guards are missing.

</details>

## Run

```bash
dotnet run < input.txt
```
