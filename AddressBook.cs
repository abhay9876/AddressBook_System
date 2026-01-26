/*Ability to add a new
Contact to Address Book
- Use Console to add person details from
AddressBookMain class
- Use Object Oriented Concepts to manage
relationship between AddressBook and Contact
Person*/

namespace AddressBookSystem
{
    class AddressBook
    {
        public List<Contacts> contact;

        AddressDictionary ad = new AddressDictionary();

        public AddressBook()
        {
            contact = new List<Contacts>();
        }

        public void AddContact()
        {
            Contacts c = new Contacts();
            Console.WriteLine("Enter First Name : ");
            c.First = Console.ReadLine();

            Console.WriteLine("Enter Last Name : ");
            c.Last = Console.ReadLine();

            // UC -7 No Duplcate Entry

            if (contact.Contains(c))
            {
                Console.WriteLine(" Person already exists...");
                return;
            }

            Console.WriteLine("Enter Address : ");
            c.Address = Console.ReadLine();

            Console.WriteLine("Enter City : ");
            c.City = Console.ReadLine();

            Console.WriteLine("Enter State : ");
            c.State = Console.ReadLine();

            Console.WriteLine("Enter Zip : ");
            c.Zip = Console.ReadLine();

            Console.WriteLine("Enter Phone : ");
            c.Phone = Convert.ToInt64(Console.ReadLine());

            Console.WriteLine("Enter Email : ");
            c.Email = Console.ReadLine();

            contact.Add(c);
            ad.AddPersonToMaps(c);

            Console.WriteLine(" Contact Added ...");
        }


        public void EditContact(string name)
        {
            var person = contact.FirstOrDefault(c => c.First == name);
            if (person != null)
            {
                Console.Write("New Phone: ");
                person.Phone = Convert.ToInt64(Console.ReadLine());

                Console.WriteLine("Contact Updated!");

                Console.Write("New Email: ");
                person.Email = Console.ReadLine();

                Console.WriteLine("Contact Updated...");
            }
            else
            {
                Console.WriteLine("Contact Not Found...");
            }
        }

        /*Ability to delete a person using person's name - Use Console to delete a person*/

        public void DeleteContact(string name)
        {
            var person = contact.FirstOrDefault(c => c.First == name);

            if (person != null)
            {
                contact.Remove(person);
                Console.WriteLine("Contact Deleted...");
            }
            else
            {
                Console.WriteLine("Contact Not Found...");
            }
        }


        /*Ability to add multiple
     person to Address Book
     - Use Console to add person details one at a time
     - Use Collection Class to maintain multiple
     contact persons in Address Book*/
        public void AddMultipleContact()
        {
            while (true)
            {
                Contacts c = new Contacts();

                Console.WriteLine("Enter First Name : ");
                c.First = Console.ReadLine();

                Console.WriteLine("Enter Last Name : ");
                c.Last = Console.ReadLine();

                if (contact.Contains(c))
                {
                    Console.WriteLine(" Person already exists...");
                    return;
                }

                Console.WriteLine("Enter Address : ");
                c.Address = Console.ReadLine();

                Console.WriteLine("Enter City : ");
                c.City = Console.ReadLine();

                Console.WriteLine("Enter State : ");
                c.State = Console.ReadLine();

                Console.WriteLine("Enter Zip : ");
                c.Zip = Console.ReadLine();

                Console.WriteLine("Enter Phone : ");
                c.Phone = Convert.ToInt64(Console.ReadLine());

                Console.WriteLine("Enter Email : ");
                c.Email = Console.ReadLine();

                contact.Add(c);
                ad.AddPersonToMaps(c);
                Console.WriteLine(" Contact Added ...");
                Console.Write("Do you want to add another person ? (Y/N): ");
                string choice = Console.ReadLine().ToUpper();

                if (choice != "Y")
                    break;
            }
        }

        /*Ability to sort the entries in the address book alphabetically by Person’s name - Use Console to sort person details by name 
        - Use Collection Library for Sorting
        - Override toString method to finally Print Person Entry in
        Concole*/

        public void SortByName()
        {
            contact.Sort((p1, p2) => p1.First.CompareTo(p2.First));

            Console.WriteLine("Contacts sorted by Name: ");

            foreach (var person in contact)
            {
                Console.WriteLine(person); // ToString() will Call Automatically
            }
        }


        public void SortByCity()
        {
            contact.Sort((a, b) => a.City.CompareTo(b.City));

            Console.WriteLine("Sorted by City:");
            foreach (var p in contact)
                Console.WriteLine(p);
        }

        public void SortByState()
        {
            contact.Sort((a, b) => a.State.CompareTo(b.State));

            Console.WriteLine("Sorted by State:");
            foreach (var p in contact)
                Console.WriteLine(p);
        }

        public void SortByZip()
        {
            contact.Sort((a, b) => a.Zip.CompareTo(b.Zip));

            Console.WriteLine("Sorted by Zip:");
            foreach (var p in contact)
                Console.WriteLine(p);
        }



    }
}