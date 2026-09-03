using System;
using System.Collections.Generic;

public class Animal
{
    public string name { get; set; }
    public int age { get; set; }
    public string gender { get; set; }

    public Animal(
        string name,
        int age,
        string gender)
    {
      this.name = name;
       this. age = age;
       this. gender = gender;
    }

   
    public virtual string makeSound()
    {
        return "صوت الحيوان ";
    }
}

public class dog : Animal
{
    public Dog(
        string name,
        int age,
        string gender)
        : base(name, age, gender)
    {
    }

    public override string makeSound()
    {
        return "howhow";
    }
}

public class Cat : Animal
{
    public Cat(
        string name,
        int age,
        string gender)
        : base(name, age, gender)
    {
    }

    public override string makeSound()
    {
        return "Meow";
    }
}

}

public class Tomcat : Cat
{
    public Tomcat(
        string name,
        int age,
        string gender)
        : base(name, age, gender)
    {
    }

    public override string makeSound()
    {
        return "Meow";
    }
}

public class Ex6
{
    public static void Main()
    {
        Animal[] animals =
        {
            new Dog("Rex", 4, "Male"),
            new Cat("Luna", 3, "Female"),
            new Tomcat("Tom", 5, "Male")
        };

        foreach (Animal animal in animals)
        {
            Console.WriteLine(
                animal.Name + 
                animal.Age +
                animal.makeSound());
        }
    }
}


 

// لذلك عملنا Class أساسي اسمه Animal Name
//Age وGende ووضعنا فيه الخصائص المشتركة.

// عملنا MakeSound() كـvirtual حتى تستطيع الـclasses التي ترث من Animal أن تعمل Override للطريقة.
// بالإضافة إلى ذلك عندنا Kitten وTomcat وهما أنواع من Cat، لذلك عملنا

// في Main عملنا Array من نوع Animal ووضعنا فيه أنواع مختلفة من الحيوانات

// البرنامج يعرف نوع الـObject الحقيقي ويستدعي الـoverride المناسب.

.

