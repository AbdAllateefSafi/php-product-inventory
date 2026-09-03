using System;
using System.Collections.Generic;

public abstract class Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Shape(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public abstract double CalculateArea();
}

public class Rectangle : Shape
{
    public Rectangle(double width, double height)
        : base(width, height)
    {
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }
}


public class Circle : Shape
{
    public Circle(double radius)
        : base(radius, radius)
    {
    }

    public override double CalculateArea()
    {
        return Math.PI * Width * Width;
    }
}

public class Ex5
{
    public static void Main()
    {
        Shape[] Sh =
        {
            new Rectangle(10, 5),
           
            new Circle(5),
            new Rectangle(8, 4),
          
            
        };

        double[] areas =
            new double[Sh.Length];

        for (int i = 0; i < Sh.Length; i++)
        {
            areas[i] =
                Sh[i].CalculateArea();
        }

        for (int i = 0; i < areas.Length; i++)
        {
            Console.WriteLine(areas[i]);
        }
    }
}
// هون التمرين يريد منا تطبيق Abstraction وPolymorphism.

// عملنا Class اسمها Shape وجعلناها abstract لأنها تمثل الشكل بشكل عام، وما بدنا ننشئ Shape مباشرة.

// داخل Shape وضعنا Width وHeight، وعملنا method اسمها CalculateSurface() وجعلناها abstract.

// هذا يعني أن Shape يقول للأشكال التي ترث منه: "كل شكل لازم يكون عنده طريقة لحساب المساحة"، لكنه لا يحدد بنفسه كيف يتم الحساب.

// بعد ذلك عملنا Array من نوع Shape، ولكن وضعنا داخله Rectangle وTriangle وCircle.

// وهذه هي فكرة Polymorphism المهمة: رغم أن الـArray نوعها Shape، كل Object ينفذ CalculateSurface() بالطريقة الخاصة به.