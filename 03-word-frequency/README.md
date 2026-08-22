# Word frequency

**Topic:** Dictionary, custom comparator

## Problem

Read all input text. Print the three most frequent words with their counts, most frequent first. Break ties alphabetically.

**Input**

```
the quick brown fox jumps over the lazy dog
The dog barks and the fox runs
brown dog
```

**Expected output**

```
the 4
dog 3
brown 2
```

## What it tests

The most commonly examined problem in this family. Two skills at once: a dictionary for counting, and a custom comparator for the two-level sort. The tie-break rule forces a real comparator rather than a default sort.

## Edge-case inputs

All counts equal — the alphabetical tie-break decides the order.

- `input-tie.txt`

```bash
dotnet run < input-tie.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. `Dictionary<string,int>` for the counts; check `ContainsKey` before incrementing.
2. Lowercase each line and split on non-letter characters.
3. Copy the dictionary into a `List<KeyValuePair<string,int>>` and call `.Sort` with a comparison: count descending first, then `string.CompareOrdinal` on the key.

</details>

## Run

```bash
dotnet run < input.txt
```
