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

        }
    }
}