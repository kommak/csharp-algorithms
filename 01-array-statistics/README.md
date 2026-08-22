# Array statistics

**Topic:** Input/output, arrays

## Problem

Read `n`, then `n` integers. Print the sum, minimum, maximum and average of the values, the average to two decimal places.

**Input**

```
6
4 -2 9 9 0 3
```

**Expected output**

```
Sum: 23
Min: -2
Max: 9
Average: 3.83
```

## What it tests

Exists to check that you can read input and loop. The detail worth noticing is `long sum` — with many large values an `int` would overflow.

## Edge-case inputs

A single element, and all-negative values.

- `input-single.txt`
- `input-negative.txt`

```bash
dotnet run < input-single.txt
dotnet run < input-negative.txt
```

## Run

```bash
dotnet run < input.txt
```
