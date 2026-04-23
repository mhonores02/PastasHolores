namespace Domain.Entities;

public class Client : User 
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    
    public List<Sale> Sales { get; set; } = new();
}