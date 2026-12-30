using System;
using System.Collections.Generic;
using System.Text;

namespace AbstractClassAssignment
{
    // Employee class inherits from Person
    // Since Person has an abstract method, Employee must implement it.
    public class Employee : Person
    {
        // Implementation of the abstract SayName() method
        public override void SayName()
        {
            // Output the full name to the console
            Console.WriteLine($"Name: {FirstName} {LastName}");
        }
    }
}