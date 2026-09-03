

using System;
using System.Collections.Generic;

public class Human
{
    private string name1;
    private string name2;

    public Human(string firstname, string lastname)
    {
        this.name1 =firstname ;
        this.name2 = lastname;
    }

    public string firstname
    {
        get { return name1; }
        set { name1 = value; }
    }

    public string lastname
    {
        get { return name2; }
        set { name2 = value; }
    }
}

public class Student : Human
{
    private double mark;

    public Student(
        string firstName,
        string lastName,
        double mark)
        : base(firstName, lastName)
    {
        this.mark = mark;
    }

    public double Mark
    {
        get { return mark; }
        set { mark = value; }
    }
}

public class Worker : Human
{
    private double wage;
    private double hoursWorked;

    public Worker(
        string firstName,
        string lastName,
        double wage,
        double hoursWorked)
        : base(firstName, lastName)
    {
        this.wage = wage;
        this.hoursWorked = hoursWorked;
    }

    public double Wage
    {
        get { return wage; }
        set { wage = value; }
    }

    public double HoursWorked
    {
        get { return hoursWorked; }
        set { hoursWorked = value; }
    }

    public double CalculateWage()
    {
        return wage / hoursWorked;
    }
}

public class Ex2
{
    public static void Main()
    {
        Student student =
            new Student("Ali", "Ahmad", 85);

        Worker worker =
            new Worker("Omar", "Khaled", 800, 160);

        Console.WriteLine(student.firstname);
        Console.WriteLine(student.lastname);
        Console.WriteLine(student.Mark);

        Console.WriteLine(worker.firstname);
        Console.WriteLine(worker.lastname);
        Console.WriteLine(worker.Wage);
        Console.WriteLine(worker.HoursWorked);
        Console.WriteLine(
            worker.CalculateWage());
    }
}


// الفكرة الأساسية هي عمل Class عام اسمه Human يحتوي الأشياء المشتركة بين الإنسان، وهي FirstName وLastName.

// بعد ذلك Student يرث Human ويضيف Mark، وWorker يرث Human ويضيف Wage وHoursWorked.

// استخدمنا private variables مع Properties حتى نطبق Encapsulation.

// واستخدمنا base(firstName, lastName) حتى نستدعي constructor الموجود في Human بدل ما نكرر نفس الكود داخل Student وWorker.
