using System;
using System.Collections.Generic;

public class Worker : IComparable<Worker>
{
    
    public string Fullname { get; set; }
    public double Wage { get; set; }

    public Worker(
        string name,
        double wage)
    {
        name = Fullname;
        Wage = wage;
    }
    public int CompareTo(Worker W)
    {
        return W.Wage.CompareTo(this.Wage);
    }

    public override string ToString()
    {
        return Fullname + 
               Wage;
    }
}

public class Ex4
{
    public static void Main()
    {
        Worker[] workers =
        {
            new Worker("Yousef Omar", 5000),
            new Worker("Maya Samir", 2700),
            new Worker("Khaled Nasser", 3500),
            new Worker("Rami Fares", 2200)
        };

        Array.Sort(workers);

        foreach (Worker worker in workers)
        {
            Console.WriteLine(worker);
        }
    }
}


// تمرين كن بدل الطلاب عندنا Workers، والمطلوب ترتيب 10 عمال حسب الراتب.

// عملنا Worker يطبق IComparable<Worker> حتى نحدد للـArray كيف تتم مقارنة Worker مع Worker.

// لكن هنا يوجد فرق مهم: المطلوب ترتيب الراتب تنازليًا.

// لو كان this.Wage أكبر من other.Wage، نريد أن يظهر هذا العامل قبل العامل الآخر.
// وبعدها Array.Sort(workers) يستخدم CompareTo ويرتب العمال من أعلى راتب إلى أقل راتب.
