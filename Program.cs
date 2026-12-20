using System;

abstract class Animal{
    public abstract void sound();
    public void eat()
    {
        Console.WriteLine("Animal is Eating.");
    }

    public Animal()
    {
        Console.WriteLine("This is the Constructor");
    }
}
class dog : Animal
{
    public override void sound()
    {
        Console.WriteLine("Dog is Barking.");
    }
}

class Program
{
  static void Main()
    {
        dog d = new dog();
        d.sound();
        d.eat();
    }
}
