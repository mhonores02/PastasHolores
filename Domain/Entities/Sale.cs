namespace Domain.Entities;

public class Sale 
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public List<SaleItem> SaleItems { get; set; } = new();
}