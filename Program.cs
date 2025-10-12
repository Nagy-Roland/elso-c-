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
        public string type { get; set; }
        public string number { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var newPerson = new Person
            {
                firstName = "Cserepes",
                lastName = "Alfred",
                age = 29,
                email = "cserepesalfi@gmail.com",
                isMarried = false,

                address = new Address
                {
                    street = "123 Komenyes Utca",
                    city = "Marosvasarhely",
                    state = "MS",
                    postalCode = "627041"
                },

                phoneNumbers = new List<PhoneNumber>
                {
                    new PhoneNumber { type = "Mobile", number = "+1-555-123-4567" },

                    new PhoneNumber { type = "Home", number = "+1-555-987-6543" }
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
                Console.WriteLine($" - {phone.type}: {phone.number}");
            }
            Console.WriteLine($"Employees:{newPerson.firstName}");
        }
    }
}    

