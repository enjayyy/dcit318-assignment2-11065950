using System;

namespace OOP_demo
{
    class Program
    {
        static void Main(string[] args)
        {
            // Inheritance Example
            Console.WriteLine("Inheritance Example:");
            Animal myAnimal = new Animal();
            Animal myDog = new Dog();
            Animal myCat = new Cat();
            myAnimal.MakeSound();
            myDog.MakeSound();
            myCat.MakeSound();

            // Abstract Class Example
            Console.WriteLine("\nAbstract Class Example:");
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);
            Console.WriteLine($"Circle area: {circle.GetArea():0.00}");
            Console.WriteLine($"Rectangle area: {rectangle.GetArea():0.00}");

            // Interface Example
            Console.WriteLine("\nInterface Example:");
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();
            car.Move();
            bicycle.Move();
        }
    }
}
