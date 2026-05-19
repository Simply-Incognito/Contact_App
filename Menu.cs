namespace FIlesProject;

public class Menu
{
    private readonly IContactManager _contactService = new ContactManager();

    public void MainMenu()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Contact Management App ===");
            Console.WriteLine("Choose any option below:");
            Console.WriteLine("1 to create a contact");
            Console.WriteLine("2 to view/search contacts");
            Console.WriteLine("3 to edit your contacts by ID");
            Console.WriteLine("4 to delete contacts by ID");
            Console.WriteLine("5 to add bulk contacts at once");
            Console.WriteLine("9 to exit app");
            Console.Write("Enter your choice: ");

            int option = 0;
            if (!int.TryParse(Console.ReadLine(), out option))
            {
                Console.WriteLine("Invalid input, please try again");
                continue;
            }

            switch (option)
            {
                case 1:
                    CreateContact();
                    break;
                case 2:
                    ViewAndSearchMenu();
                    break;
                case 3:
                    EditContact();
                    break;
                case 4:
                    DeleteContact();
                    break;
                case 5:
                    AddBulkContacts();
                    break;
                case 9:
                    running = false;
                    Console.WriteLine("Exiting the application. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    // Create Contact
    private void CreateContact()
    {
        ContactDetails contactDetails = new();
        Console.WriteLine("\n--- Create New Contact ---");

        Console.Write("Contact name: ");
        contactDetails.Name = Console.ReadLine() ?? string.Empty;

        Console.Write("Email: ");
        contactDetails.Email = Console.ReadLine() ?? string.Empty;

        Console.Write("Address: ");
        contactDetails.Address = Console.ReadLine() ?? string.Empty;

        Console.Write("Phone number: ");
        long phoneNo = 0;
        while (!long.TryParse(Console.ReadLine(), out phoneNo))
        {
            Console.WriteLine("Invalid input, please input a correct phone number");
            Console.Write("Phone number: ");
        }
        contactDetails.PhoneNo = phoneNo;

        _contactService.CreateContact(contactDetails);
        Console.WriteLine("Contact created successfully");
    }

    // View and Search Contacts
    private void ViewAndSearchMenu()
    {
        var contacts = _contactService.GetAllContacts();
        if (contacts.Count == 0)
        {
            Console.WriteLine("\nNo contacts found in the database directory.");
            return;
        }

        Console.WriteLine("\n--- View & Search Menu ---");
        Console.WriteLine("1. View All Contacts");
        Console.WriteLine("2. Find Contact by ID");
        Console.WriteLine("3. Search Contacts by Name");
        Console.Write("Select search option: ");

        int searchChoice;
        if (!int.TryParse(Console.ReadLine(), out searchChoice))
        {
            Console.WriteLine("Invalid selection.");
            return;
        }

        switch (searchChoice)
        {
            case 1:
                Console.WriteLine("\n--- All Contacts ---");
                foreach (var c in contacts)
                {
                    Console.WriteLine($"[ID: {c.Id}] Name: {c.Name}, Phone: {c.PhoneNo}, Email: {c.Email}, Address: {c.Address}");
                }
                break;

            case 2:
                Console.Write("Enter Contact ID to find: ");
                if (int.TryParse(Console.ReadLine(), out int searchId))
                {
                    _contactService.ViewContactById(searchId);
                }
                else
                {
                    Console.WriteLine("Invalid ID.");
                }
                break;

            case 3:
                Console.Write("Enter name search term: ");
                string searchTerm = Console.ReadLine() ?? string.Empty;
                _contactService.SearchContactsByName(searchTerm);
                break;

            default:
                Console.WriteLine("Invalid selection.");
                break;
        }
    }

// Edit Contact 
    private void EditContact()
    {
        Console.Write("\nEnter the ID of the contact you want to update: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        // Check if exists
        var contacts = _contactService.GetAllContacts();
        var existing = contacts.FirstOrDefault(c => c.Id == id);
        if (existing == null)
        {
            Console.WriteLine($"Contact with ID {id} not found.");
            return;
        }

        ContactDetails updatedDetails = new();
        Console.WriteLine($"Editing details for {existing.Name}:");

        Console.Write("New Name (leave blank to keep current name): ");
        string name = Console.ReadLine() ?? string.Empty;
        updatedDetails.Name = string.IsNullOrWhiteSpace(name) ? existing.Name : name;

        Console.Write("New Email (leave blank to keep current email): ");
        string email = Console.ReadLine() ?? string.Empty;
        updatedDetails.Email = string.IsNullOrWhiteSpace(email) ? existing.Email : email;

        Console.Write("New Address (leave blank to keep current address): ");
        string address = Console.ReadLine() ?? string.Empty;
        updatedDetails.Address = string.IsNullOrWhiteSpace(address) ? existing.Address : address;

        Console.Write("New Phone number (leave blank to keep current phone number): ");
        string phoneInput = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(phoneInput))
        {
            updatedDetails.PhoneNo = existing.PhoneNo;
        }
        else
        {
            long phoneNo;
            while (!long.TryParse(phoneInput, out phoneNo))
            {
                Console.WriteLine("Invalid input, please input a correct phone number");
                Console.Write("New Phone number: ");
                phoneInput = Console.ReadLine() ?? string.Empty;
            }
            updatedDetails.PhoneNo = phoneNo;
        }

        _contactService.UpdateContact(id, updatedDetails);
    }

// Remove Contact
    private void DeleteContact()
    {
        Console.Write("\nEnter the ID of the contact you want to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            _contactService.DeleteContact(id);
        }
        else
        {
            Console.WriteLine("Invalid ID.");
        }
    }

    // Add Bulk Contacts
    private void AddBulkContacts()
    {
        Console.WriteLine("\n--- Add Bulk Contacts ---");
        Console.Write("How many contacts do you want to add? ");
        if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
        {
            Console.WriteLine("Invalid count.");
            return;
        }

        var bulkList = new List<ContactDetails>();
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nContact #{i + 1}:");
            ContactDetails contactDetails = new();
            Console.Write("Name: ");
            contactDetails.Name = Console.ReadLine() ?? string.Empty;
            Console.Write("Email: ");
            contactDetails.Email = Console.ReadLine() ?? string.Empty;
            Console.Write("Address: ");
            contactDetails.Address = Console.ReadLine() ?? string.Empty;
            Console.Write("Phone: ");
            long phone;
            while (!long.TryParse(Console.ReadLine(), out phone))
            {
                Console.Write("Invalid phone. Enter again: ");
            }
            contactDetails.PhoneNo = phone;

            bulkList.Add(contactDetails);
        }

        _contactService.AddBulkContacts(bulkList);
    }
}
