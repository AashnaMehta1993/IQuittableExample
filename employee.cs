using System;

// Define an interface IQuittable
public interface IQuittable
{
    // Method signature for Quit (no implementation here)
    void Quit();
}

// Employee class implements the IQuittable interface
public class Employee : IQuittable
{
    // Properties of Employee
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Implement the Quit method from IQuittable
    public void Quit()
    {
        // Example implementation: display a message
        Console.WriteLine($"{FirstName} {LastName} has quit the job.");
    }
}