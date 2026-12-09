using System.ComponentModel.DataAnnotations;
namespace FreelanceFlow.Data;

public enum InvoiceStatus { Draft, Sent, Paid }

public class Invoice
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string InvoiceNumber { get; set; } = "";

    public DateTime IssueDate { get; set; } = DateTime.Today;
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;
    public string? Notes { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a client.")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public List<InvoiceItem> Items { get; set; } = new();
    public string UserId { get; set; } = "";

    // Computed, not stored in the database
    public decimal Total => Items.Sum(i => i.Quantity * i.UnitPrice);
    public bool IsOverdue => Status == InvoiceStatus.Sent && DueDate.Date < DateTime.Today;
}

public class InvoiceItem
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Description { get; set; } = "";

    [Range(0.01, 100000)]
    public decimal Quantity { get; set; } = 1;

    [Range(0, 1000000)]
    public decimal UnitPrice { get; set; }

    public int InvoiceId { get; set; }
}