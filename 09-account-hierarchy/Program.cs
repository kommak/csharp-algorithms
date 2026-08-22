using System;
using System.Collections.Generic;
using System.Globalization;

class Program
{
    static void Main()
    {
        var accounts = new List<Account>();
        // TODO: add a CheckingAccount and a SavingsAccount, then exercise both

        foreach (var a in accounts)
        {
            // TODO: deposit, print state, withdraw, print interest, print state again
        }
    }
}

// TODO: implement this hierarchy
abstract class Account
{
    // private readonly owner, protected double balance
    // Deposit(double) — throws ArgumentException if amount <= 0
    // abstract bool Withdraw(double)
    // abstract double MonthlyInterest()
    // override ToString()
}

// class CheckingAccount : Account  — overdraft up to a limit, no interest
// class SavingsAccount  : Account  — no overdraft, pays monthly interest
