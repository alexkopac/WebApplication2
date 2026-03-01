using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization; 

public class OrderItem
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int OrderId { get; set; }

    [JsonIgnore] 
    public Order? Order { get; set; }
}