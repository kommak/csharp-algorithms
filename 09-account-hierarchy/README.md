# Account hierarchy

**Topic:** Inheritance, polymorphism

## Problem

Design an account system: a base account with a deposit method and a balance; a checking account permitting overdraft up to a limit; and a savings account that forbids overdraft and pays monthly interest. Demonstrate both in `Main`.

(no input — the demonstration is written in Main)

Checking allows the balance to go negative; savings refuses the withdrawal.

## What it tests

A design question rather than an algorithm question. It looks for **encapsulation** (private fields, controlled access), **inheritance**, **polymorphism** (an abstract method behaving differently per subclass) and **exception handling**. If one problem deserves extra preparation, it is this one — it is also the example to talk about in the interview.

<details>
<summary>Hints (open only after trying)</summary>

1. `abstract class Account` with a `protected double balance` and an abstract `Withdraw`.
2. Two subclasses overriding `Withdraw` with different rules, plus an abstract `MonthlyInterest`.
3. Throw `ArgumentException` on a non-positive deposit and catch it in `Main`.
4. Never mutate and print in the same expression — compute into a variable first, because C# defers `ToString()` inside string concatenation.

</details>

## Run

```bash
dotnet run < input.txt
```
