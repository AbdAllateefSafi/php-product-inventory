using System;
using System.Collections.Generic;

public abstract class Customer
{
    public string Name { get; set; }

    public Customer(string name)
    {
        Name = name;
    }
}

public class Person : Customer
{
    public Person(string name)
        : base(name)
    {
    }
}

public class Company : Customer
{
    public Company(string name)
        : base(name)
    {
    }
}

public abstract class Account
{
    public Customer customer { get; set; }
    public double balance { get; set; }
    public double interestRate { get; set; }

    public Account(
        Customer customer,
        double balance,
        double interestRate)
    {
        customer = customer;
        balance = balance;
        interestRate = interestRate;
    }

    public abstract double countInterest(int monthscount);

    public virtual void deposit(double amount)
    {
        Balance += amount;
    }
}

public class DepositAccount : Account
{
    public depositAccount(
        Customer customer,
        double balance,
        double interestRate)
        : base(customer, balance, interestRate)
    {
    }

    public void Withdraw(double amount)
    {
        Balance -= amount;
    }

    public override double countInterest(int monthscount)
    {
        if (Balance > 0 && Balance < 1000)
        {
            return 0;
        }

        return monthscount * InterestRate;
    }
}

public class LoanAccount : Account
{
    public LoanAccount(
        Customer customer,
        double balance,
        double interestRate)
         : base(customer, balance, interestRate)
    {
    }

    public override double countInterest(int monthscount)
    {
        if (Customer is Person)
        {
            if (monthscount <= 3)
            {
                return 0;
            }

            return (monthscount - 3) * interestRate;
        }

        if (Customer is Company)
        {
            if (monthscount <= 2)
            {
                return 0;
            }

            return (monthscount - 2) * interestRate;
        }

        return monthscount * interestRate;
    }
}

public class MortgageAccount : Account
{
    public MortgageAccount(
        Customer customer,
        double balance,
        double interestRate)
        : base(customer, balance, interestRate)
    {
    }

    public override double countInterest(int monthscount)
    {
        if (Customer is Person)
        {
            if (monthscount <= 6)
            {
                return 0;
            }

            return (monthscount - 6) * interestRate;
        }

        if (Customer is Company)
        {
            if (monthscount <= 12)
            {
                return monthscount * interestRate / 2;
            }

            return (12 * interestRate / 2) +
                   ((monthscount - 12) * interestRate);
        }

        return monthscount * interestRate;
    }
}

public class Ex8
{
    public static void Main()
    {
        Person P =
            new Person("Ali");

        Company company =
            new Company("ABC");

        DepositAccount deposit =
            new DepositAccount(
                individual,
                2000,
                0.05);

        LoanAccount  =
            new LoanAccount(
                individual,
                5000,
                0.04);

        MortgageAccount mortgage =
            new MortgageAccount(
                company,
                10000,
                0.03);

        deposit.Deposit(500);
        deposit.Withdraw(200);

        Console.WriteLine(
            "deposit" +
            deposit.countInterest(15));

        Console.WriteLine(
            "Loan" +
            loan.countInterest(18));

        Console.WriteLine(
            "Mortgage " +
            mortgage.countInterest(7));
    }
}
