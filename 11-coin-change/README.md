# Coin change

**Topic:** Dynamic programming

## Problem

Given a target amount and a set of coin denominations, find the minimum number of coins summing exactly to the target, or `-1` if it is impossible.

**Input**

```
11 3
1 5 7
```

**Expected output**

```
3
```

## What it tests

The gentlest introduction to dynamic programming, and a realistic ceiling for this exam. Build up answers for every amount from 0 to the target. Watch the sentinel: adding 1 to `int.MaxValue` overflows to a negative number, so check for it before adding.

## Edge-case inputs

Expect `-1` and `0`.

- `input-impossible.txt`
- `input-zero.txt`

```bash
dotnet run < input-impossible.txt
dotnet run < input-zero.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. `best[0] = 0`; every other amount starts at a sentinel meaning "unreachable".
2. For each amount, try every coin that fits and take the best reachable result plus one.
3. Check `best[amount - c] != IMPOSSIBLE` *before* adding 1 to it.

</details>

## Run

```bash
dotnet run < input.txt
```
