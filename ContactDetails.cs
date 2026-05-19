namespace FIlesProject;

public class ContactDetails
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long PhoneNo { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"ID: {Id}\nName: {Name}\nPhone: {PhoneNo}\nEmail: {Email}\nAddress: {Address}";
    }
}
