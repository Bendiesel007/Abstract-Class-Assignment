using AbstractClassAssignment;
using System; // Import the System namespace for basic functionalities like Console
using System.Collections.Generic;
using System.Text;

class Program
{
    // Entry point of the console application
    static void Main(string[] args)
    {
        // Instantiate an Employee object
        // Assign values to FirstName and LastName properties
        Employee employee = new Employee
        {
            FirstName = "Sample",
            LastName = "Student"
        };

        // Call the SayName() method to display the employee's name
        employee.SayName();

        // Pause the console so the output remains visible until a key is pressed
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
