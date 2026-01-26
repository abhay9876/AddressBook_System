/*Refactor to add multiple Address Book to the System. Each Address Book has a unique Name - 
Use Console to add new Address Book - Maintain Dictionary of Address Book Name to Address Book*/


namespace AddressBookSystem
{
    class AddressDictionary
    {
        Dictionary<string, AddressBook> addressBooks = new Dictionary<string, AddressBook>();

        public void AddAddressBook()
        {
            Console.Write("Enter Address Book Name: ");
            string name = Console.ReadLine();

            if (addressBooks.ContainsKey(name))
            {
                Console.WriteLine("Address Book Already Exist...");
                return;
            }

            AddressBook book = new AddressBook();
            addressBooks.Add(name, book);

            Console.WriteLine($"Address Book '{name}' Added to Dictionary ...");
        }

        public AddressBook GetAddressBook(string name)
        {
            if (addressBooks.ContainsKey(name))
            {
                return addressBooks[name];
            }

            Console.WriteLine("Address Book Not found.");
            return null;
        }


        /*Ability to search Person in a City or State across the multiple Address
Book - Search Result can show multiple person in the city or state*/

        public void SearchByCity(string city)
        {
            bool found = false;

            foreach (var book in addressBooks.Values)
            {
                foreach (var person in book.contact)
                {
                    if (person.City.Equals(city, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(person.First + " " + person.Last + "  :  " + person.City);
                        found = true;
                    }
                }
            }

            if (!found)
            {
                Console.WriteLine("Person Not Found ...");
            }
        }

        public void SearchByState(string state)
        {
            bool found = false;

            foreach (var book in addressBooks.Values)
            {
                foreach (var person in book.contact)
                {
                    if (person.State.Equals(state, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine(person.First + " " + person.Last + " : " + person.State);
                        found = true;
                    }
                }
            }

            if (!found)
                Console.WriteLine("Person Not Found ...");
        }
    }
}