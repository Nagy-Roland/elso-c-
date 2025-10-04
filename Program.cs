using System;
using System.Collections.Generic;


public class Person
{
    public string firstName { get; set; }
    public string lastName { get; set; }
    public int age { get; set; }
    public string email { get; set; }
    public bool isMarried { get; set; }

    public Address address { get; set; }
    public List<PhoneNumber> phoneNumbers { get; set; }

    public class Address
    {
        public string street { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
    }

    public class PhoneNumber
    {
        public string Type { get; set; }
        public string Number { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var newPerson = new Person
            {
                firstName = "Alice",
                lastName = "Johnson",
                age = 29,
                email = "alice.johnson@example.com",
                isMarried = false,

                address = new Address
                {
                    street = "123 Maple Street",
                    city = "Springfield",
                    state = "IL",
                    postalCode = "62704"
                },

                phoneNumbers = new List<PhoneNumber>
                {
                    new PhoneNumber { Type = "Mobile", Number = "+1-555-123-4567" },

                    new PhoneNumber { Type = "Home", Number = "+1-555-987-6543" }
                }
            };
            Console.WriteLine($"Name: {newPerson.firstName} {newPerson.lastName}");
            Console.WriteLine($"Age: {newPerson.age}");
            Console.WriteLine($"Email: {newPerson.email}");
            Console.WriteLine($"Married: {newPerson.isMarried}");
            Console.WriteLine($"Address: {newPerson.address.street}, {newPerson.address.city}, {newPerson.address.state} {newPerson.address.postalCode}");

            Console.WriteLine("Phone Numbers:");
            foreach (var phone in newPerson.phoneNumbers)
            {
                Console.WriteLine($" - {phone.Type}: {phone.Number}");
            }
            Console.WriteLine($"Employees:{newPerson.firstName}");
        }
    }
}    

