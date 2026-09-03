
using System;

public interface Button
{
    void show();
}



public class WindowsButton : Button
{
    public void show()
    {
        Console.WriteLine("Windows B");
    }
}

public class LinuxButton : Button
{
    public void show()
    {
        Console.WriteLine("Linux B");
    }
}


public interface Factory
{
    Button createButton();
}

public class WindowsFact : Factory
{
    public Button createButton()
    {
        return new WindowsButton();
    }
}

public class LinuxFact : Factory
{
    public Button createButton()
    {
        return new LinuxButton();
    }

    
}

public class Ex9
{
    public static void Main()
    {
        Factory factory =
            new WindowsFact();

        Button button =
            factory.createButton();
        button.show();
    }
}
