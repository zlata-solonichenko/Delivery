namespace Delivery.Api.Features.Deliveries;

public class Delivery
{
    /// <summary>
    /// Айди
    /// </summary>
    public Guid Id { get; set; }

    public DateTime CreationDate { get; set; }

    public Guid SenderId { get; set; }
    
    public Guid CourierId { get; set; }

    public string Address { get; set; }
}