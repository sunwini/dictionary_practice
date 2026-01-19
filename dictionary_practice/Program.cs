namespace dictionary_practice
{
    class PhoneBook
    {
        private Dictionary<string, string> contacts;

        public PhoneBook()
        {
            contacts = new Dictionary<string, string>();
        }

        public void addContact(string phone, string name)
        {
            if (contacts.ContainsKey(phone))
            {
                Console.WriteLine("Phone number already exists.");
            }
            else
            {
                contacts.Add(phone, name);
            }
        }

        public void updateContact(string name, string newName)
        {
            if (!contacts.ContainsValue(name))
            {
                Console.WriteLine("Phone number doesn't exist.");
            }
            else
            {
                contacts.Remove(name);
                contacts.Add(newName, name);
            }
        }

        public void searchContact(string name)
        {
            if (contacts.ContainsValue(name))
            {
                foreach(var item in contacts)
                {
                    if(item.Value == name)
                    {
                        Console.WriteLine(name + " :: " + item.Key);
                    }
                }
            }
        }

        public void removeContact(string name)
        {
            if (contacts.ContainsValue(name))
            {
                foreach (var item in contacts)
                {
                    if (item.Value == name)
                    {
                        contacts.Remove(item.Key);
                    }
                }
            }
        }

        public void showAll()
        {
            foreach (var contact in contacts)
            {
                Console.WriteLine($"Phone number :: {contact.Key}, Name :: {contact.Value}");
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            PhoneBook phoneBook = new PhoneBook();

            phoneBook.addContact("0956783452", "Kenny");
            phoneBook.addContact("0680467392", "Stan");
            phoneBook.addContact("0974567329", "Kyle");
            phoneBook.addContact("0634980372", "Eric");

            phoneBook.showAll();

            phoneBook.searchContact("Stan");
            Console.WriteLine();
            phoneBook.updateContact("Kyle", "Butters");
            Console.WriteLine();
            phoneBook.showAll();
            phoneBook.removeContact("Kenny");
            Console.WriteLine();
            phoneBook.showAll();


        }
    }
}
