namespace FIlesProject;

public interface IContactManager
{
    string DesktopPath { get; set; }
    string ContactFolder { get; set; }
    List<Contact> GetAllContacts();
    int GetNextId();
    void CreateContact(Contact contactDetails);
    void UpdateContact(int id, Contact updatedDetails);
    void DeleteContact(int id);
    void ViewContactById(int id);
    void SearchContactsByName(string name);
    void AddBulkContacts(List<Contact> contacts);
}
