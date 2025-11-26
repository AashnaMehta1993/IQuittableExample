using System;

class Program
{
    static void Main(string[] args)
    {
        // Create an Employee object
        Employee employee1 = new Employee()
        {
            FirstName = "John",
            LastName = "Doe"
        };

        // Use polymorphism: treat employee1 as IQuittable
        IQuittable quittableEmployee = employee1;

        // Call the Quit method through the interface reference
        quittableEmployee.Quit();

        // Keep console window open
        Console.ReadLine();
    }
}
