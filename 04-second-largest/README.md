# Second largest

**Topic:** Edge cases

## Problem

Read `n` integers. Print the second largest **distinct** value, or `NONE` if there is not one.

**Input**

```
5
3 7 7 2 9
```

**Expected output**

```
7
```

## What it tests

Looks trivial, and that is the point — it is an edge-case trap. Initialising to `0` instead of null breaks on all-negative input, and duplicates of the maximum must not count as second.

## Edge-case inputs

All values equal (expect `NONE`), and all values negative (expect `-5`).

- `input-allsame.txt`
- `input-negative.txt`

```bash
dotnet run < input-allsame.txt
dotnet run < input-negative.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Use `int?` (nullable) for both the largest and second largest, so "not yet seen" is distinct from zero.
2. One pass is enough: update largest, push the old largest down to second, and handle values strictly between them.
3. Test with all values equal before you submit.

</details>

## Run

```bash
dotnet run < input.txt
```
