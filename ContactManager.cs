namespace FIlesProject;

public class ContactManager : IContactManager
{
    public string DesktopPath { get; set; } = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    public string ContactFolder { get; set; } = string.Empty;
    public string ContactFile { get; set; } = string.Empty;

    public ContactManager()
    {
        string contactFolder = Path.Combine(DesktopPath, "Contact Folder");
        ContactFolder = contactFolder;
        // Place Contact.txt inside the current project root directory
        ContactFile = Path.Combine(Directory.GetCurrentDirectory(), "Contact.txt");
    }

// To format the contact details
    private string FormatContact(ContactDetails c)
    {
        return $"{c.Id}|{c.Name}|{c.PhoneNo}|{c.Email}|{c.Address}";
    }

// To parse or read the contact details
    private ContactDetails? ParseContact(string line)
    {
        if (string.IsNullOrWhiteSpace(line)) return null;
        var parts = line.Split('|');
        if (parts.Length < 5) return null;

        if (!int.TryParse(parts[0], out int id)) return null;
        if (!long.TryParse(parts[2], out long phoneNo)) return null;

        return new ContactDetails
        {
            Id = id,
            Name = parts[1],
            PhoneNo = phoneNo,
            Email = parts[3],
            Address = parts[4]
        };
    }

    // Method that gets all contacts from the file
    public List<ContactDetails> GetAllContacts()
    {
        var contacts = new List<ContactDetails>();
        if (!File.Exists(ContactFile))
        {
            return contacts;
        }

        var lines = File.ReadAllLines(ContactFile);
        foreach (var line in lines)
        {
            var contact = ParseContact(line);
            if (contact != null)
            {
                contacts.Add(contact);
            }
        }
        return contacts;
    }

    // Method that gets the next available ID for a new contact
    public int GetNextId()
    {
        var contacts = GetAllContacts();
        if (contacts.Count == 0) return 1;
        return contacts.Max(c => c.Id) + 1;
    }

    // Method that creates a contact
    public void CreateContact(ContactDetails contactDetails)
    {
        if (contactDetails.Id == 0)
        {
            contactDetails.Id = GetNextId();
        }

        string line = FormatContact(contactDetails);
        File.AppendAllText(ContactFile, line + Environment.NewLine);
        Console.WriteLine($"Contact saved successfully to {ContactFile}");
    }

    // Method that updates a contact
    public void UpdateContact(int id, ContactDetails updatedDetails)
    {
        var contacts = GetAllContacts();
        var index = contacts.FindIndex(c => c.Id == id);
        if (index == -1)
        {
            Console.WriteLine($"Dusty here. No Contact with ID {id} found.");
            return;
        }

        updatedDetails.Id = id; // Keep the same ID
        contacts[index] = updatedDetails;

        var lines = contacts.Select(FormatContact);
        File.WriteAllLines(ContactFile, lines);
        Console.WriteLine($"Contact with ID {id} has been updated.");
    }

    // Method to delete contact
    public void DeleteContact(int id)
    {
        var contacts = GetAllContacts();
        var contactToRemove = contacts.FirstOrDefault(c => c.Id == id);
        if (contactToRemove == null)
        {
            Console.WriteLine($"Dusty here. No Contact with ID {id} found.");
            return;
        }

        contacts.Remove(contactToRemove);

        var lines = contacts.Select(FormatContact);
        File.WriteAllLines(ContactFile, lines);
        Console.WriteLine($"Contact with ID {id} has been deleted.");
    }

    // Method to view contact by ID
    public void ViewContactById(int id)
    {
        var contacts = GetAllContacts();
        var contact = contacts.Find(c => c.Id == id); // Utilizing List.Find

        if (contact != null)
        {
            Console.WriteLine("\n--- Contact Found ---");
            Console.WriteLine(contact);
            Console.WriteLine("----------------------");
        }
        else
        {
            Console.WriteLine($"Dusty here. No Contact with ID {id} found.");
        }
    }

    // Method to search contacts by name using LINQ
    public void SearchContactsByName(string name)
    {
        var contacts = GetAllContacts();
        var matches = contacts.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        if (matches.Count > 0)
        {
            Console.WriteLine($"\nFound {matches.Count} matches:");
            foreach (var match in matches)
            {
                Console.WriteLine($"[ID: {match.Id}]\n Name: {match.Name}\n Phone: {match.PhoneNo}\n Email: {match.Email}\n Address: {match.Address}\n----------------------");
            }
        }
        else
        {
            Console.WriteLine($"No contacts found matching '{name}'.");
        }
    }

    // Method to add bulk contacts
    public void AddBulkContacts(List<ContactDetails> contacts)
    {
        int startingId = GetNextId();
        var lines = new List<string>();
        foreach (var contactDetails in contacts)
        {
            contactDetails.Id = startingId++;
            lines.Add(FormatContact(contactDetails));
        }
        File.AppendAllLines(ContactFile, lines);
        Console.WriteLine($"{contacts.Count} contacts added in bulk.");
    }
}
