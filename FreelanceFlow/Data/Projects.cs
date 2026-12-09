using System.ComponentModel.DataAnnotations;
namespace FreelanceFlow.Data;

public class Project
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    [Range(0, 10000)]
    public decimal HourlyRate { get; set; }

    [Required]
    public string Status { get; set; } = "Active";   // Active, Completed, On Hold

    [Range(1, int.MaxValue, ErrorMessage = "Please choose a client.")]
    public int ClientId { get; set; }
    public Client? Client { get; set; }

    public string UserId { get; set; } = "";
}