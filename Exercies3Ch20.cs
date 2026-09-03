using System;
using System.Collections.Generic;

public class Student : IComparable<Student>
{
    public string fullname { get; set; }

    public double mark { get; set; }

    public Student(
        string name,
,
        double mark)
    {
        fullname = name;
        mark = mark;
    }
    public int CompareTo(Student s)
    {
        return this.Mark.CompareTo(s.Mark);
    }

    public override string ToString()
    {
        return fullname +
               Mark;
    }
}

public class Ex3
{
    public static void Main()
    {
        Student[] students =
        {
        
          new Student("Noor Ali", 79),
            new Student("Yousef Omar", 95),
            new Student("Maya Samir", 67),
            new Student("Khaled Nasser", 83),
            new Student("Rami Fares", 55)
        };

        Array.Sort(students);

        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }
    }
}

// المطلوب هنا عندنا Array فيها 10 طلاب، وكل طالب عنده Mark، ونريد ترتيب الطلاب تصاعديًا حسب العلامة.
// وهذا يجبرنا على كتابة method اسمها CompareTo().

// داخل CompareTo نقارن علامة الطالب الأول مع علامة الطالب الثاني:
// إذا كانت العلامة أصغر يرجع رقم سالب، وإذا كانت أكبر يرجع رقم موجب، وإذا كانت متساوية يرجع صفر.
// وبعدها عندما نكتب:
// سيستخدم Array.Sort الـCompareTo الموجود داخل Student، وبالتالي يرتب الطلاب حسب العلامة من الأصغر إلى الأكبر.