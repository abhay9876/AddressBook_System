using System;
namespace AddressBookSystem
{
    class AddressBookSystemBuild
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=============  Welcome to Address Book =============");


            // UC -2
            AddressBook book = new AddressBook();
            book.AddContact();

            // UC -3
            Console.WriteLine("Enter The Person First Name Which Details You Want to Edit");
            string first = Console.ReadLine();
            book.EditContact(first);

            // UC -4
            Console.WriteLine("Enter The Person First Name Which Details You Want to Delete");
            string name = Console.ReadLine();
            book.DeleteContact(name);

            // UC -5
            book.AddMultipleContact();

            // UC -6
            AddressDictionary dict = new AddressDictionary();
            dict.AddAddressBook();

            // UC -8
            Console.Write("Enter City: ");
            string city = Console.ReadLine();
            dict.SearchByCity(city);

            Console.Write("Enter State: ");
            string state = Console.ReadLine();
            dict.SearchByState(state);



            // UC -9
            Console.Write("Enter City: ");
            string c = Console.ReadLine();
            dict.ViewByCity(c);

            Console.Write("Enter State: ");
            string s = Console.ReadLine();
            dict.ViewByState(s);


            // UC -10
            Console.Write("Enter City to get count: ");
            string c1 = Console.ReadLine();
            dict.CountByCity(c1);

            Console.Write("Enter State to get count: ");
            string s1 = Console.ReadLine();
            dict.CountByState(s1);


            // UC -11
            book.SortByName();


            // UC -12
            book.SortByCity();
            book.SortByState();
            book.SortByZip();




        }
    }
}