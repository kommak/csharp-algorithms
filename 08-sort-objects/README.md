# Sort objects by two keys

**Topic:** OOP, IComparable

## Problem

Read `n` students, each a name and a grade. Print them sorted by grade descending, then by name ascending. Then print the average grade to two decimal places.

**Input**

```
5
Zaid 88
Ali 95
Omar 88
Layla 72
Basil 95
```

**Expected output**

```
Ali 95
Basil 95
Omar 88
Zaid 88
Layla 72
Average: 87.60
```

## What it tests

The bridge between "can you code" and "do you know object-oriented programming". It wants a real class with private fields, a constructor, `IComparable<T>` and an overridden `ToString`. Solving it with parallel arrays works and scores badly.

## Edge-case inputs

A single student.

- `input-one.txt`

```bash
dotnet run < input-one.txt
```

<details>
<summary>Hints (open only after trying)</summary>

1. Write a `Student` class with `readonly` private fields and public properties.
2. Implement `IComparable<Student>.CompareTo`: grade descending first, then `string.CompareOrdinal` on the name.
3. Override `ToString()` so printing is just `Console.WriteLine(s)`.
4. Remember `CultureInfo.InvariantCulture` on the average.

</details>

## Run

```bash
dotnet run < input.txt
```
