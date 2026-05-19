namespace FIlesProject;

public interface IContactManager
{
    string DesktopPath { get; set; }
    string ContactFolder { get; set; }
    List<ContactDetails> GetAllContacts();
    int GetNextId();
    void CreateContact(ContactDetails contactDetails);
    void UpdateContact(int id, ContactDetails updatedDetails);
    void DeleteContact(int id);
    void ViewContactById(int id);
    void SearchContactsByName(string name);
    void AddBulkContacts(List<ContactDetails> contacts);
}
