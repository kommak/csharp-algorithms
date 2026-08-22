# Palindrome check

**Topic:** Strings, two pointers

## Problem

For each line of input, print `YES` if it reads the same forwards and backwards ignoring case, spaces and punctuation. Otherwise print `NO`.

**Input**

```
A man, a plan, a canal: Panama
Hello World
Was it a car or a cat I saw?
12321
```

**Expected output**

```
YES
NO
YES
YES
```

## What it tests

Two-pointer technique. The trap is the cleaning step — comparing the raw string fails on "A man, a plan, a canal: Panama".

## Edge-case inputs

A single character, a blank line, and a two-character non-palindrome.

- `input-empty.txt`

```bash
dotnet run < input-empty.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Build a cleaned string first (letters and digits only, lowercased), then compare from both ends inwards.
2. `char.IsLetterOrDigit(c)` and `char.ToLower(c)` do the filtering.
3. Use a `StringBuilder` to build the cleaned string, not repeated `+=`.

</details>

## Run

```bash
dotnet run < input.txt
```
