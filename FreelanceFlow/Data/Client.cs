using System.ComponentModel.DataAnnotations;

namespace FreelanceFlow.Data;

public class Client
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [EmailAddress]
    public string? Email { get; set; }

    [Phone]
    public string? Phone { get; set; }

    public string? Notes { get; set; }

    // Links each client to one user so freelancers only see their own data
    public string UserId { get; set; } = "";
}