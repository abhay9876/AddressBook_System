/*Refactor to add multiple Address Book to the System. Each Address Book has a unique Name - 
Use Console to add new Address Book - Maintain Dictionary of Address Book Name to Address Book*/


namespace AddressBookSystem
{
    class AddressDictionary
    {
        Dictionary<string, AddressBook> addressBooks = new Dictionary<string, AddressBook>();

        // UC -9
        Dictionary<string, List<Contacts>> cityMap = new Dictionary<string, List<Contacts>>();
        Dictionary<string, List<Contacts>> stateMap = new Dictionary<string, List<Contacts>>();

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


        /*Ability to view Persons by City or State Maintain Dictionary of City and Person as well as State and Person 
        Use Collection Library to maintain Dictionary*/
        public void AddPersonToMaps(Contacts person)
        {
            // City
            if (!cityMap.ContainsKey(person.City))
                cityMap[person.City] = new List<Contacts>();

            cityMap[person.City].Add(person);

            // State
            if (!stateMap.ContainsKey(person.State))
                stateMap[person.State] = new List<Contacts>();

            stateMap[person.State].Add(person);
        }

        public void ViewByCity(string city)
        {
            if (cityMap.ContainsKey(city))
            {
                foreach (var p in cityMap[city])
                    Console.WriteLine(p.First + " " + p.Last);
            }
            else
            {
                Console.WriteLine("Persons Not Found...");
            }
        }

        public void ViewByState(string state)
        {
            if (stateMap.ContainsKey(state))
            {
                foreach (var p in stateMap[state])
                    Console.WriteLine(p.First + " " + p.Last);
            }
            else
            {
                Console.WriteLine("Persons Not Found...");
            }
        }

        /*Ability to get number
            of contact persons i.e. count by City or State - Search Result will show count by city and by state*/

        public void CountByCity(string city)
        {
            if (cityMap.ContainsKey(city))
            {
                int count = cityMap[city].Count;
                Console.WriteLine("Total persons in : " + city + " --->  " + count);
            }
            else
            {
                Console.WriteLine("Persons Not Found...");
            }
        }

        public void CountByState(string state)
        {
            if (stateMap.ContainsKey(state))
            {
                int count = stateMap[state].Count;
                Console.WriteLine("Total persons in : " + state + " ---> " + count);
            }
            else
            {
                Console.WriteLine("Persons Not Found...");
            }
        }


    }
}