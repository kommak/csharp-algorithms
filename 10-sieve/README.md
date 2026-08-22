# Sieve of Eratosthenes

**Topic:** Number theory

## Problem

Read `n`. Print how many primes are less than or equal to `n`, the largest of them, and the first ten.

**Input**

```
100
```

**Expected output**

```
Count: 25
Largest: 97
First 10: 2 3 5 7 11 13 17 19 23 29
```

## What it tests

Tests whether you reach for the efficient algorithm. Trial division is O(n√n) and times out on large n; the sieve is O(n log log n). Two details: the inner loop starts at i*i, and it must be cast to `long` because `i*i` overflows an int for large i.

## Edge-case inputs

Expect 4 primes, largest 7.

- `input-small.txt`

```bash
dotnet run < input-small.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. A `bool[] composite` of size n+1; index i is prime when `!composite[i]`.
2. For each prime i, mark multiples starting at `(long)i * i`, stepping by i.
3. Collect the primes into a `List<int>` as you find them.

</details>

## Run

```bash
dotnet run < input.txt
```
