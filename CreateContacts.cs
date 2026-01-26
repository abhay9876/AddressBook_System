/*Ability to create a Contacts in Address
Book with first and last names, address,
city, state, zip, phone number and
email...
- Program is written using IDE like Visual Studio
- Every UC is in a separate Git Branch and then merged with main
- Naming Convention, Indentation, etc Code Hygiene will be checked during
Review
- Git Check In Comments and Version History will be monitored*/


using System;

namespace AddressBookSystem
{
    public class Contacts
    {
        public string First { get; set; }
        public string Last { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public long Phone { get; set; }
        public string Email { get; set; }


        public void DisplayDetails()
        {
            Console.WriteLine($"First Name : {First}");
            Console.WriteLine($"Last Name : {Last}");
            Console.WriteLine($"Address : {Address}");
            Console.WriteLine($"City : {City}");
            Console.WriteLine($"State : {State}");
            Console.WriteLine($"Zip : {Zip}");
            Console.WriteLine($"Phone : {Phone}");
            Console.WriteLine($"Email : {Email}");

        }

        public override string ToString()
        {
            return First + " " + Last + " , " + Address + " , " + City + " , " + State + " , " + Zip + " , " + Phone + " , " + Email;
        }

    }
}